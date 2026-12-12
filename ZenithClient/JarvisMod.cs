using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Threading;
using MelonLoader;
using UnityEngine;
using x4m17F;
using Y5RQF1;

namespace ZenithClient;

internal static class JarvisMod
{
	private static Process? listenProcess;
	private static Thread? readThread;
	private static Thread? errThread;
	private static volatile bool running;
	private static readonly ConcurrentQueue<string> commands = new ConcurrentQueue<string>();
	private static ModuleManager? moduleManager;
	private static string logPath = "";
	private static ModuleInfo? jarvisModule;

	internal static string Prefix { get; private set; } = "Jarvis";
	internal static string PendingPrefix = "Jarvis";
	internal static bool Enabled { get; set; }

	internal static void Initialize(ModuleManager mgr)
	{
		moduleManager = mgr;
		logPath = Path.Combine(Application.persistentDataPath, "jarvis_log.txt");
	}

	internal static void SetModule(ModuleInfo mod) => jarvisModule = mod;

	internal static void ApplyPrefix(MainConfig config)
	{
		Prefix = PendingPrefix;
		if (jarvisModule != null)
			jarvisModule.Name = Prefix;
		config.ModuleSettings["Jarvis:Prefix"] = Prefix;
		config.Save();
		if (running)
		{
			Stop();
			Start();
		}
	}

	internal static void LoadPrefix(MainConfig config)
	{
		if (config.ModuleSettings.TryGetValue("Jarvis:Prefix", out string? saved) && !string.IsNullOrEmpty(saved))
		{
			Prefix = saved;
			PendingPrefix = saved;
			if (jarvisModule != null)
				jarvisModule.Name = Prefix;
		}
	}

	internal static void Start()
	{
		if (running) return;
		running = true;
		try
		{
			string? asmLoc = typeof(JarvisMod).Assembly.Location;
			string scriptPath = "";
			if (!string.IsNullOrEmpty(asmLoc))
			{
				scriptPath = Path.Combine(Path.GetDirectoryName(asmLoc)!,
					"..", "..", "..", "vosk-model", "jarvis_vosk.py");
			}
			if (!File.Exists(scriptPath))
				scriptPath = Path.Combine("E:\\Hex", "vosk-model", "jarvis_vosk.py");
			string gameRoot = Path.Combine(MelonLoader.Utils.MelonEnvironment.GameRootDirectory, "vosk-model", "jarvis_vosk.py");
			if (!File.Exists(scriptPath) && File.Exists(gameRoot))
				scriptPath = gameRoot;

			string pythonPath = @"C:\Users\Kaden\AppData\Local\Programs\Python\Python311\python.exe";
			if (!File.Exists(pythonPath))
				pythonPath = "python";

			listenProcess = new Process();
			listenProcess.StartInfo = new ProcessStartInfo
			{
				FileName = pythonPath,
				Arguments = $"-I \"{scriptPath}\" \"{BuildModList()}\" \"{Prefix.ToLowerInvariant()}\"",
				UseShellExecute = false,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				CreateNoWindow = true
			};
			listenProcess.Start();

			readThread = new Thread(ReadLoop) { IsBackground = true };
			readThread.Start();

			errThread = new Thread(ErrLoop) { IsBackground = true };
			errThread.Start();

			XhuKLn.cG434o("[<color=#ff4444>" + Prefix.ToUpperInvariant() + "</color>] Starting...", eESlwC: true);
			MelonLogger.Msg("[Jarvis] Voice recognition process launched");
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[Jarvis] Failed to start: " + ex.Message);
			XhuKLn.cG434o("[<color=red>" + Prefix.ToUpperInvariant() + "</color>] Failed to start: " + ex.Message, eESlwC: true);
			running = false;
		}
	}

	internal static void Stop()
	{
		running = false;
		try
		{
			if (listenProcess != null && !listenProcess.HasExited)
			{
				listenProcess.Kill();
				listenProcess.Dispose();
			}
		}
		catch { }
		listenProcess = null;
		XhuKLn.cG434o("[<color=#ff4444>" + Prefix.ToUpperInvariant() + "</color>] Stopped", eESlwC: true);
	}

	private static void ReadLoop()
	{
		try
		{
			while (running && listenProcess != null && !listenProcess.HasExited)
			{
				string? line = listenProcess.StandardOutput.ReadLine();
				if (string.IsNullOrEmpty(line)) continue;
				if (line == "JARVIS_READY")
				{
					commands.Enqueue("__READY__");
					continue;
				}
				commands.Enqueue(line);
				try { File.AppendAllText(logPath, DateTime.Now.ToString("HH:mm:ss") + " | " + line + "\n"); } catch { }
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[Jarvis] ReadLoop died: " + ex.Message);
		}
		if (running)
		{
			commands.Enqueue("__DIED__");
		}
	}

	private static void ErrLoop()
	{
		try
		{
			while (running && listenProcess != null && !listenProcess.HasExited)
			{
				string? line = listenProcess.StandardError.ReadLine();
				if (!string.IsNullOrEmpty(line))
				{
					MelonLogger.Warning("[Jarvis stderr] " + line);
				}
			}
		}
		catch { }
	}

	private static string? lastActedOn;
	private static float lastActedTime;

	internal static void Update()
	{
		if (!Enabled || moduleManager == null) return;

		while (commands.TryDequeue(out string? cmd))
		{
			if (string.IsNullOrEmpty(cmd)) continue;
			if (cmd == "__READY__")
			{
				XhuKLn.cG434o("[<color=#ff4444>" + Prefix.ToUpperInvariant() + "</color>] Listening on mic!", eESlwC: true);
				MelonLogger.Msg("[Jarvis] Ready and listening");
				continue;
			}
			if (cmd == "__DIED__")
			{
				XhuKLn.cG434o("[<color=red>" + Prefix.ToUpperInvariant() + "</color>] Process died!", eESlwC: true);
				MelonLogger.Error("[Jarvis] Process exited unexpectedly");
				continue;
			}

			if (cmd == "__RESET__")
			{
				lastActedOn = null;
				continue;
			}
			MelonLogger.Msg("[Jarvis] Heard: " + cmd);
			ProcessCommand(cmd);
		}
	}

	private static bool FuzzyContains(string haystack, string needle)
	{
		string h = haystack.Replace(" ", "").Replace("'", "").Replace(".", "");
		string n = needle.Replace(" ", "").Replace("'", "").Replace(".", "");
		return h.Contains(n) || n.Contains(h);
	}

	private static void ProcessCommand(string cmd)
	{
		string lower = cmd.ToLowerInvariant().Trim();

		string prefixLower = Prefix.ToLowerInvariant();
		string prefixShort = prefixLower.Length >= 3 ? prefixLower.Substring(0, prefixLower.Length - 1) : prefixLower;
		string prefixShorter = prefixLower.Length >= 4 ? prefixLower.Substring(0, prefixLower.Length - 2) : prefixShort;
		if (!lower.Contains(prefixLower) && !lower.Contains(prefixShort) && !lower.Contains(prefixShorter))
			return;

		if (moduleManager == null) return;

		string cleaned = lower.Replace(prefixLower, "").Replace(prefixShort, "").Replace(prefixShorter, "").Trim();
		cleaned = cleaned
			.Replace("like", "fly").Replace("lie", "fly").Replace("why", "fly").Replace("high", "fly").Replace("five", "fly")
			.Replace("one", "on").Replace("won", "on")
			.Replace("beef", "speed").Replace("beat", "speed").Replace("seat", "speed")
			.Replace("no clip", "noclip").Replace("no clap", "noclip").Replace("no clep", "noclip")
			.Replace("no click", "noclip").Replace("no clit", "noclip").Replace("no club", "noclip")
			.Replace("no clay", "noclip").Replace("no klip", "noclip").Replace("no eclipse", "noclip")
			.Replace("invisible", "invis").Replace("invincible", "invis")
			.Replace("oxygen", "activate")
			.Replace("the activate", "deactivate").Replace("de activate", "deactivate")
			.Replace("d activate", "deactivate").Replace("reactivate", "deactivate");
		bool? forceState = null;
		if (cleaned.Contains("turn on") || cleaned.Contains("enable") || cleaned.Contains("activate"))
			forceState = true;
		else if (cleaned.Contains("turn off") || cleaned.Contains("disable") || cleaned.Contains("deactivate"))
			forceState = false;

		cleaned = cleaned
			.Replace("turn on", "").Replace("turn off", "")
			.Replace("enable", "").Replace("disable", "")
			.Replace("activate", "").Replace("deactivate", "")
			.Trim();

		if (cleaned.Length < 2)
		{
			XhuKLn.cG434o("[<color=#ff4444>" + Prefix.ToUpperInvariant() + "</color>] Heard: \"" + cmd + "\" (too short)", eESlwC: true);
			return;
		}

		ModuleInfo? found = null;
		int bestScore = 0;
		foreach (var mod in moduleManager.Modules)
		{
			if (mod == jarvisModule) continue;
			string modLower = mod.Name.ToLowerInvariant();
			string[] words = modLower.Split(' ');
			int score = 0;
			foreach (string w in words)
			{
				if (w.Length >= 3 && cleaned.Contains(w))
					score += w.Length * 3;
				else if (w.Length >= 3)
				{
					foreach (string spoken in cleaned.Split(' '))
					{
						if (spoken.Length >= 3 && spoken.StartsWith(w.Substring(0, Math.Min(3, w.Length))))
							score += 2;
						else if (spoken.Length >= 3 && w.StartsWith(spoken.Substring(0, Math.Min(3, spoken.Length))))
							score += 2;
					}
				}
			}
			if (score > bestScore)
			{
				bestScore = score;
				found = mod;
			}
		}

		if (found == null || bestScore < 3)
		{
			XhuKLn.cG434o("[<color=#ff4444>" + Prefix.ToUpperInvariant() + "</color>] Heard: \"" + cmd + "\" (no match)", eESlwC: true);
			return;
		}

		if (found.Name == lastActedOn)
			return;

		lastActedOn = found.Name;

		if (forceState.HasValue && !found.IsAction)
		{
			if (found.Enabled == forceState.Value)
			{
				string already = forceState.Value ? "already on" : "already off";
				XhuKLn.cG434o("[<color=#ff4444>" + Prefix.ToUpperInvariant() + "</color>] " + found.Name + " is " + already, eESlwC: true);
				return;
			}
		}

		XhuKLn.cG434o("[<color=#ff4444>" + Prefix.ToUpperInvariant() + "</color>] \"" + cmd + "\" → " + found.Name, eESlwC: true);
		moduleManager.Trigger(found);
	}

	private static string BuildModList()
	{
		if (moduleManager == null) return "fly";
		var names = new System.Collections.Generic.List<string>();
		foreach (var mod in moduleManager.Modules)
		{
			if (mod == jarvisModule) continue;
			names.Add(mod.Name.ToLowerInvariant());
		}
		return names.Count > 0 ? string.Join(",", names) : "fly";
	}
}
