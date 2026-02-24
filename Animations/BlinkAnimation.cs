using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media.Animation;
using Animation.Configs;
using Animation.Core;
using Animation.Helpers;
using Animation.Interfaces;

namespace Animation.Animations
{
    /// <summary>
    /// 闪烁动画：在 Duration 内按 Frequency 周期在 1 和 TargetOpacity 间切换
    /// </summary>
    public class BlinkAnimation : IWpfAnimation<BlinkConfig>
    {
        private readonly Dictionary<UIElement, AnimationController> _playingAnimations = [];

        public AnimationController Play(UIElement element, BlinkConfig config, Action? completed = null)
        {
            ArgumentNullException.ThrowIfNull(element);
            ArgumentNullException.ThrowIfNull(config);

            AnimationController? controller = null;

            element.ExecuteOnUiThread(() =>
            {
                var duration = TimeSpan.FromMilliseconds(config.Duration);
                var totalMs = Math.Max(1, config.Duration);
                var freq = Math.Max(10, config.Frequency);
                var steps = Math.Max(1, totalMs / freq);

                var animation = new DoubleAnimationUsingKeyFrames();
                bool low = false;

                for (int i = 1; i <= steps; i++)
                {
                    var time = TimeSpan.FromMilliseconds(freq * i);
                    double value = low ? config.TargetOpacity : 1.0;
                    low = !low;

                    animation.KeyFrames.Add(new DiscreteDoubleKeyFrame(value, KeyTime.FromTimeSpan(time)));
                }

                var storyboard = new Storyboard
                {
                    Duration = duration
                };
                storyboard.Children.Add(animation);

                Storyboard.SetTarget(animation, element);
                Storyboard.SetTargetProperty(animation, new PropertyPath("Opacity"));

                controller = new AnimationController(storyboard);
                controller.OnCompleted(() =>
                {
                    _playingAnimations.Remove(element);
                    completed?.Invoke();
                });

                _playingAnimations[element] = controller;

                if (element is FrameworkElement fe)
                {
                    storyboard.Begin(fe, true);
                }
                else
                {
                    storyboard.Begin();
                }

                controller.MarkStarted();
            });

            return controller ?? throw new InvalidOperationException("闪烁动画未能正确创建控制器。");
        }

        public bool IsPlaying(UIElement element)
        {
            if (element == null) return false;
            return _playingAnimations.TryGetValue(element, out var controller) && controller.IsPlaying;
        }

        public void Stop(UIElement element)
        {
            if (element == null) return;

            if (_playingAnimations.TryGetValue(element, out var controller))
            {
                controller.Stop();
                controller.Dispose();
                _playingAnimations.Remove(element);
            }
        }

        public void Pause(UIElement element)
        {
            if (element == null) return;

            if (_playingAnimations.TryGetValue(element, out var controller))
            {
                controller.Pause();
            }
        }

        public void Resume(UIElement element)
        {
            if (element == null) return;

            if (_playingAnimations.TryGetValue(element, out var controller))
            {
                controller.Resume();
            }
        }
    }
}

