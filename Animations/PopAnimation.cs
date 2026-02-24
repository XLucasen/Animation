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
    /// 弹出/缩回动画（Pop），带轻微超冲效果
    /// </summary>
    public class PopAnimation : IWpfAnimation<PopConfig>
    {
        private readonly Dictionary<UIElement, AnimationController> _playingAnimations = [];

        public AnimationController Play(UIElement element, PopConfig config, Action? completed = null)
        {
            ArgumentNullException.ThrowIfNull(element);
            ArgumentNullException.ThrowIfNull(config);

            AnimationController? controller = null;

            // Window 优先对 Content 执行缩放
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

                var storyboard = new Storyboard();

                // 缩放关键帧：From -> Overshoot -> To
                var scaleX = new DoubleAnimationUsingKeyFrames();
                var scaleY = new DoubleAnimationUsingKeyFrames();

                scaleX.KeyFrames.Add(new EasingDoubleKeyFrame(config.FromScale, KeyTime.FromTimeSpan(TimeSpan.Zero)));
                scaleY.KeyFrames.Add(new EasingDoubleKeyFrame(config.FromScale, KeyTime.FromTimeSpan(TimeSpan.Zero)));

                scaleX.KeyFrames.Add(new EasingDoubleKeyFrame(
                    config.OvershootScale,
                    KeyTime.FromPercent(0.6),
                    new BackEase { Amplitude = 0.4, EasingMode = EasingMode.EaseOut }));

                scaleY.KeyFrames.Add(new EasingDoubleKeyFrame(
                    config.OvershootScale,
                    KeyTime.FromPercent(0.6),
                    new BackEase { Amplitude = 0.4, EasingMode = EasingMode.EaseOut }));

                scaleX.KeyFrames.Add(new EasingDoubleKeyFrame(
                    config.ToScale,
                    KeyTime.FromTimeSpan(duration),
                    new QuadraticEase { EasingMode = EasingMode.EaseOut }));

                scaleY.KeyFrames.Add(new EasingDoubleKeyFrame(
                    config.ToScale,
                    KeyTime.FromTimeSpan(duration),
                    new QuadraticEase { EasingMode = EasingMode.EaseOut }));

                Storyboard.SetTarget(scaleX, animTarget);
                Storyboard.SetTarget(scaleY, animTarget);
                Storyboard.SetTargetProperty(scaleX, new PropertyPath("RenderTransform.ScaleX"));
                Storyboard.SetTargetProperty(scaleY, new PropertyPath("RenderTransform.ScaleY"));

                storyboard.Children.Add(scaleX);
                storyboard.Children.Add(scaleY);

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

                storyboard.Duration = duration;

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

            return controller ?? throw new InvalidOperationException("弹出/缩回动画未能正确创建控制器。");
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

