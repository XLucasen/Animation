using Animation.Enums;

namespace Animation.Interfaces
{
    /// <summary>
    /// 动画配置接口
    /// </summary>
    public interface IAnimationConfig
    {
        /// <summary>
        /// 动画时长（毫秒）
        /// </summary>
        int Duration { get; set; }

        /// <summary>
        /// 缓动函数类型
        /// </summary>
        EasingType EasingType { get; set; }
    }
}

