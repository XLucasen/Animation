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
    /// 抖动动画
    /// </summary>
    public class JitterAnimation : IWpfAnimation<JitterConfig>
    {
        private readonly Dictionary<UIElement, AnimationController> _playingAnimations = [];

        public AnimationController Play(UIElement element, JitterConfig config, Action? completed = null)
        {
            ArgumentNullException.ThrowIfNull(element);
            ArgumentNullException.ThrowIfNull(config);

            AnimationController? controller = null;

            element.ExecuteOnUiThread(() =>
            {
                var storyboard = new Storyboard();
                var keyFrames = new DoubleAnimationUsingKeyFrames();
                double current = 0;
                double range = config.Range;

                var totalCount = Math.Max(1, config.MaxCount);
                var singleDurationMs = Math.Max(1, config.Speed);
                var totalDuration = TimeSpan.FromMilliseconds(singleDurationMs * totalCount);

                PropertyPath targetPath;
                DependencyObject targetObject = element;

                if (element is Window window)
                {
                    // 对窗体：左右抖动 Window.Left
                    double baseLeft = window.Left;
                    for (int i = 0; i < totalCount; i++)
                    {
                        current = (i % 2 == 0 ? range : -range);
                        range *= config.Decay;

                        var time = TimeSpan.FromMilliseconds(singleDurationMs * (i + 1));
                        keyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(baseLeft + current, KeyTime.FromTimeSpan(time)));
                    }

                    keyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(baseLeft, KeyTime.FromTimeSpan(totalDuration)));

                    targetPath = new PropertyPath(Window.LeftProperty);
                }
                else
                {
                    // 普通元素：使用 RenderTransform.X/Y 抖动
                    if (element.RenderTransform is not TranslateTransform translate)
                    {
                        translate = new TranslateTransform();
                        element.RenderTransform = translate;
                    }

                    for (int i = 0; i < totalCount; i++)
                    {
                        // 左右/上下交替，且逐渐衰减
                        current = (i % 2 == 0 ? range : -range);
                        range *= config.Decay;

                        var time = TimeSpan.FromMilliseconds(singleDurationMs * (i + 1));
                        keyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(current, KeyTime.FromTimeSpan(time)));
                    }

                    // 回到原位
                    keyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(0, KeyTime.FromTimeSpan(totalDuration)));

                    targetPath = config.Axis == AnimationAxis.Y
                        ? new PropertyPath("RenderTransform.Y")
                        : new PropertyPath("RenderTransform.X");
                }

                storyboard.Duration = totalDuration;
                storyboard.Children.Add(keyFrames);

                Storyboard.SetTarget(keyFrames, targetObject);
                Storyboard.SetTargetProperty(keyFrames, targetPath);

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

            return controller ?? throw new InvalidOperationException("抖动动画未能正确创建控制器。");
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

