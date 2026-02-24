using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Animation.Interfaces;

namespace Animation.Core
{
    /// <summary>
    /// 动画注册表（管理所有动画实例）
    /// </summary>
    public static class AnimationRegistry
    {
        private static readonly ConcurrentDictionary<Type, object> _animationInstances = new();
        private static readonly ConcurrentDictionary<string, List<AnimationController>> _taggedAnimations = new();

        /// <summary>
        /// 获取动画实例（单例）
        /// </summary>
        public static TAnimation GetAnimation<TAnimation, TConfig>()
            where TAnimation : IWpfAnimation<TConfig>, new()
            where TConfig : IAnimationConfig, new()
        {
            return (TAnimation)_animationInstances.GetOrAdd(typeof(TAnimation), _ => new TAnimation());
        }

        /// <summary>
        /// 注册带标签的动画控制器
        /// </summary>
        public static void RegisterTaggedAnimation(string tag, AnimationController controller)
        {
            if (string.IsNullOrEmpty(tag)) return;

            _taggedAnimations.AddOrUpdate(
                tag,
                _ => [controller],
                (_, list) =>
                {
                    list.Add(controller);
                    return list;
                });
        }

        /// <summary>
        /// 停止指定标签的所有动画
        /// </summary>
        public static void StopByTag(string tag)
        {
            if (_taggedAnimations.TryRemove(tag, out var controllers))
            {
                foreach (var controller in controllers)
                {
                    controller.Stop();
                    controller.Dispose();
                }
            }
        }
    }
}

