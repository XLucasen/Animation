using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using Animation.Configs;
using Animation.Interfaces;

namespace Animation.Core
{
    /// <summary>
    /// 序列/并行动画管理器（链式 API）
    /// </summary>
    public class AnimationSequence
    {
        private readonly UIElement _target;
        private readonly bool _isParallel;
        // 每个步骤接收一个“下一步”回调，用于串联执行
        private readonly List<Action<Action>> _steps = [];

        public AnimationSequence(UIElement target, bool isParallel = false)
        {
            _target = target ?? throw new ArgumentNullException(nameof(target));
            _isParallel = isParallel;
        }

        /// <summary>
        /// 添加下一个动画（序列执行）
        /// </summary>
        public AnimationSequence Then<TAnimation, TConfig>(TConfig? config = null)
            where TAnimation : IWpfAnimation<TConfig>, new()
            where TConfig : AnimationConfigBase, new()
        {
            _steps.Add(next =>
            {
                var controller = Anim.Play<TAnimation, TConfig>(_target, config);
                controller.OnCompleted(next);
            });
            return this;
        }

        /// <summary>
        /// 在序列中插入一个等待步骤（毫秒）
        /// </summary>
        public AnimationSequence Wait(int milliseconds)
        {
            if (milliseconds <= 0)
            {
                return this;
            }

            _steps.Add(next =>
            {
                // 在 UI 线程上触发异步延时，结束后执行下一步
                _target.Dispatcher.InvokeAsync(async () =>
                {
                    await Task.Delay(milliseconds);
                    next();
                });
            });

            return this;
        }

        /// <summary>
        /// 开始执行动画序列/并行
        /// </summary>
        public void Start()
        {
            if (_steps.Count == 0) return;

            if (_isParallel)
            {
                // 并行执行所有动画
                foreach (var step in _steps)
                {
                    // 并行动画不关心顺序，将“下一步”设为空操作
                    step(() => { });
                }
            }
            else
            {
                // 序列执行（递归）
                ExecuteSequence(0);
            }
        }

        // 递归执行序列动画
        private void ExecuteSequence(int index)
        {
            if (index >= _steps.Count) return;

            _steps[index](() => ExecuteSequence(index + 1));
        }
    }
}

