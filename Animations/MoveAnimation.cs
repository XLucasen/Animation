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
    /// 位移动画（Slide/Move）
    /// </summary>
    public class MoveAnimation : IWpfAnimation<MoveConfig>
    {
        private readonly Dictionary<UIElement, AnimationController> _playingAnimations = [];

        public AnimationController Play(UIElement element, MoveConfig config, Action? completed = null)
        {
            ArgumentNullException.ThrowIfNull(element);
            ArgumentNullException.ThrowIfNull(config);

            AnimationController? controller = null;

            // Window 优先对 Content 执行位移
            var target = element is Window window
                ? window.Content as UIElement ?? element
                : element;

            element.ExecuteOnUiThread(() =>
            {
                var animTarget = target;

                if (animTarget.RenderTransform is not TranslateTransform translate)
                {
                    translate = new TranslateTransform();
                    animTarget.RenderTransform = translate;
                }

                var duration = TimeSpan.FromMilliseconds(config.Duration);

                var storyboard = new Storyboard();

                // X 位移动画
                var moveX = new DoubleAnimation
                {
                    From = config.FromX,
                    To = config.ToX,
                    Duration = duration
                };

                // Y 位移动画
                var moveY = new DoubleAnimation
                {
                    From = config.FromY,
                    To = config.ToY,
                    Duration = duration
                };

                Storyboard.SetTarget(moveX, animTarget);
                Storyboard.SetTarget(moveY, animTarget);
                Storyboard.SetTargetProperty(moveX, new PropertyPath("RenderTransform.X"));
                Storyboard.SetTargetProperty(moveY, new PropertyPath("RenderTransform.Y"));

                storyboard.Children.Add(moveX);
                storyboard.Children.Add(moveY);

                // 透明度动画（可选）
                if (config.UseOpacity)
                {
                    var fade = new DoubleAnimation
                    {
                        From = config.FromOpacity,
                        To = config.ToOpacity,
                        Duration = duration
                    };

                    Storyboard.SetTarget(fade, animTarget);
                    Storyboard.SetTargetProperty(fade, new PropertyPath("Opacity"));
                    storyboard.Children.Add(fade);
                }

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

            return controller ?? throw new InvalidOperationException("位移动画未能正确创建控制器。");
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

