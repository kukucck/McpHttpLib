#if UNITY_EDITOR
using System;
using System.Net;
using System.Text;
using System.Threading;
using UnityEditor;
using UnityEngine;

namespace MCP.Editor
{
    [InitializeOnLoad]
    public static class UnityMcpHttpBridge
    {
        private static HttpListener _listener;
        private static Thread _listenerThread;
        private static bool _running;

        static UnityMcpHttpBridge()
        {
            StartServer(3456);
        }

        public static void StartServer(int port)
        {
            if (_running) return;

            _listener = new HttpListener();
            _listener.Prefixes.Add($"http://*:{port}/");
            _listener.Start();

            _running = true;

            _listenerThread = new Thread(ListenLoop);
            _listenerThread.IsBackground = true;
            _listenerThread.Start();

            Debug.Log($"[MCP] Unity MCP HTTP Server started on port {port}");
        }

        private static void ListenLoop()
        {
            while (_running)
            {
                try
                {
                    var context = _listener.GetContext();
                    HandleRequest(context);
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }
        }

        private static void HandleRequest(HttpListenerContext context)
        {
            string path = context.Request.Url.AbsolutePath.Trim('/');
            string responseJson;

            try
            {
                responseJson = UnityMainThreadDispatcher.Execute(() =>
                {
                    return UnityProjectScanner.Handle(path, context.Request);
                });
            }
            catch (Exception e)
            {
                responseJson = JsonUtility.ToJson(new ErrorResponse
                {
                    error = e.Message,
                    stack = e.StackTrace
                });
            }

            byte[] buffer = Encoding.UTF8.GetBytes(responseJson);
            context.Response.ContentType = "application/json";
            context.Response.ContentEncoding = Encoding.UTF8;
            context.Response.OutputStream.Write(buffer, 0, buffer.Length);
            context.Response.OutputStream.Close();
        }

        [Serializable]
        private class ErrorResponse
        {
            public string error;
            public string stack;
        }
    }
}
#endif
