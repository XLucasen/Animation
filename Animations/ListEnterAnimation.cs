using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Animation.Configs;
using Animation.Core;
using Animation.Helpers;
using Animation.Interfaces;

namespace Animation.Animations
{
    /// <summary>
    /// 列表/项逐个出现动画（支持 Panel 或 ItemsControl）
    /// </summary>
    public class ListEnterAnimation : IWpfAnimation<ListEnterConfig>
    {
        private readonly Dictionary<UIElement, AnimationController> _playingAnimations = [];

        public AnimationController Play(UIElement element, ListEnterConfig config, Action? completed = null)
        {
            ArgumentNullException.ThrowIfNull(element);
            ArgumentNullException.ThrowIfNull(config);

            AnimationController? controller = null;

            element.ExecuteOnUiThread(() =>
            {
                var duration = TimeSpan.FromMilliseconds(config.Duration);
                var itemDelay = TimeSpan.FromMilliseconds(config.ItemDelay);

                var storyboard = new Storyboard();

                IEnumerable<UIElement> items = GetChildren(element);
                int index = 0;
                TimeSpan maxTime = TimeSpan.Zero;

                foreach (var child in items)
                {
                    if (child == null) continue;

                    if (child.RenderTransform is not TranslateTransform translate)
                    {
                        translate = new TranslateTransform();
                        child.RenderTransform = translate;
                    }

                    var beginTime = TimeSpan.FromMilliseconds(config.ItemDelay * index);

                    // 位移动画（Y 方向）
                    var move = new DoubleAnimation
                    {
                        From = config.Offset,
                        To = 0,
                        Duration = duration,
                        BeginTime = beginTime,
                        EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
                    };

                    Storyboard.SetTarget(move, child);
                    Storyboard.SetTargetProperty(move, new PropertyPath("RenderTransform.Y"));
                    storyboard.Children.Add(move);

                    // 透明度动画（可选）
                    if (config.UseOpacity)
                    {
                        child.Opacity = 0;
                        var fade = new DoubleAnimation
                        {
                            From = 0,
                            To = 1,
                            Duration = duration,
                            BeginTime = beginTime
                        };

                        Storyboard.SetTarget(fade, child);
                        Storyboard.SetTargetProperty(fade, new PropertyPath("Opacity"));
                        storyboard.Children.Add(fade);
                    }

                    var endTime = beginTime + duration;
                    if (endTime > maxTime)
                    {
                        maxTime = endTime;
                    }

                    index++;
                }

                storyboard.Duration = maxTime == TimeSpan.Zero ? duration : maxTime;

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

            return controller ?? throw new InvalidOperationException("列表逐个出现动画未能正确创建控制器。");
        }

        private static IEnumerable<UIElement> GetChildren(UIElement element)
        {
            switch (element)
            {
                case Panel panel:
                    return panel.Children.OfType<UIElement>();
                case ItemsControl itemsControl:
                    return itemsControl.Items
                        .Cast<object>()
                        .Select(item => itemsControl.ItemContainerGenerator.ContainerFromItem(item))
                        .OfType<UIElement>();
                default:
                    return new[] { element };
            }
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

