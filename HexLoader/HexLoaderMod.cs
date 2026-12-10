using System;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Runtime.Loader;
using System.Threading;
using System.Threading.Tasks;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(HexLoader.HexLoaderMod), "HexLoader", "1.0.0", "Zorpster")]
[assembly: MelonGame("Schell Games", "Among Us 3D")]

namespace HexLoader;

public class HexLoaderMod : MelonMod
{
    private const string DownloadUrl = "https://github.com/Zorpster/Hex-Client/releases/latest/download/ZenithClient.dll";

    private static HexLoaderMod? instance;
    private CollectibleLoadContext? loadContext;
    private Assembly? clientAssembly;
    private object? mainInstance;
    private MethodInfo? updateMethod;
    private MethodInfo? guiMethod;
    private MethodInfo? sceneMethod;
    private MethodInfo? stopMethod;

    private static volatile bool reloadRequested;
    private static volatile bool isDownloading;
    private static volatile string? statusMessage;

    public override void OnInitializeMelon()
    {
        instance = this;
        MelonLogger.Msg("HexLoader initializing...");
    }

    public override void OnSceneWasLoaded(int buildIndex, string sceneName)
    {
        if (mainInstance == null && !isDownloading)
        {
            isDownloading = true;
            statusMessage = "Downloading HeX Client...";
            Task.Run(DownloadAndLoad);
        }

        try
        {
            sceneMethod?.Invoke(mainInstance, new object[] { buildIndex, sceneName });
        }
        catch (Exception ex)
        {
            MelonLogger.Warning("SceneInitialized error: " + ex.Message);
        }
    }

    public override void OnUpdate()
    {
        if (reloadRequested)
        {
            reloadRequested = false;
            DoReload();
        }

        try
        {
            updateMethod?.Invoke(mainInstance, null);
        }
        catch (Exception ex)
        {
            MelonLogger.Warning("Update error: " + ex.Message);
        }
    }

    public override void OnGUI()
    {
        if (statusMessage != null)
        {
            DrawStatusOverlay(statusMessage);
        }

        try
        {
            guiMethod?.Invoke(mainInstance, null);
        }
        catch (Exception ex)
        {
            MelonLogger.Warning("GUI error: " + ex.Message);
        }
    }

    public override void OnDeinitializeMelon()
    {
        UnloadClient();
        instance = null;
    }

    public static void RequestReload()
    {
        if (!isDownloading)
            reloadRequested = true;
    }

    public static bool IsDownloading => isDownloading;
    public static string? Status => statusMessage;

    private void DoReload()
    {
        MelonLogger.Msg("Reloading HeX Client...");
        UnloadClient();
        isDownloading = true;
        statusMessage = "Reloading HeX Client...";
        Task.Run(DownloadAndLoad);
    }

    private async Task DownloadAndLoad()
    {
        try
        {
            byte[] dllBytes = await DownloadDll();
            if (dllBytes == null || dllBytes.Length == 0)
            {
                statusMessage = "Download failed!";
                MelonLogger.Error("Downloaded DLL is empty.");
                isDownloading = false;
                return;
            }

            MelonLogger.Msg($"Downloaded ZenithClient.dll ({dllBytes.Length} bytes)");

            string tempPath = Path.Combine(Path.GetTempPath(), "HexClient_" + Guid.NewGuid().ToString("N") + ".dll");
            File.WriteAllBytes(tempPath, dllBytes);

            loadContext = new CollectibleLoadContext();
            using (var stream = new MemoryStream(dllBytes))
            {
                clientAssembly = loadContext.LoadFromStream(stream);
            }

            try { File.Delete(tempPath); } catch { }

            var mainType = clientAssembly.GetType("ZenithClient.Main");
            if (mainType == null)
            {
                MelonLogger.Error("Could not find ZenithClient.Main type in downloaded DLL.");
                statusMessage = "Load failed: Main type not found";
                isDownloading = false;
                return;
            }

            mainInstance = Activator.CreateInstance(mainType);
            updateMethod = mainType.GetMethod("Update");
            guiMethod = mainType.GetMethod("Gui");
            sceneMethod = mainType.GetMethod("SceneInitialized");
            stopMethod = mainType.GetMethod("Stop");

            var startMethod = mainType.GetMethod("Start");
            startMethod?.Invoke(mainInstance, new object?[] { null });

            MelonLogger.Msg("HeX Client loaded successfully!");
            statusMessage = null;
        }
        catch (Exception ex)
        {
            MelonLogger.Error("Failed to load HeX Client: " + ex);
            statusMessage = "Load failed: " + ex.Message;
        }
        finally
        {
            isDownloading = false;
        }
    }

    private static async Task<byte[]> DownloadDll()
    {
        using var http = new HttpClient();
        http.DefaultRequestHeaders.Add("User-Agent", "HexLoader/1.0");
        http.DefaultRequestHeaders.CacheControl = new System.Net.Http.Headers.CacheControlHeaderValue { NoCache = true, NoStore = true };

        string url = DownloadUrl + "?t=" + DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        MelonLogger.Msg("Downloading from: " + DownloadUrl);

        var response = await http.GetAsync(url);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsByteArrayAsync();
    }

    private void UnloadClient()
    {
        try
        {
            stopMethod?.Invoke(mainInstance, null);
        }
        catch (Exception ex)
        {
            MelonLogger.Warning("Stop error: " + ex.Message);
        }

        mainInstance = null;
        updateMethod = null;
        guiMethod = null;
        sceneMethod = null;
        stopMethod = null;
        clientAssembly = null;

        if (loadContext != null)
        {
            loadContext.Unload();
            loadContext = null;
        }

        GC.Collect();
        GC.WaitForPendingFinalizers();
        MelonLogger.Msg("HeX Client unloaded.");
    }

    private static void DrawStatusOverlay(string message)
    {
        float sw = Screen.width;
        float sh = Screen.height;
        GUI.color = new Color(0f, 0f, 0f, 0.7f);
        GUI.DrawTexture(new Rect(0, 0, sw, sh), Texture2D.whiteTexture);
        var style = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.RoundToInt(sh * 0.03f),
            alignment = TextAnchor.MiddleCenter
        };
        style.normal.textColor = new Color(1f, 0.65f, 0.4f);
        GUI.color = Color.white;
        GUI.Label(new Rect(0, sh * 0.45f, sw, sh * 0.1f), message, style);
    }
}

internal class CollectibleLoadContext : AssemblyLoadContext
{
    public CollectibleLoadContext() : base(isCollectible: true) { }

    protected override Assembly? Load(AssemblyName assemblyName)
    {
        return null;
    }
}
