using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using Animation.Configs;
using Animation.Core;
using Animation.Helpers;
using Animation.Interfaces;

namespace Animation.Animations
{
    /// <summary>
    /// 光晕/阴影脉冲动画（基于 DropShadowEffect）
    /// </summary>
    public class GlowPulseAnimation : IWpfAnimation<GlowConfig>
    {
        private readonly Dictionary<UIElement, AnimationController> _playingAnimations = [];

        public AnimationController Play(UIElement element, GlowConfig config, Action? completed = null)
        {
            ArgumentNullException.ThrowIfNull(element);
            ArgumentNullException.ThrowIfNull(config);

            AnimationController? controller = null;

            // Window 优先对 Content 添加光晕
            var target = element is Window window
                ? window.Content as UIElement ?? element
                : element;

            element.ExecuteOnUiThread(() =>
            {
                var animTarget = target;

                if (animTarget.Effect is not DropShadowEffect effect)
                {
                    effect = new DropShadowEffect
                    {
                        Color = config.Color,
                        ShadowDepth = 0,
                        BlurRadius = config.FromBlurRadius,
                        Opacity = config.FromOpacity
                    };
                    animTarget.Effect = effect;
                }
                else
                {
                    effect.Color = config.Color;
                    effect.ShadowDepth = 0;
                    effect.BlurRadius = config.FromBlurRadius;
                    effect.Opacity = config.FromOpacity;
                }

                var duration = TimeSpan.FromMilliseconds(config.Duration);

                var storyboard = new Storyboard
                {
                    Duration = duration
                };

                // BlurRadius 脉冲（From -> To -> From）
                var blurFrames = new DoubleAnimationUsingKeyFrames();
                blurFrames.KeyFrames.Add(new EasingDoubleKeyFrame(config.FromBlurRadius, KeyTime.FromTimeSpan(TimeSpan.Zero)));
                blurFrames.KeyFrames.Add(new EasingDoubleKeyFrame(config.ToBlurRadius, KeyTime.FromPercent(0.5)));
                blurFrames.KeyFrames.Add(new EasingDoubleKeyFrame(config.FromBlurRadius, KeyTime.FromTimeSpan(duration)));

                Storyboard.SetTarget(blurFrames, animTarget);
                Storyboard.SetTargetProperty(blurFrames, new PropertyPath("Effect.BlurRadius"));
                storyboard.Children.Add(blurFrames);

                // Opacity 脉冲
                var opacityFrames = new DoubleAnimationUsingKeyFrames();
                opacityFrames.KeyFrames.Add(new EasingDoubleKeyFrame(config.FromOpacity, KeyTime.FromTimeSpan(TimeSpan.Zero)));
                opacityFrames.KeyFrames.Add(new EasingDoubleKeyFrame(config.ToOpacity, KeyTime.FromPercent(0.5)));
                opacityFrames.KeyFrames.Add(new EasingDoubleKeyFrame(config.FromOpacity, KeyTime.FromTimeSpan(duration)));

                Storyboard.SetTarget(opacityFrames, animTarget);
                Storyboard.SetTargetProperty(opacityFrames, new PropertyPath("Effect.Opacity"));
                storyboard.Children.Add(opacityFrames);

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

            return controller ?? throw new InvalidOperationException("光晕脉冲动画未能正确创建控制器。");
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

