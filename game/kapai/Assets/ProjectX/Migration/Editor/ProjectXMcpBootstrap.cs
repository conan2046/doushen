using System;
using System.IO;
using System.Threading.Tasks;
using MCPForUnity.Editor.Services;
using UnityEditor;
using UnityEngine;

namespace ProjectX.Migration.Editor
{
    public static class ProjectXMcpBootstrap
    {
        private const string LocalBaseUrl = "http://127.0.0.1:8080";

        [InitializeOnLoadMethod]
        private static void StartFromOneShotMarker()
        {
            string marker = Path.GetFullPath(Path.Combine(Application.dataPath,
                "../../../.local/start-unity-mcp.once"));
            if (!File.Exists(marker)) return;
            File.Delete(marker);
            EditorApplication.delayCall += StartHttpForCurrentSession;
        }

        [MenuItem("ProjectX/MCP/Start HTTP For Current Session")]
        public static async void StartHttpForCurrentSession()
        {
            EditorConfigurationCache.Instance.SetUseHttpTransport(true);
            EditorPrefs.SetString("MCPForUnity.HttpTransportScope", "local");
            EditorPrefs.SetString("MCPForUnity.HttpUrl", LocalBaseUrl);
            EditorPrefs.SetBool("MCPForUnity.HttpServerLaunchConfirmed", true);
            EditorPrefs.SetBool("MCPForUnity.AutoStartOnLoad", false);

            if (!MCPServiceLocator.Server.IsLocalHttpServerReachable() &&
                !MCPServiceLocator.Server.StartLocalHttpServer(quiet: true))
            {
                Debug.LogError("ProjectX MCP: failed to launch the local HTTP server.");
                return;
            }

            DateTime deadline = DateTime.UtcNow.AddMinutes(2);
            while (!MCPServiceLocator.Server.IsLocalHttpServerReachable())
            {
                if (DateTime.UtcNow >= deadline)
                {
                    MCPServiceLocator.Server.LogLocalHttpServerLaunchFailure();
                    return;
                }

                await Task.Delay(500);
            }

            bool connected = await MCPServiceLocator.Bridge.StartAsync();
            if (connected)
                Debug.Log("ProjectX MCP: HTTP server and Unity bridge connected at " + LocalBaseUrl + "/mcp");
            else
                Debug.LogError("ProjectX MCP: HTTP server started, but the Unity bridge failed to connect.");
        }

        [MenuItem("ProjectX/MCP/Stop HTTP Session")]
        public static async void StopHttpSession()
        {
            await MCPServiceLocator.Bridge.StopAsync();
            MCPServiceLocator.Server.StopManagedLocalHttpServer();
            Debug.Log("ProjectX MCP: HTTP session stopped.");
        }
    }
}
