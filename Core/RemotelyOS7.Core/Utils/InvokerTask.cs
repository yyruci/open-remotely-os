using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace RemotelyOS7.Core
{
    public class TaskContext<T> : INotifyCompletion
    {
        public string Id { get; }

        public bool IsCompleted { get; set; }

        private T? _completedResult;
        private int _id;
        private System.Timers.Timer _timeoutTimer;
        private Action? _continuationAction;
        private ConcurrentDictionary<int, object> _asyncWaiterQueue;

        private int _ok = 0;

        public TaskContext(ConcurrentDictionary<int, object> p_asyncWaiterQueue, int pid, int timeoutSpan)
        {
            _id = pid;
            _asyncWaiterQueue = p_asyncWaiterQueue;
            _asyncWaiterQueue[pid] = this;

            if (timeoutSpan > 0)
            {
                _timeoutTimer = new System.Timers.Timer();
                _timeoutTimer.Elapsed += Timer_Elapsed;
                _timeoutTimer.Interval = timeoutSpan;
                _timeoutTimer.Start();
            }
        }

        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            SetCompleted(default, false);
        }

        public void Set(T? parameter)
        {
            SetCompleted(parameter, true);
        }

        private void SetCompleted(T? parameter, bool isCompleted)
        {
            if (Interlocked.CompareExchange(ref _ok, 1, 0) == 0)
            {
                IsCompleted = isCompleted;
                _completedResult = parameter;
                _timeoutTimer?.Stop();
                if (_asyncWaiterQueue.ContainsKey(_id)) _asyncWaiterQueue.TryRemove(_id, out _);
                System.Threading.Tasks.Task.Run(() =>
                {
                    _continuationAction?.Invoke();
                    _continuationAction = null;
                });
            }
        }

        public void OnCompleted(Action? continuation)
        {
            _continuationAction = continuation;
        }

        public TaskContext<T> GetAwaiter() => this;

        public T? GetResult() => _completedResult;
    }

    public class TaskContextUtils
    {
        private ConcurrentDictionary<int, object> m_asyncWaiterQueue = new();

        /// <summary>
        /// 释放所有等待信号
        /// </summary>
        public void ReleaseSignal<T>()
        {
            var items = m_asyncWaiterQueue.Values.ToArray();
            foreach (var item in items)
            {
                if (item is TaskContext<T?> context)
                {
                    context.Set(default);
                }
            }
            m_asyncWaiterQueue.Clear();
        }

        /// <summary>
        /// 等待信号
        /// </summary>
        /// <typeparam name="T">传入的信号类型</typeparam>
        /// <param name="pid">唯一信号ID</param>
        /// <param name="pCompletedExpresstion">判断信号是否成立的表达式</param>
        /// <param name="ptimeoutSpan">超时时间</param>
        /// <returns></returns>
        public async Task<T?> WaitForSignal<T>(int pid, int ptimeoutSpan = 0)
        {
            return await new TaskContext<T?>(m_asyncWaiterQueue, pid, ptimeoutSpan);
        }

        /// <summary>
        /// 是否正在等待信号
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool IsWaiting(int id)
        {
            return m_asyncWaiterQueue.ContainsKey(id);
        }

        /// <summary>
        /// 设置信号状态
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="id"></param>
        /// <param name="parameter"></param>
        public bool SetForSignal<T>(int id, T? parameter)
        {
            if (m_asyncWaiterQueue.TryRemove(id, out var task))
            {
                TaskContext<T?>? taskContext = task as TaskContext<T?>;
                taskContext?.Set(parameter);

                return true;
            }

            return false;
        }
    }
}
