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
    /// 呼吸动画：在 Duration 内完成一次从 StartOpacity 到 TargetOpacity 再回到 StartOpacity 的平滑过渡
    /// </summary>
    public class BreatheAnimation : IWpfAnimation<BreatheConfig>
    {
        private readonly Dictionary<UIElement, AnimationController> _playingAnimations = [];

        public AnimationController Play(UIElement element, BreatheConfig config, Action? completed = null)
        {
            ArgumentNullException.ThrowIfNull(element);
            ArgumentNullException.ThrowIfNull(config);

            AnimationController? controller = null;

            element.ExecuteOnUiThread(() =>
            {
                var duration = TimeSpan.FromMilliseconds(config.Duration);

                var animation = new DoubleAnimationUsingKeyFrames();
                var half = new EasingDoubleKeyFrame(config.TargetOpacity, KeyTime.FromPercent(0.5));
                var end = new EasingDoubleKeyFrame(config.StartOpacity, KeyTime.FromTimeSpan(duration));
                animation.KeyFrames.Add(half);
                animation.KeyFrames.Add(end);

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

            return controller ?? throw new InvalidOperationException("呼吸动画未能正确创建控制器。");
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

