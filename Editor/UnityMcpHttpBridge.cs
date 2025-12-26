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
        private static int _port = 3456;

        static UnityMcpHttpBridge()
        {
            // Do not auto-start on reload/compile; provide manual control via menu.
            AssemblyReloadEvents.beforeAssemblyReload += OnBeforeAssemblyReload;
            EditorApplication.quitting += OnEditorQuit;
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
            _port = port;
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
                    // When stopping the listener, GetContext throws; ignore if not running
                    if (_running)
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

        public static void StopServer()
        {
            if (!_running) return;

            try
            {
                _running = false;
                _listener?.Stop();
                _listener?.Close();
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[MCP] Error stopping server: {e.Message}");
            }

            try
            {
                if (_listenerThread != null && _listenerThread.IsAlive)
                {
                    // Wait briefly for the listening thread to exit
                    if (!_listenerThread.Join(500))
                    {
                        try { _listenerThread.Interrupt(); } catch {}
                    }
                }
            }
            catch { }

            _listenerThread = null;
            _listener = null;

            Debug.Log("[MCP] Unity MCP HTTP Server stopped");
        }

        private static void OnBeforeAssemblyReload()
        {
            // Stop if running to prevent port conflicts on recompile
            StopServer();
        }

        private static void OnEditorQuit()
        {
            StopServer();
        }

        [MenuItem("MCP HTTP/Start Server", false, 0)]
        public static void MenuStart()
        {
            StartServer(_port);
        }

        [MenuItem("MCP HTTP/Start Server", true)]
        public static bool MenuStartValidate()
        {
            return !_running;
        }

        [MenuItem("MCP HTTP/Stop Server", false, 1)]
        public static void MenuStop()
        {
            StopServer();
        }

        [MenuItem("MCP HTTP/Stop Server", true)]
        public static bool MenuStopValidate()
        {
            return _running;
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
