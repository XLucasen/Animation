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
    /// 旋转动画实现
    /// </summary>
    public class RotateAnimation : IWpfAnimation<RotateConfig>
    {
        // 存储元素和对应的控制器
        private readonly Dictionary<UIElement, AnimationController> _playingAnimations = [];

        public AnimationController Play(UIElement element, RotateConfig config, Action? completed = null)
        {
            ArgumentNullException.ThrowIfNull(element);
            ArgumentNullException.ThrowIfNull(config);

            AnimationController? controller = null;

            // 如果是 Window，则优先对其 Content 做旋转，这样对 this 调用也有动画效果
            var target = element is Window window
                ? window.Content as UIElement ?? element
                : element;

            element.ExecuteOnUiThread(() =>
            {
                var animTarget = target;

                // 创建旋转变换
                if (animTarget.RenderTransform is not RotateTransform rotateTransform)
                {
                    rotateTransform = new RotateTransform();
                    animTarget.RenderTransform = rotateTransform;
                    animTarget.RenderTransformOrigin = new Point(0.5, 0.5); // 中心旋转
                }

                // 计算实际时长
                var duration = TimeSpan.FromMilliseconds(config.Duration);

                // 创建动画
                var animation = new DoubleAnimation
                {
                    From = 0,
                    To = config.Angle,
                    Duration = duration,
                    EasingFunction = GetEasingFunction(config.EasingType)
                };

                // 创建 Storyboard
                var storyboard = new Storyboard();
                storyboard.Children.Add(animation);

                // 绑定到对应的轴（这里只能真正控制 Z 轴 Angle，X/Y 作为扩展占位）
                switch (config.Axis)
                {
                    case AnimationAxis.X:
                    case AnimationAxis.Y:
                        // WPF 2D 仅支持 Angle，这里保持与设计文档接口一致
                        Storyboard.SetTargetProperty(animation, new PropertyPath("RenderTransform.Angle"));
                        break;
                    case AnimationAxis.Z:
                    default:
                        Storyboard.SetTargetProperty(animation, new PropertyPath("RenderTransform.Angle"));
                        break;
                }

                Storyboard.SetTarget(animation, animTarget);

                // 创建控制器并播放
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

            return controller ?? throw new InvalidOperationException("旋转动画未能正确创建控制器。");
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

        // 获取缓动函数
        private static EasingFunctionBase? GetEasingFunction(EasingType type)
        {
            return type switch
            {
                EasingType.EaseIn => new QuadraticEase { EasingMode = EasingMode.EaseIn },
                EasingType.EaseOut => new QuadraticEase { EasingMode = EasingMode.EaseOut },
                EasingType.EaseInOut => new QuadraticEase { EasingMode = EasingMode.EaseInOut },
                EasingType.ElasticIn => new ElasticEase { EasingMode = EasingMode.EaseIn },
                EasingType.ElasticOut => new ElasticEase { EasingMode = EasingMode.EaseOut },
                EasingType.ElasticInOut => new ElasticEase { EasingMode = EasingMode.EaseInOut },
                EasingType.BounceIn => new BounceEase { EasingMode = EasingMode.EaseIn },
                EasingType.BounceOut => new BounceEase { EasingMode = EasingMode.EaseOut },
                EasingType.BounceInOut => new BounceEase { EasingMode = EasingMode.EaseInOut },
                _ => null
            };
        }
    }
}

