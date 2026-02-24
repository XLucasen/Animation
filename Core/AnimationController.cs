using System;
using System.Windows.Media.Animation;

namespace Animation.Core
{
    /// <summary>
    /// 动画控制器（句柄）
    /// </summary>
    public class AnimationController : IDisposable
    {
        private readonly Storyboard _storyboard;
        private Action? _completedCallback;
        private bool _isDisposed;
        private bool _isPlaying;

        public AnimationController(Storyboard storyboard)
        {
            _storyboard = storyboard ?? throw new ArgumentNullException(nameof(storyboard));
            _storyboard.Completed += OnStoryboardCompleted;
        }

        /// <summary>
        /// 动画是否正在播放
        /// </summary>
        public bool IsPlaying => _isPlaying;

        /// <summary>
        /// 由动画实现方在 Storyboard.Begin 之后调用，标记动画已开始
        /// </summary>
        public void MarkStarted()
        {
            if (_isDisposed) return;
            _isPlaying = true;
        }

        /// <summary>
        /// 暂停动画
        /// </summary>
        public void Pause()
        {
            if (_isDisposed) return;
            _storyboard.Pause();
        }

        /// <summary>
        /// 恢复动画
        /// </summary>
        public void Resume()
        {
            if (_isDisposed) return;
            _storyboard.Resume();
        }

        /// <summary>
        /// 停止动画
        /// </summary>
        public void Stop()
        {
            if (_isDisposed) return;
            _storyboard.Stop();
            _isPlaying = false;
        }

        /// <summary>
        /// 设置完成回调
        /// </summary>
        public AnimationController OnCompleted(Action callback)
        {
            _completedCallback = callback;
            return this;
        }

        private void OnStoryboardCompleted(object? sender, EventArgs e)
        {
            _isPlaying = false;
            _completedCallback?.Invoke();
            Dispose();
        }

        public void Dispose()
        {
            if (_isDisposed) return;

            _storyboard.Completed -= OnStoryboardCompleted;
            _storyboard.Stop();
            _isPlaying = false;
            _isDisposed = true;
        }
    }
}

