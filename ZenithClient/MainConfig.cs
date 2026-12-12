using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using Il2CppSG.Airlock;
using MelonLoader;
using UnityEngine;
using Y5RQF1;

namespace ZenithClient;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
internal sealed class MainConfig
{
	private readonly List<ModuleInfo> modules;

	private readonly string configPath = Path.Combine(Application.persistentDataPath, "ZenithConfig_v3.dat");

	internal readonly Dictionary<string, bool> PlayerToggles = new Dictionary<string, bool>();

	internal readonly Dictionary<string, string> PlayerSettings = new Dictionary<string, string>();

	internal readonly Dictionary<string, string> ModuleSettings = new Dictionary<string, string>();

	internal int MenuKey = 162;

	internal string MenuTheme = "Classic";

	internal bool TutorialSeen;

	internal bool ShowIntro = true;

	internal bool ShowWatermark = true;

	internal int VRMenuButton;

	internal readonly HashSet<string> Favorites = new HashSet<string>();

	internal readonly HashSet<string> EnabledOnLoad = new HashSet<string>();

	internal MainConfig(List<ModuleInfo> modules)
	{
		this.modules = modules;
	}

	internal void Save()
	{
		try
		{
			List<string> list = new List<string>();
			list.Add("UI|MenuKey|" + MenuKey);
			list.Add("UI|VoiceWakeWords|" + Convert.ToBase64String(Encoding.UTF8.GetBytes(GHRyge.VoiceWakeWords.Value ?? "")));
			list.Add("UI|TutorialSeen|" + TutorialSeen);
			list.Add("UI|ShowIntro|" + ShowIntro);
			list.Add("UI|ShowWatermark|" + ShowWatermark);
			list.Add("UI|ShowNotifications|" + GHRyge.ShowNotifications);
			list.Add("UI|NotificationsOnTop|" + GHRyge.NotificationsOnTop);
			list.Add("UI|NotificationTime|" + GHRyge.NotificationTime.ToString(CultureInfo.InvariantCulture));
			list.Add("UI|NotificationScale|" + GHRyge.NotificationScale.ToString(CultureInfo.InvariantCulture));
			list.Add("UI|NotificationCorner|" + GHRyge.NotificationCorner);
			list.Add("UI|MenuScale|" + GHRyge.MenuScale.ToString(CultureInfo.InvariantCulture));
			list.Add("UI|ShiftFavorite|" + GHRyge.ShiftFavorite);
			list.Add("UI|ForceVrMenu|" + GHRyge.ForceVrMenu);
			list.Add("UI|VRMenuButton|" + VRMenuButton);
			list.Add("UI|VipGuiBeta|" + GHRyge.VipGuiBeta);
			list.Add("UI|SelfNameHex|" + GHRyge.SelfNameHex);
			list.Add("UI|PlayerNameHex|" + GHRyge.PlayerNameHex);
			GHRyge.BetaLayout._73UwKO(list);
			GHRyge.ClassicLayout._73UwKO(list);
			list.Add("UI|CustomAccent|" + string.Join(",", GHRyge.CustomAccent));
			list.Add("UI|CustomSecond|" + string.Join(",", GHRyge.CustomSecond));
			list.Add("UI|CustomThemeStyle|" + GHRyge.CustomThemeStyle);
			foreach (string favorite in Favorites)
			{
				list.Add("FAV|" + favorite);
			}
			list.Add("UI|MenuTheme|" + MenuTheme);
			foreach (ModuleInfo module in modules)
			{
				list.Add(module.Name + "|" + module.Keybind + "|" + module.Value.ToString(CultureInfo.InvariantCulture));
			}
			foreach (KeyValuePair<string, bool> playerToggle in PlayerToggles)
			{
				string text = Convert.ToBase64String(Encoding.UTF8.GetBytes(playerToggle.Key));
				list.Add("PT|" + text + "|" + playerToggle.Value.ToString(CultureInfo.InvariantCulture));
			}
			foreach (KeyValuePair<string, string> playerSetting in PlayerSettings)
			{
				string text2 = Convert.ToBase64String(Encoding.UTF8.GetBytes(playerSetting.Key));
				string text3 = Convert.ToBase64String(Encoding.UTF8.GetBytes(playerSetting.Value));
				list.Add("PS|" + text2 + "|" + text3);
			}
			foreach (KeyValuePair<string, string> moduleSetting in ModuleSettings)
			{
				string text4 = Convert.ToBase64String(Encoding.UTF8.GetBytes(moduleSetting.Key));
				string text5 = Convert.ToBase64String(Encoding.UTF8.GetBytes(moduleSetting.Value));
				list.Add("MS|" + text4 + "|" + text5);
			}
			File.WriteAllLines(configPath, list);
		}
		catch (System.Exception ex)
		{
			MelonLogger.Error("Config save failed: " + ex.Message);
		}
	}

	internal void Load()
	{
		try
		{
			string text = (File.Exists(configPath) ? configPath : Path.ChangeExtension(configPath, ".txt"));
			if (!File.Exists(text))
			{
				return;
			}
			string[] array = File.ReadAllLines(text);
			foreach (string text2 in array)
			{
				string[] parts = text2.Split('|');
				if (parts.Length == 2 && parts[0] == "FAV")
				{
					Favorites.Add(parts[1]);
				}
				else if (parts.Length == 3 && parts[0] == "UI")
				{
					if (parts[1] == "MenuKey" && int.TryParse(parts[2], out var result) && MainGUI.IsBindableKey(result))
					{
						MenuKey = result;
					}
					if (parts[1] == "VoiceWakeWords")
					{
						try
						{
							GHRyge.VoiceWakeWords.Value = Encoding.UTF8.GetString(Convert.FromBase64String(parts[2]));
						}
						catch
						{
						}
					}
					if (parts[1] == "MenuTheme")
					{
						MenuTheme = parts[2];
					}
					if (parts[1] == "TutorialSeen")
					{
						TutorialSeen = parts[2] == "True";
					}
					if (parts[1] == "ShowIntro")
					{
						ShowIntro = parts[2] == "True";
					}
					if (parts[1] == "ShowWatermark")
					{
						ShowWatermark = parts[2] == "True";
					}
					if (parts[1] == "ShowNotifications")
					{
						GHRyge.ShowNotifications = parts[2] == "True";
					}
					if (parts[1] == "NotificationsOnTop")
					{
						GHRyge.NotificationsOnTop = parts[2] == "True";
					}
					if (parts[1] == "NotificationTime" && float.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
					{
						GHRyge.NotificationTime = Mathf.Clamp(result2, 1f, 10f);
					}
					if (parts[1] == "NotificationScale" && float.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
					{
						GHRyge.NotificationScale = Mathf.Clamp(result3, 0.5f, 2f);
					}
					if (parts[1] == "NotificationCorner" && int.TryParse(parts[2], out var result4))
					{
						GHRyge.NotificationCorner = Mathf.Clamp(result4, 0, 3);
					}
					if (parts[1] == "MenuScale" && float.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var resultMenuScale))
					{
						GHRyge.MenuScale = Mathf.Clamp(resultMenuScale, 0.1f, 5f);
					}
					if (parts[1] == "ShiftFavorite")
					{
						GHRyge.ShiftFavorite = parts[2] == "True";
					}
					if (parts[1] == "ForceVrMenu")
					{
						GHRyge.ForceVrMenu = parts[2] == "True";
					}
					if (parts[1] == "VRMenuButton" && int.TryParse(parts[2], out var result5))
					{
						VRMenuButton = Mathf.Clamp(result5, 0, 5);
					}
					if (parts[1] == "VipGuiBeta")
					{
						GHRyge.VipGuiBeta = parts[2] == "True";
					}
					if (parts[1] == "SelfNameHex")
					{
						GHRyge.SelfNameHex = parts[2];
					}
					if (parts[1] == "PlayerNameHex")
					{
						GHRyge.PlayerNameHex = parts[2];
					}
					GHRyge.BetaLayout.HpazKs(parts[1], parts[2]);
					GHRyge.ClassicLayout.HpazKs(parts[1], parts[2]);
					if (parts[1] == "CustomAccent")
					{
						ReadHsv(parts[2], GHRyge.CustomAccent);
					}
					if (parts[1] == "CustomSecond")
					{
						ReadHsv(parts[2], GHRyge.CustomSecond);
					}
					if (parts[1] == "CustomThemeStyle" && int.TryParse(parts[2], out var result6))
					{
						GHRyge.CustomThemeStyle = Mathf.Clamp(result6, 0, 5);
					}
				}
				else if (parts.Length == 3 && parts[0] == "PT")
				{
					string key = Encoding.UTF8.GetString(Convert.FromBase64String(parts[1]));
					PlayerToggles[key] = bool.Parse(parts[2]);
				}
				else if (parts.Length == 3 && parts[0] == "PS")
				{
					string key2 = Encoding.UTF8.GetString(Convert.FromBase64String(parts[1]));
					string value = Encoding.UTF8.GetString(Convert.FromBase64String(parts[2]));
					PlayerSettings[key2] = value;
				}
				else if (parts.Length == 3 && parts[0] == "MS")
				{
					string key3 = Encoding.UTF8.GetString(Convert.FromBase64String(parts[1]));
					string value2 = Encoding.UTF8.GetString(Convert.FromBase64String(parts[2]));
					ModuleSettings[key3] = value2;
				}
				else if (parts.Length == 3)
				{
					ModuleInfo moduleInfo = modules.Find((ModuleInfo vODk0u) => vODk0u.Name == parts[0]);
					if (moduleInfo != null)
					{
						moduleInfo.Keybind = int.Parse(parts[1]);
						moduleInfo.Value = float.Parse(parts[2], CultureInfo.InvariantCulture);
					}
				}
			}
			if (text != configPath)
			{
				Save();
			}
		}
		catch (System.Exception ex)
		{
			MelonLogger.Error("Config load failed: " + ex.Message);
		}
	}

	private static void ReadHsv(string text, int[] target)
	{
		string[] array = text.Split(',');
		if (array.Length != 3)
		{
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				target[i] = Mathf.Clamp(result, 0, (i == 0) ? 359 : 100);
			}
		}
	}

	private static bool ReadFloat(string text, out float value)
	{
		if (float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) && !float.IsNaN(value))
		{
			return !float.IsInfinity(value);
		}
		return false;
	}

	internal static string PlayerKey(string settingKey, PlayerState player)
	{
		return settingKey + ":" + player.NetworkName.Value;
	}

	internal string GetPlayerSetting(string settingName, PlayerState player, string defaultValue = "")
	{
		string key = PlayerKey("PlayerSetting:" + settingName, player);
		if (!PlayerSettings.TryGetValue(key, out string value))
		{
			return defaultValue;
		}
		return value;
	}

	internal void SetPlayerSetting(string settingName, PlayerState player, string value)
	{
		PlayerSettings[PlayerKey("PlayerSetting:" + settingName, player)] = value;
		Save();
	}

	internal T GetPlayerOption<T>(string settingName, PlayerState player, T defaultValue)
	{
		string playerSetting = GetPlayerSetting(settingName, player, Convert.ToString(defaultValue, CultureInfo.InvariantCulture) ?? "");
		try
		{
			return (T)Convert.ChangeType(playerSetting, typeof(T), CultureInfo.InvariantCulture);
		}
		catch
		{
			return defaultValue;
		}
	}

	internal void SetPlayerOption<T>(string settingName, PlayerState player, T value)
	{
		SetPlayerSetting(settingName, player, Convert.ToString(value, CultureInfo.InvariantCulture) ?? "");
	}
}
