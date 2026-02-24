## Animation 动画类库说明（.NET 8 WPF）

`Animation` 是一个面向 WPF 的强类型动画类库，基于 `.NET 8.0-windows`，特点：

- **强类型调用**：每个动画都有独立的配置类和实现类，无魔法字符串。
- **统一入口**：通过静态类 `Anim` 调用所有动画。
- **线程安全**：内部自动调度到 UI 线程执行。
- **动画控制器**：返回 `AnimationController`，可暂停、恢复、停止。
- **标签分组**：通过配置中的 `Tag` 批量停止一组动画。
- **链式 API**：支持序列动画、并行动画、序列中插入等待。
- **支持 Window**：常用动画对窗体本身也提供了合理支持。

命名空间统一为：`Animation.*`

---

## 1. 引用与基础用法

### 1.1 项目引用

在需要使用动画的 WPF 项目中，引用 `Animation` 类库（本仓库中的 WPF 类库项目）。

在代码文件中引入命名空间：

```csharp
using Animation.Core;
using Animation.Configs;
using Animation.Enums;
using Animation.Animations;
```

### 1.2 最简单示例

```csharp
// 按钮顺时针旋转 360 度
Anim.Play<RotateAnimation, RotateConfig>(
    myButton,
    new RotateConfig { Angle = 360, Duration = 500 });

// 窗体从上方掉落并多次弹起
Anim.Play<PhysicalDropAnimation, PhysicalDropConfig>(
    this, // Window
    new PhysicalDropConfig
    {
        Start = -100,   // 相对当前 Top 向上 100 像素
        End = 0,        // 回到当前 Top
        Mass = 1,
        Elasticity = 0.6,
        Resistance = 0.2,
        MaxBounce = 5,
        Duration = 1200
    });
```

---

## 2. 核心结构与 API

### 2.1 配置基类与接口

- `AnimationConfigBase`：所有配置类的基类
  - `int Duration`：动画时长（毫秒），默认 500。
  - `EasingType EasingType`：缓动函数类型，默认 `Linear`。
  - `string Tag`：动画标签，用于按组停止。

- `IAnimationConfig`：配置接口（由 `AnimationConfigBase` 实现）。

- `IWpfAnimation<TConfig>`：动画实现接口：
  - `AnimationController Play(UIElement element, TConfig config, Action? completed = null);`
  - `bool IsPlaying(UIElement element);`
  - `void Stop(UIElement element);`
  - `void Pause(UIElement element);`
  - `void Resume(UIElement element);`

### 2.2 入口类 `Anim`

```csharp
public static class Anim
{
    // 设置某种配置类型的全局默认配置
    public static void SetDefault<TConfig>(Action<TConfig> configAction)
        where TConfig : IAnimationConfig, new();

    // 播放动画（强类型）
    public static AnimationController Play<TAnimation, TConfig>(
        UIElement target,
        TConfig? config = null,
        Action? completed = null)
        where TAnimation : IWpfAnimation<TConfig>, new()
        where TConfig : AnimationConfigBase, new();

    // 创建序列动画
    public static AnimationSequence Sequence(UIElement target);

    // 创建并行动画
    public static AnimationSequence Parallel(UIElement target);

    // 根据标签停止动画
    public static void StopByTag(string tag);
}
```

### 2.3 链式序列 / 并行 / 等待

`AnimationSequence` 支持链式添加动画，并按“序列”或“并行”执行：

```csharp
// 序列 + 等待
Anim.Sequence(btn)
    .Then<RotateAnimation, RotateConfig>(new RotateConfig { Angle = 360 })
    .Wait(1000) // 等待 1 秒
    .Then<ScaleAnimation, ScaleConfig>(new ScaleConfig { Scale = 1.5 })
    .Start();

// 并行动画
Anim.Parallel(btn)
    .Then<RotateAnimation, RotateConfig>(new RotateConfig { Angle = 360 })
    .Then<JitterAnimation, JitterConfig>(new JitterConfig { Range = 10, MaxCount = 4 })
    .Start();
```

- `Then<TAnimation, TConfig>(TConfig? config = null)`：追加一个动画步骤。
- `Wait(int milliseconds)`：在序列中插入一个等待步骤。
- `Start()`：开始执行。

### 2.4 动画控制器 `AnimationController`

`Play` 方法返回 `AnimationController`，用于精细控制：

```csharp
var controller = Anim.Play<RotateAnimation, RotateConfig>(btn);
controller.Pause();
controller.Resume();
controller.Stop();
```

属性与方法：

- `bool IsPlaying`：是否正在播放（内部用布尔标记，不依赖 WPF 交互式状态）。
- `void Pause()` / `Resume()` / `Stop()`：控制动画。
- `AnimationController OnCompleted(Action callback)`：设置完成回调。

---

## 3. 枚举与缓动函数

### 3.1 动画轴 `AnimationAxis`

```csharp
public enum AnimationAxis
{
    X,
    Y,
    Z
}
```

用于表示旋转轴、抖动轴等（在 2D WPF 中，Z 轴通常映射为普通 Angle）。

### 3.2 缓动类型 `EasingType`

```csharp
public enum EasingType
{
    Linear,
    EaseIn,
    EaseOut,
    EaseInOut,
    ElasticIn,
    ElasticOut,
    ElasticInOut,
    BounceIn,
    BounceOut,
    BounceInOut
}
```

部分动画内部使用 `EasingType` 生成对应的 WPF `EasingFunction`。

---

## 4. 所有动画与配置总览

当前库中内置的动画与配置类型：

- **物理掉落**：`PhysicalDropAnimation` + `PhysicalDropConfig`
- **旋转**：`RotateAnimation` + `RotateConfig`
- **缩放**：`ScaleAnimation` + `ScaleConfig`
- **淡入淡出**：`FadeInOutAnimation` + `FadeInOutConfig`
- **抖动**：`JitterAnimation` + `JitterConfig`
- **翻转**：`FlipAnimation` + `FlipConfig`
- **闪烁**：`BlinkAnimation` + `BlinkConfig`
- **呼吸**：`BreatheAnimation` + `BreatheConfig`
- **位移（滑入/滑出）**：`MoveAnimation` + `MoveConfig`
- **弹出/缩回（Pop）**：`PopAnimation` + `PopConfig`
- **光晕/阴影脉冲**：`GlowPulseAnimation` + `GlowConfig`
- **列表/项逐个出现**：`ListEnterAnimation` + `ListEnterConfig`

下面分别详细说明每一种动画。

---

## 5. 物理掉落 PhysicalDropAnimation

### 5.1 配置 `PhysicalDropConfig`

- `double Start`：开始位置（像素），默认 `-100`，对窗口时为 `Window.Top + Start`。
- `double End`：结束位置（像素），默认 `0`，对窗口时为 `Window.Top + End`。
- `double Mass`：质量（默认 1），越大下落越快。
- `double Elasticity`：弹性系数（0–1，默认 0.5），越大弹跳越高。
- `double Resistance`：阻力系数（0–1，默认 0.5），越大衰减越快。
- `int MaxBounce`：最大弹跳次数（默认 20）。
- `int Duration`：动画总时间（毫秒），用于规范化时间轴。
- `EasingType EasingType` / `string Tag`：继承自基类。

### 5.2 行为说明

- 使用关键帧模拟多次「下落 ↔ 弹起」：
  - 第一段：`Start → End`（地面，EaseIn）。
  - 后续多段：`End ↔ 顶点` 往返，弹起高度按 `Elasticity * Resistance` 衰减，直到高度 < 1 像素或达到 `MaxBounce`。
- 对 **普通控件**：使用 `RenderTransform.Y` 做位移。
- 对 **Window**：直接动画 `Window.Top`，`Start/End` 为相对于当前 Top 的偏移。

### 5.3 使用示例

```csharp
// 控件掉落并弹跳
Anim.Play<PhysicalDropAnimation, PhysicalDropConfig>(
    myBorder,
    new PhysicalDropConfig
    {
        Start = -80,
        End = 0,
        Mass = 1,
        Elasticity = 0.6,
        Resistance = 0.2,
        MaxBounce = 5,
        Duration = 1000
    });

// 窗体整体掉落
Anim.Play<PhysicalDropAnimation, PhysicalDropConfig>(
    this, // Window
    new PhysicalDropConfig { Start = -120, End = 0, Duration = 1200 });
```

---

## 6. 旋转 RotateAnimation

### 6.1 配置 `RotateConfig`

- `double Angle`：旋转角度（默认 360），>0 顺时针，<0 逆时针。
- `double Speed`：旋转速度（当前实现主要参考 `Duration`，此字段预留）。
- `AnimationAxis Axis`：旋转轴，默认 `X`。在 2D 中实际映射为 `RenderTransform.Angle`。
- `int Duration`：时长（毫秒）。
- `EasingType EasingType`：缓动类型。

### 6.2 行为说明

- 使用 `RotateTransform`，围绕元素中心点 `(0.5, 0.5)` 旋转。
- 对 **Window**：自动作用于 `window.Content`，而不是原生窗口外壳。

### 6.3 使用示例

```csharp
// 按钮旋转 720 度
Anim.Play<RotateAnimation, RotateConfig>(
    myButton,
    new RotateConfig
    {
        Angle = 720,
        Duration = 1000,
        EasingType = EasingType.ElasticOut
    });

// 对窗体内容做旋转
Anim.Play<RotateAnimation, RotateConfig>(
    this, // Window
    new RotateConfig { Angle = 360, Duration = 800 });
```

---

## 7. 缩放 ScaleAnimation

### 7.1 配置 `ScaleConfig`

- `double Scale`：目标缩放比例（默认 2），>1 放大，<1 缩小。
- `double Speed`：速度参数（当前主要使用 `Duration` 控制时间）。
- `int Duration`：时长（毫秒）。

### 7.2 行为说明

- 使用 `ScaleTransform`，对 `ScaleX/ScaleY` 做等比缩放。
- 以元素中心 `(0.5, 0.5)` 为缩放中心。
- 对 **Window**：自动作用于 `window.Content`。

### 7.3 使用示例

```csharp
// 悬停时放大按钮
Anim.Play<ScaleAnimation, ScaleConfig>(
    myButton,
    new ScaleConfig { Scale = 1.2, Duration = 150 });
```

---

## 8. 淡入淡出 FadeInOutAnimation

### 8.1 配置 `FadeInOutConfig`

- `double StartOpacity`：起始透明度（0–1，默认 1）。
- `double TargetOpacity`：目标透明度（默认 0.5）。
- `int Duration`：一次「起始 → 目标 → 起始」的总时间。

### 8.2 行为说明

- 使用关键帧设置：
  - 0%：`StartOpacity`
  - 50%：`TargetOpacity`
  - 100%：`StartOpacity`
- 对 **Window** 也有效（动画 `Opacity`）。

### 8.3 使用示例

```csharp
// 控件淡入淡出一次
Anim.Play<FadeInOutAnimation, FadeInOutConfig>(
    myTextBlock,
    new FadeInOutConfig { Duration = 800, TargetOpacity = 0.2 });
```

---

## 9. 抖动 JitterAnimation

### 9.1 配置 `JitterConfig`

- `double Range`：初始抖动范围（像素，默认 10）。
- `int Speed`：每次抖动耗时（毫秒，默认 100）。
- `AnimationAxis Axis`：抖动轴（默认 `X`）。
- `int MaxCount`：最大抖动次数（默认 1）。
- `double Decay`：抖动衰减系数（0–1，默认 0.9）。

### 9.2 行为说明

- 对 **普通控件**：
  - 使用 `TranslateTransform`，在 `RenderTransform.X/Y` 上左右/上下抖动，幅度按 `Decay` 递减，最后回到 0。
- 对 **Window**：
  - 左右抖动 `Window.Left`，实现「整窗体晃动」。

### 9.3 使用示例

```csharp
// 输入错误时抖动文本框
Anim.Play<JitterAnimation, JitterConfig>(
    txtInput,
    new JitterConfig
    {
        Range = 10,
        Speed = 60,
        MaxCount = 6,
        Decay = 0.8
    });

// 整个窗体左右抖动
Anim.Play<JitterAnimation, JitterConfig>(
    this,
    new JitterConfig { Range = 15, MaxCount = 5, Speed = 50 });
```

---

## 10. 翻转 FlipAnimation

### 10.1 配置 `FlipConfig`

- `double Angle`：翻转角度（默认 180）。
- `double Speed`：速度参数（当前用 `Duration` 控制）。
- `AnimationAxis Axis`：翻转轴（在 2D 中实际映射为 `Angle`）。
- `int Duration`：时长（毫秒）。

### 10.2 行为说明

- 基于 `RotateTransform` 的简单翻转（2D），多用于 Y 轴翻面效果的视觉模拟。
- 对 **Window**：作用于 `Content`。

### 10.3 使用示例

```csharp
// 卡片翻转
Anim.Play<FlipAnimation, FlipConfig>(
    card,
    new FlipConfig { Angle = 180, Duration = 400 });
```

---

## 11. 闪烁 BlinkAnimation

### 11.1 配置 `BlinkConfig`

- `double TargetOpacity`：闪烁时的低透明度（默认 0.5）。
- `int Frequency`：闪烁的频率（单次明暗切换间隔，毫秒，默认 100）。
- `int Duration`：闪烁总时长（毫秒）。

### 11.2 行为说明

- 在 `Opacity` 上在 `1 ↔ TargetOpacity` 之间按 `Frequency` 多次切换，直至 `Duration` 结束。
- 对 **Window** 一样生效。

### 11.3 使用示例

```csharp
// 高亮提示标签闪烁 1 秒
Anim.Play<BlinkAnimation, BlinkConfig>(
    lblWarning,
    new BlinkConfig
    {
        TargetOpacity = 0.3,
        Frequency = 120,
        Duration = 1000
    });
```

---

## 12. 呼吸 BreatheAnimation

### 12.1 配置 `BreatheConfig`

- `double StartOpacity`：起始透明度（默认 1）。
- `double TargetOpacity`：呼吸的目标透明度（默认 0.5）。
- `int Frequency`：语义上的半周期时长（当前主要使用 `Duration` 控制完整周期）。
- `int Duration`：完成一次 `Start → Target → Start` 呼吸的总时间。

### 12.2 行为说明

- 使用平滑缓动（`EasingDoubleKeyFrame`）模拟轻柔的呼吸效果。
- 对 **Window** 一样有效。

### 12.3 使用示例

```csharp
// 呼吸高亮主按钮
Anim.Play<BreatheAnimation, BreatheConfig>(
    btnPrimary,
    new BreatheConfig
    {
        StartOpacity = 1,
        TargetOpacity = 0.6,
        Duration = 1000
    });
```

---

## 13. 位移 MoveAnimation

### 13.1 配置 `MoveConfig`

- `double FromX` / `double ToX`：X 方向起始/目标位移。
- `double FromY` / `double ToY`：Y 方向起始/目标位移（默认 `FromY = 20, ToY = 0`）。
- `bool UseOpacity`：是否伴随透明度变化，默认 `true`。
- `double FromOpacity` / `double ToOpacity`：透明度起始/目标值。
- `int Duration`：时长（毫秒）。

### 13.2 行为说明

- 对 **Window**：作用于 `Content` 的 `RenderTransform`。
- 对普通控件：直接操作其 `RenderTransform.X/Y`。

### 13.3 使用示例

```csharp
// 右侧滑入面板
Anim.Play<MoveAnimation, MoveConfig>(
    panelRight,
    new MoveConfig
    {
        FromX = 200,
        ToX = 0,
        FromOpacity = 0,
        ToOpacity = 1,
        Duration = 300
    });
```

---

## 14. 弹出/缩回 PopAnimation

### 14.1 配置 `PopConfig`

- `double FromScale`：起始缩放（默认 0.8）。
- `double ToScale`：最终缩放（默认 1.0）。
- `double OvershootScale`：中间超冲缩放（默认 1.1）。
- `bool UseOpacity`：是否伴随透明度变化。
- `double FromOpacity` / `double ToOpacity`：透明度起始/目标值。
- `int Duration`：时长（毫秒）。

### 14.2 行为说明

- 使用缩放关键帧实现 From → Overshoot → To 的弹出效果。
- 对 **Window**：作用于 `Content`。

### 14.3 使用示例

```csharp
// 弹出对话框内容
Anim.Play<PopAnimation, PopConfig>(
    dialogContent,
    new PopConfig
    {
        FromScale = 0.7,
        OvershootScale = 1.05,
        ToScale = 1.0,
        FromOpacity = 0,
        ToOpacity = 1,
        Duration = 250
    });
```

---

## 15. 光晕/阴影脉冲 GlowPulseAnimation

### 15.1 配置 `GlowConfig`

- `double FromBlurRadius` / `double ToBlurRadius`：模糊半径起始/目标值。
- `double FromOpacity` / `double ToOpacity`：阴影不透明度起始/目标值。
- `Color Color`：光晕/阴影颜色，默认 `DeepSkyBlue`。
- `int Duration`：完成一次「强 → 弱」脉冲的总时间。

### 15.2 行为说明

- 内部使用 `DropShadowEffect`，`ShadowDepth = 0`，制造柔和的外发光效果。
- 对 **Window**：作用于 `Content`。

### 15.3 使用示例

```csharp
// 提示按钮闪一次光晕
Anim.Play<GlowPulseAnimation, GlowConfig>(
    btnImportant,
    new GlowConfig
    {
        FromBlurRadius = 0,
        ToBlurRadius = 25,
        FromOpacity = 0,
        ToOpacity = 0.9,
        Color = Colors.Gold,
        Duration = 800
    });
```

---

## 16. 列表/项逐个出现 ListEnterAnimation

### 16.1 配置 `ListEnterConfig`

- `double Offset`：每项起始位移（Y 方向，默认 20 像素）。
- `int ItemDelay`：相邻两项启动时间的间隔（毫秒，默认 80）。
- `bool UseOpacity`：是否伴随透明度变化（默认 `true`）。
- `int Duration`：每一项自身从 Offset → 0 的动画时长（毫秒）。

### 16.2 支持的目标元素

- `Panel`（如 `StackPanel`、`Grid`、`WrapPanel` 等）：遍历其 `Children`。
- `ItemsControl`（如 `ListBox`、`ListView`）：遍历 `Items` 并获取对应的 `ItemContainer`。
- 其它元素：仅对自身应用一次动画。

### 16.3 使用示例

```csharp
// StackPanel 中的孩子依次向上滑入 + 淡入
Anim.Play<ListEnterAnimation, ListEnterConfig>(
    stackPanel,
    new ListEnterConfig
    {
        Offset = 30,
        ItemDelay = 80,
        Duration = 300,
        UseOpacity = true
    });

// ListBox 项逐个出现
Anim.Play<ListEnterAnimation, ListEnterConfig>(
    listBox,
    new ListEnterConfig
    {
        Offset = 15,
        ItemDelay = 60,
        Duration = 250,
        UseOpacity = true
    });
```

---

## 17. 全局默认配置与标签管理

### 17.1 设置默认配置

可以为任意配置类型设置全局默认值：

```csharp
// 默认所有旋转动画都 1 秒、Z 轴、弹性缓动
Anim.SetDefault<RotateConfig>(cfg =>
{
    cfg.Duration = 1000;
    cfg.EasingType = EasingType.ElasticOut;
    cfg.Axis = AnimationAxis.Z;
});
```

之后调用 `Anim.Play<RotateAnimation, RotateConfig>(btn)` 即可使用此默认参数。

### 17.2 使用 Tag 标记与按组停止

```csharp
// 播放时设置 Tag
Anim.Play<ScaleAnimation, ScaleConfig>(
    btnOk,
    new ScaleConfig { Scale = 1.2, Tag = "DialogEnter" });

Anim.Play<MoveAnimation, MoveConfig>(
    panelDialog,
    new MoveConfig { FromY = 40, ToY = 0, Tag = "DialogEnter" });

// 需要时按 Tag 停止本组动画
Anim.StopByTag("DialogEnter");
```

---

## 18. 线程安全与 Window 支持说明

- 所有动画内部都通过 `DispatcherHelper.ExecuteOnUiThread` 自动切换到 UI 线程执行，调用方无需关心线程切换。
- 对 `Window` 的支持策略：
  - **位置类**（`PhysicalDropAnimation`、`JitterAnimation` 对 Window）：直接动画 `Top` / `Left`。
  - **透明度类**（`FadeInOut`、`Blink`、`Breathe`）：直接动画 `Window.Opacity`。
  - **形变类**（`Rotate`、`Scale`、`Flip`、`Move`、`Pop`、`Glow`）：自动作用于 `window.Content`，避免原生窗口壳限制。

如果在使用过程中有新的动画需求或现有动画的交互细节需要微调，可以在保持 `IWpfAnimation<TConfig>` + 配置类模式的前提下非常方便地扩展。