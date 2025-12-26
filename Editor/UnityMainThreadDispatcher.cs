#if UNITY_EDITOR
using System;
using System.Collections.Concurrent;
using System.Threading;
using UnityEditor;

namespace MCP.Editor
{
    public static class UnityMainThreadDispatcher
    {
        private class Request
        {
            public Func<string> Action;
            public ManualResetEvent WaitHandle;
            public string Result;
            public Exception Exception;
        }

        private static readonly ConcurrentQueue<Request> Queue = new ConcurrentQueue<Request>();

        static UnityMainThreadDispatcher()
        {
            EditorApplication.update += Update;
        }

        public static string Execute(Func<string> action)
        {
            var req = new Request
            {
                Action = action,
                WaitHandle = new ManualResetEvent(false)
            };

            Queue.Enqueue(req);
            req.WaitHandle.WaitOne();

            if (req.Exception != null)
                throw req.Exception;

            return req.Result;
        }

        private static void Update()
        {
            while (Queue.TryDequeue(out var req))
            {
                try
                {
                    req.Result = req.Action();
                }
                catch (Exception e)
                {
                    req.Exception = e;
                }
                finally
                {
                    req.WaitHandle.Set();
                }
            }
        }
    }
}
#endif