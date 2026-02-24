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
    /// 物理掉落动画：从 Start 掉落到 End，模拟多次弹起直至停止
    /// </summary>
    public class PhysicalDropAnimation : IWpfAnimation<PhysicalDropConfig>
    {
        private readonly Dictionary<UIElement, AnimationController> _playingAnimations = [];

        public AnimationController Play(UIElement element, PhysicalDropConfig config, Action? completed = null)
        {
            ArgumentNullException.ThrowIfNull(element);
            ArgumentNullException.ThrowIfNull(config);

            AnimationController? controller = null;

            element.ExecuteOnUiThread(() =>
            {
                // 根据元素类型选择目标属性：Window 用 Top，其它用 RenderTransform.Y
                PropertyPath targetPath;
                double start;
                double ground;
                Action setFinalPosition;

                if (element is Window window)
                {
                    var baseTop = window.Top;
                    start = baseTop + config.Start;
                    ground = baseTop + config.End;
                    targetPath = new PropertyPath(Window.TopProperty);
                    setFinalPosition = () => window.Top = ground;
                }
                else
                {
                    if (element.RenderTransform is not TranslateTransform translate)
                    {
                        translate = new TranslateTransform();
                        element.RenderTransform = translate;
                    }

                    start = config.Start;
                    ground = config.End;
                    targetPath = new PropertyPath("RenderTransform.Y");
                    setFinalPosition = () => translate.Y = ground;
                }

                var storyboard = new Storyboard();
                var frames = new DoubleAnimationUsingKeyFrames
                {
                    FillBehavior = FillBehavior.Stop
                };

                double mass = Math.Max(0.1, config.Mass);
                double restitution = Math.Clamp(config.Elasticity, 0.01, 0.99);
                double damping = Math.Clamp(config.Resistance, 0.01, 0.99);

                const double minHeight = 1.0; // 最小弹起高度，低于此值认为停止
                double totalTimeSeconds = 0.0;

                // 起始关键帧（起点）
                frames.KeyFrames.Add(new LinearDoubleKeyFrame(
                    start,
                    KeyTime.FromTimeSpan(TimeSpan.Zero)));

                // 第一段：从 start 掉落到 ground
                double firstDistance = Math.Abs(ground - start);
                if (firstDistance < 0.1)
                {
                    firstDistance = minHeight;
                }

                double FirstSegmentTime(double distance)
                {
                    // 模拟自由落体时间：距离越大，时间越长；质量越大，下落更快
                    var t = Math.Sqrt(distance / (9.8 * mass)) * 1.5;
                    return t <= 0 ? 0.05 : t;
                }

                double segmentTime = FirstSegmentTime(firstDistance);
                totalTimeSeconds += segmentTime;

                frames.KeyFrames.Add(new EasingDoubleKeyFrame(
                    ground,
                    KeyTime.FromTimeSpan(TimeSpan.FromSeconds(totalTimeSeconds)))
                {
                    EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn }
                });

                // 之后的弹跳：地面 <-> 顶点 多次往返
                double height = firstDistance * restitution; // 第一次弹起高度
                int bounceCount = 0;

                while (height >= minHeight && bounceCount < config.MaxBounce)
                {
                    // 上升到顶点
                    double top = ground - height;
                    segmentTime = FirstSegmentTime(height);
                    totalTimeSeconds += segmentTime;

                    frames.KeyFrames.Add(new EasingDoubleKeyFrame(
                        top,
                        KeyTime.FromTimeSpan(TimeSpan.FromSeconds(totalTimeSeconds)))
                    {
                        EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
                    });

                    // 再次下落回地面
                    segmentTime = FirstSegmentTime(height);
                    totalTimeSeconds += segmentTime;

                    frames.KeyFrames.Add(new EasingDoubleKeyFrame(
                        ground,
                        KeyTime.FromTimeSpan(TimeSpan.FromSeconds(totalTimeSeconds)))
                    {
                        EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn }
                    });

                    // 计算下一次弹起高度
                    height *= restitution * damping;
                    bounceCount++;
                }

                storyboard.Duration = TimeSpan.FromSeconds(totalTimeSeconds);
                storyboard.Children.Add(frames);

                Storyboard.SetTarget(frames, element);
                Storyboard.SetTargetProperty(frames, targetPath);

                controller = new AnimationController(storyboard);
                controller.OnCompleted(() =>
                {
                    // 最终确保落在地面位置
                    setFinalPosition();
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

            return controller ?? throw new InvalidOperationException("物理掉落动画未能正确创建控制器。");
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

