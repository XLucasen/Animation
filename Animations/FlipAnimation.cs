using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Animation.Configs;
using Animation.Core;
using Animation.Enums;
using Animation.Helpers;
using Animation.Interfaces;

namespace Animation.Animations
{
    /// <summary>
    /// 翻转动画（基于 2D RotateTransform 实现，Axis 只作为语义标记）
    /// </summary>
    public class FlipAnimation : IWpfAnimation<FlipConfig>
    {
        private readonly Dictionary<UIElement, AnimationController> _playingAnimations = [];

        public AnimationController Play(UIElement element, FlipConfig config, Action? completed = null)
        {
            ArgumentNullException.ThrowIfNull(element);
            ArgumentNullException.ThrowIfNull(config);

            AnimationController? controller = null;

            // 如果是 Window，则优先对其 Content 做翻转
            var target = element is Window window
                ? window.Content as UIElement ?? element
                : element;

            element.ExecuteOnUiThread(() =>
            {
                var animTarget = target;

                if (animTarget.RenderTransform is not RotateTransform rotateTransform)
                {
                    rotateTransform = new RotateTransform();
                    animTarget.RenderTransform = rotateTransform;
                    animTarget.RenderTransformOrigin = new Point(0.5, 0.5);
                }

                var duration = TimeSpan.FromMilliseconds(config.Duration);

                var animation = new DoubleAnimation
                {
                    From = 0,
                    To = config.Angle,
                    Duration = duration
                };

                var storyboard = new Storyboard();
                storyboard.Children.Add(animation);

                Storyboard.SetTarget(animation, animTarget);
                Storyboard.SetTargetProperty(animation, new PropertyPath("RenderTransform.Angle"));

                controller = new AnimationController(storyboard);
                controller.OnCompleted(() =>
                {
                    _playingAnimations.Remove(element);
                    completed?.Invoke();
                });

                _playingAnimations[element] = controller;

                if (animTarget is FrameworkElement fe)
                {
                    storyboard.Begin(fe, true);
                }
                else
                {
                    storyboard.Begin();
                }

                controller.MarkStarted();
            });

            return controller ?? throw new InvalidOperationException("翻转动画未能正确创建控制器。");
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

