using System;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace Animation.Helpers
{
    /// <summary>
    /// UI 线程调度助手
    /// </summary>
    public static class DispatcherHelper
    {
        /// <summary>
        /// 在 UI 线程执行操作
        /// </summary>
        public static void ExecuteOnUiThread(this DispatcherObject obj, Action action)
        {
            ArgumentNullException.ThrowIfNull(obj);
            ArgumentNullException.ThrowIfNull(action);

            if (obj.Dispatcher.CheckAccess())
            {
                action();
            }
            else
            {
                obj.Dispatcher.Invoke(action);
            }
        }

        /// <summary>
        /// 异步在 UI 线程执行操作
        /// </summary>
        public static async Task ExecuteOnUiThreadAsync(this DispatcherObject obj, Action action)
        {
            ArgumentNullException.ThrowIfNull(obj);
            ArgumentNullException.ThrowIfNull(action);

            if (obj.Dispatcher.CheckAccess())
            {
                action();
            }
            else
            {
                await obj.Dispatcher.InvokeAsync(action);
            }
        }
    }
}

