using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Animation.Configs;
using Animation.Core;
using Animation.Helpers;
using Animation.Interfaces;

namespace Animation.Animations
{
    /// <summary>
    /// 缩放动画实现（等比缩放）
    /// </summary>
    public class ScaleAnimation : IWpfAnimation<ScaleConfig>
    {
        private readonly Dictionary<UIElement, AnimationController> _playingAnimations = [];

        public AnimationController Play(UIElement element, ScaleConfig config, Action? completed = null)
        {
            ArgumentNullException.ThrowIfNull(element);
            ArgumentNullException.ThrowIfNull(config);

            AnimationController? controller = null;

            // 如果是 Window，则优先对其 Content 做缩放
            var target = element is Window window
                ? window.Content as UIElement ?? element
                : element;

            element.ExecuteOnUiThread(() =>
            {
                var animTarget = target;

                if (animTarget.RenderTransform is not ScaleTransform scaleTransform)
                {
                    scaleTransform = new ScaleTransform(1, 1);
                    animTarget.RenderTransform = scaleTransform;
                    animTarget.RenderTransformOrigin = new Point(0.5, 0.5);
                }

                var duration = TimeSpan.FromMilliseconds(config.Duration);

                var animationX = new DoubleAnimation
                {
                    From = scaleTransform.ScaleX,
                    To = config.Scale,
                    Duration = duration
                };

                var animationY = new DoubleAnimation
                {
                    From = scaleTransform.ScaleY,
                    To = config.Scale,
                    Duration = duration
                };

                var storyboard = new Storyboard();
                storyboard.Children.Add(animationX);
                storyboard.Children.Add(animationY);

                Storyboard.SetTarget(animationX, animTarget);
                Storyboard.SetTarget(animationY, animTarget);
                Storyboard.SetTargetProperty(animationX, new PropertyPath("RenderTransform.ScaleX"));
                Storyboard.SetTargetProperty(animationY, new PropertyPath("RenderTransform.ScaleY"));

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

            return controller ?? throw new InvalidOperationException("缩放动画未能正确创建控制器。");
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

