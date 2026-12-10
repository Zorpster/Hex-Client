using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using MelonLoader;
using UnityEngine;
using x4m17F;

namespace ZenithClient;

internal static class GitHubLoader
{
	private const string DefaultUrl = "https://github.com/OWNER/REPO/releases/latest/download/ZenithClient.dll";

	internal static string DownloadUrl { get; set; } = DefaultUrl;
	internal static bool IsDownloading { get; private set; }

	private static readonly HttpClient http = new HttpClient();

	static GitHubLoader()
	{
		http.DefaultRequestHeaders.Add("User-Agent", "HexClient");
		http.DefaultRequestHeaders.CacheControl = new System.Net.Http.Headers.CacheControlHeaderValue
		{
			NoCache = true,
			NoStore = true
		};
	}

	internal static void Reload()
	{
		if (IsDownloading)
		{
			XhuKLn.cG434o("[<color=yellow>LOADER</color>] Already downloading...", eESlwC: true);
			return;
		}

		IsDownloading = true;
		XhuKLn.cG434o("[<color=cyan>LOADER</color>] Downloading from GitHub...", eESlwC: true);

		Thread t = new Thread(DownloadAndReplace) { IsBackground = true };
		t.Start();
	}

	private static void DownloadAndReplace()
	{
		try
		{
			string url = DownloadUrl + "?t=" + DateTimeOffset.UtcNow.ToUnixTimeSeconds();

			byte[] data = http.GetByteArrayAsync(url).GetAwaiter().GetResult();

			if (data.Length < 1024)
			{
				MelonLogger.Error("[Loader] Downloaded file too small (" + data.Length + " bytes), probably an error page");
				XhuKLn.cG434o("[<color=red>LOADER</color>] Download failed - file too small", eESlwC: true);
				IsDownloading = false;
				return;
			}

			string modsFolder = Path.Combine(Application.dataPath, "..", "Mods");
			string dllPath = Path.Combine(modsFolder, "ZenithClient.dll");
			string backupPath = dllPath + ".bak";

			if (File.Exists(dllPath))
			{
				if (File.Exists(backupPath))
					File.Delete(backupPath);
				File.Copy(dllPath, backupPath);
			}

			File.WriteAllBytes(dllPath, data);

			MelonLogger.Msg("[Loader] Downloaded " + data.Length + " bytes to " + dllPath);
			XhuKLn.cG434o("[<color=green>LOADER</color>] Downloaded! Restart game to apply.", eESlwC: true);
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[Loader] Download failed: " + ex.Message);
			XhuKLn.cG434o("[<color=red>LOADER</color>] Failed: " + ex.Message, eESlwC: true);
		}
		finally
		{
			IsDownloading = false;
		}
	}
}
