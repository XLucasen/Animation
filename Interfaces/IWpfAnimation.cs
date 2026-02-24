using System;
using System.Windows;

namespace Animation.Interfaces
{
    /// <summary>
    /// WPF 动画接口
    /// </summary>
    /// <typeparam name="TConfig">配置类型</typeparam>
    public interface IWpfAnimation<in TConfig> where TConfig : IAnimationConfig, new()
    {
        /// <summary>
        /// 播放动画
        /// </summary>
        /// <param name="element">目标元素</param>
        /// <param name="config">动画配置</param>
        /// <param name="completed">完成回调</param>
        /// <returns>动画控制器</returns>
        Core.AnimationController Play(UIElement element, TConfig config, Action? completed = null);

        /// <summary>
        /// 检查元素是否正在播放该动画
        /// </summary>
        bool IsPlaying(UIElement element);

        /// <summary>
        /// 停止元素的该动画
        /// </summary>
        void Stop(UIElement element);

        /// <summary>
        /// 暂停元素的该动画
        /// </summary>
        void Pause(UIElement element);

        /// <summary>
        /// 恢复元素的该动画
        /// </summary>
        void Resume(UIElement element);
    }
}

