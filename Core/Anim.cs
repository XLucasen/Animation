using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media.Animation;
using Animation.Configs;
using Animation.Helpers;
using Animation.Interfaces;

namespace Animation.Core
{
    /// <summary>
    /// 动画核心操作类（静态入口）
    /// </summary>
    public static class Anim
    {
        // 全局默认配置存储
        private static readonly Dictionary<Type, IAnimationConfig> _defaultConfigs = [];

        /// <summary>
        /// 设置全局默认配置
        /// </summary>
        public static void SetDefault<TConfig>(Action<TConfig> configAction)
            where TConfig : IAnimationConfig, new()
        {
            if (configAction == null) throw new ArgumentNullException(nameof(configAction));

            var config = new TConfig();
            configAction(config);
            _defaultConfigs[typeof(TConfig)] = config;
        }

        /// <summary>
        /// 播放动画（泛型强类型）
        /// </summary>
        public static AnimationController Play<TAnimation, TConfig>(
            UIElement target,
            TConfig? config = null,
            Action? completed = null)
            where TAnimation : IWpfAnimation<TConfig>, new()
            where TConfig : AnimationConfigBase, new()
        {
            if (target == null) throw new ArgumentNullException(nameof(target));

            AnimationController? controller = null;
            target.ExecuteOnUiThread(() =>
            {
                // 合并默认配置和传入配置
                var finalConfig = MergeConfig(config);

                // 获取动画实例并播放
                var animation = AnimationRegistry.GetAnimation<TAnimation, TConfig>();

                // 防重复：如果正在播放则先停止
                if (animation.IsPlaying(target))
                {
                    animation.Stop(target);
                }

                // 播放动画
                controller = animation.Play(target, finalConfig, completed);

                // 注册标签（如果有）
                if (!string.IsNullOrEmpty(finalConfig.Tag))
                {
                    AnimationRegistry.RegisterTaggedAnimation(finalConfig.Tag, controller!);
                }
            });

            return controller ?? throw new InvalidOperationException("动画未能正确创建控制器。");
        }

        /// <summary>
        /// 创建序列动画
        /// </summary>
        public static AnimationSequence Sequence(UIElement target)
        {
            return new AnimationSequence(target);
        }

        /// <summary>
        /// 创建并行动画
        /// </summary>
        public static AnimationSequence Parallel(UIElement target)
        {
            return new AnimationSequence(target, isParallel: true);
        }

        /// <summary>
        /// 停止元素的所有动画
        /// </summary>
        public static void Stop(UIElement target)
        {
            if (target == null) throw new ArgumentNullException(nameof(target));

            // TODO: 如需实现全局停止元素的所有动画，可在此集中管理并停止与该元素关联的 AnimationController。
        }

        /// <summary>
        /// 暂停元素的所有动画
        /// </summary>
        public static void Pause(UIElement target)
        {
            if (target == null) throw new ArgumentNullException(nameof(target));

            // TODO: 如需实现全局暂停元素的所有动画，可在此集中管理并暂停与该元素关联的 AnimationController。
        }

        /// <summary>
        /// 恢复元素的所有动画
        /// </summary>
        public static void Resume(UIElement target)
        {
            if (target == null) throw new ArgumentNullException(nameof(target));

            // TODO: 如需实现全局恢复元素的所有动画，可在此集中管理并恢复与该元素关联的 AnimationController。
        }

        /// <summary>
        /// 停止指定标签的所有动画
        /// </summary>
        public static void StopByTag(string tag)
        {
            AnimationRegistry.StopByTag(tag);
        }

        // 合并默认配置和自定义配置
        private static TConfig MergeConfig<TConfig>(TConfig? customConfig)
            where TConfig : AnimationConfigBase, new()
        {
            var defaultConfig = _defaultConfigs.TryGetValue(typeof(TConfig), out var def)
                ? (TConfig)def
                : new TConfig();

            if (customConfig == null)
            {
                return defaultConfig;
            }

            // 合并配置（自定义配置覆盖默认）
            var result = new TConfig();
            foreach (var prop in typeof(TConfig).GetProperties())
            {
                var customValue = prop.GetValue(customConfig);
                prop.SetValue(result, customValue ?? prop.GetValue(defaultConfig));
            }

            return result;
        }
    }
}

