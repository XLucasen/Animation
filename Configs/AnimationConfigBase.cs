using Animation.Enums;
using Animation.Interfaces;
using System.Windows.Media;

namespace Animation.Configs
{
    /// <summary>
    /// 动画配置基类
    /// </summary>
    public abstract class AnimationConfigBase : IAnimationConfig
    {
        /// <summary>
        /// 动画时长（毫秒），默认 500
        /// </summary>
        public int Duration { get; set; } = 500;

        /// <summary>
        /// 缓动函数类型，默认线性
        /// </summary>
        public EasingType EasingType { get; set; } = EasingType.Linear;

        /// <summary>
        /// 动画标签（用于分组管理）
        /// </summary>
        public string Tag { get; set; } = string.Empty;
    }

    /// <summary>
    /// 物理掉落配置
    /// </summary>
    public class PhysicalDropConfig : AnimationConfigBase
    {
        /// <summary>
        /// 开始位置（像素），默认 -100
        /// </summary>
        public double Start { get; set; } = -100;
        /// <summary>
        /// 结束位置（像素），默认 0
        /// </summary>
        public double End { get; set; } = 0;
        /// <summary>
        /// 质量（默认1）
        /// </summary>
        public double Mass { get; set; } = 1;
        /// <summary>
        /// 弹性系数（默认0.5）
        /// </summary>
        public double Elasticity { get; set; } = 0.5;
        /// <summary>
        /// 阻力系数（默认0.5）
        /// </summary>
        public double Resistance { get; set; } = 0.5;
        /// <summary>
        /// 最大弹跳次数（默认20）
        /// </summary>
        public int MaxBounce { get; set; } = 20;
    }

    /// <summary>
    /// 旋转配置
    /// </summary>
    public class RotateConfig : AnimationConfigBase
    {
        /// <summary>
        /// 旋转角度（默认360）
        /// </summary>
        public double Angle { get; set; } = 360;
        /// <summary>
        /// 旋转速度（0-1000毫秒，默认100）
        /// </summary>
        public double Speed { get; set; } = 100;
        /// <summary>
        /// 旋转轴（默认X轴）
        /// </summary>
        public AnimationAxis Axis { get; set; } = AnimationAxis.X;
    }

    /// <summary>
    /// 缩放配置
    /// </summary>
    public class ScaleConfig : AnimationConfigBase
    {
        /// <summary>
        /// 缩放比例（默认2）
        /// </summary>
        public double Scale { get; set; } = 2;
        /// <summary>
        /// 缩放速度（0-1000毫秒，默认100）
        /// </summary>
        public double Speed { get; set; } = 100;
    }

    /// <summary>
    /// 淡入淡出配置
    /// </summary>
    public class FadeInOutConfig : AnimationConfigBase
    {
        /// <summary>
        /// 起始透明度（0-1），默认 1
        /// </summary>
        public double StartOpacity { get; set; } = 1.0;

        /// <summary>
        /// 目标透明度（0-1），默认 0.5
        /// </summary>
        public double TargetOpacity { get; set; } = 0.5;
    }

    /// <summary>
    /// 抖动配置
    /// </summary>
    public class JitterConfig : AnimationConfigBase
    {
        /// <summary>
        /// 抖动范围（像素）
        /// </summary>
        public double Range { get; set; } = 10;

        /// <summary>
        /// 每次抖动耗时（毫秒）
        /// </summary>
        public int Speed { get; set; } = 100;

        /// <summary>
        /// 抖动轴
        /// </summary>
        public AnimationAxis Axis { get; set; } = AnimationAxis.X;

        /// <summary>
        /// 最大抖动次数
        /// </summary>
        public int MaxCount { get; set; } = 1;

        /// <summary>
        /// 抖动衰减系数（0-1）
        /// </summary>
        public double Decay { get; set; } = 0.9;
    }

    /// <summary>
    /// 翻转配置
    /// </summary>
    public class FlipConfig : AnimationConfigBase
    {
        /// <summary>
        /// 翻转角度
        /// </summary>
        public double Angle { get; set; } = 180;

        /// <summary>
        /// 翻转速度（仅用于计算时长的辅助参数）
        /// </summary>
        public double Speed { get; set; } = 100;

        /// <summary>
        /// 翻转轴
        /// </summary>
        public AnimationAxis Axis { get; set; } = AnimationAxis.X;
    }

    /// <summary>
    /// 闪烁配置
    /// </summary>
    public class BlinkConfig : AnimationConfigBase
    {
        /// <summary>
        /// 闪烁透明度（0-1）
        /// </summary>
        public double TargetOpacity { get; set; } = 0.5;

        /// <summary>
        /// 闪烁频率（毫秒，单次亮/暗切换间隔）
        /// </summary>
        public int Frequency { get; set; } = 100;
    }

    /// <summary>
    /// 呼吸配置
    /// </summary>
    public class BreatheConfig : AnimationConfigBase
    {
        /// <summary>
        /// 起始透明度（0-1）
        /// </summary>
        public double StartOpacity { get; set; } = 1.0;

        /// <summary>
        /// 呼吸目标透明度（0-1）
        /// </summary>
        public double TargetOpacity { get; set; } = 0.5;

        /// <summary>
        /// 呼吸频率（毫秒，半周期时长）
        /// </summary>
        public int Frequency { get; set; } = 100;
    }

    /// <summary>
    /// 位移动画配置（Slide/Move）
    /// </summary>
    public class MoveConfig : AnimationConfigBase
    {
        /// <summary>
        /// 起始 X 位移（相对于当前 RenderTransform.X 或控件位置）
        /// </summary>
        public double FromX { get; set; } = 0;

        /// <summary>
        /// 目标 X 位移
        /// </summary>
        public double ToX { get; set; } = 0;

        /// <summary>
        /// 起始 Y 位移
        /// </summary>
        public double FromY { get; set; } = 20;

        /// <summary>
        /// 目标 Y 位移
        /// </summary>
        public double ToY { get; set; } = 0;

        /// <summary>
        /// 是否伴随透明度动画
        /// </summary>
        public bool UseOpacity { get; set; } = true;

        /// <summary>
        /// 起始透明度
        /// </summary>
        public double FromOpacity { get; set; } = 0.0;

        /// <summary>
        /// 目标透明度
        /// </summary>
        public double ToOpacity { get; set; } = 1.0;
    }

    /// <summary>
    /// 弹出/缩回动画配置（Pop）
    /// </summary>
    public class PopConfig : AnimationConfigBase
    {
        /// <summary>
        /// 起始缩放
        /// </summary>
        public double FromScale { get; set; } = 0.8;

        /// <summary>
        /// 目标缩放
        /// </summary>
        public double ToScale { get; set; } = 1.0;

        /// <summary>
        /// 超冲缩放（>ToScale 表示弹出时的轻微放大）
        /// </summary>
        public double OvershootScale { get; set; } = 1.1;

        /// <summary>
        /// 是否伴随透明度动画
        /// </summary>
        public bool UseOpacity { get; set; } = true;

        /// <summary>
        /// 起始透明度
        /// </summary>
        public double FromOpacity { get; set; } = 0.0;

        /// <summary>
        /// 目标透明度
        /// </summary>
        public double ToOpacity { get; set; } = 1.0;
    }

    /// <summary>
    /// 光晕/阴影脉冲动画配置
    /// </summary>
    public class GlowConfig : AnimationConfigBase
    {
        /// <summary>
        /// 起始模糊半径
        /// </summary>
        public double FromBlurRadius { get; set; } = 0.0;

        /// <summary>
        /// 目标模糊半径
        /// </summary>
        public double ToBlurRadius { get; set; } = 20.0;

        /// <summary>
        /// 起始阴影不透明度
        /// </summary>
        public double FromOpacity { get; set; } = 0.0;

        /// <summary>
        /// 目标阴影不透明度
        /// </summary>
        public double ToOpacity { get; set; } = 0.8;

        /// <summary>
        /// 光晕颜色
        /// </summary>
        public Color Color { get; set; } = Colors.DeepSkyBlue;
    }

    /// <summary>
    /// 列表/项逐个出现动画配置
    /// </summary>
    public class ListEnterConfig : AnimationConfigBase
    {
        /// <summary>
        /// 每项起始位移（Y 方向，像素）
        /// </summary>
        public double Offset { get; set; } = 20.0;

        /// <summary>
        /// 每项之间的延迟（毫秒）
        /// </summary>
        public int ItemDelay { get; set; } = 80;

        /// <summary>
        /// 是否伴随透明度动画
        /// </summary>
        public bool UseOpacity { get; set; } = true;
    }
}

