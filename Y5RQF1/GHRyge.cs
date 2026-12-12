using System.Collections.Generic;
using Il2CppFusion;
using Il2CppSG.Airlock;
using Il2CppSG.Airlock.XR;
using lGb5Ax;
using ntM78X;
using UnityEngine;
using ZenithClient;
using ZGAsz7;

namespace Y5RQF1;

internal static class GHRyge
{
	internal static ConfigValue<string> VoiceWakeWords = new ConfigValue<string>("");
	internal static string SelfNameHex = "";
	internal static string PlayerNameHex = "";

	internal static bool ShowNotifications = true;

	internal static bool NotificationsOnTop = true;

	internal static float NotificationTime = 4f;

	internal static float NotificationScale = 1.2f;

	internal static float MenuScale = 1f;

	internal static bool KillNotifications;

	internal static bool DeathNotifications;

	internal static int NotificationCorner;

	internal static readonly string[] NotificationCorners = new string[4]
	{
		_003CModule_003E.wmwAxPYhuHm("#\u000e\u0015\u0015\u000e\fA3\b\u0006\t\u0015", 97),
		_003CModule_003E.wmwAxPYhuHm("\r ;; \"o\u0003*);", 79),
		_003CModule_003E.wmwAxPYhuHm("\u009f¤»ë\u0099¢¬£¿", 203),
		_003CModule_003E.wmwAxPYhuHm("\u000e5*z\u0016?<.", 90)
	};

	internal static bool ShiftFavorite;

	internal static bool ShowDescriptions = true;

	internal static bool RememberToggles;

	internal static bool ForceVrMenu;

	internal static bool VipGuiBeta;

	internal static readonly MFPdfD BetaLayout = new MFPdfD(_003CModule_003E.wmwAxPYhuHm("¹\u0086\u009f\u00a8\u009a\u0086", 239), 720, 480, 560, 1200, 360, 800);

	internal static readonly MFPdfD ClassicLayout = new MFPdfD(_003CModule_003E.wmwAxPYhuHm("ÆéäööìæÂðì", 133), 860, 530, 760, 1400, 460, 900);

	internal static readonly int[] CustomAccent = new int[3] { 255, 70, 100 };

	internal static readonly int[] CustomSecond = new int[3] { 315, 75, 100 };

	internal static int CustomThemeStyle = 1;

	internal static float SceneLoadedAt;

	internal static readonly List<int> Hats = new List<int>();

	internal static readonly List<int> Hands = new List<int>();

	internal static readonly List<int> Skins = new List<int>();

	internal static readonly List<int> Colors = new List<int>();

	internal static ConfigValue<string> SSName = new ConfigValue<string>("");

	internal static ConfigValue<string> SSAllNames = new ConfigValue<string>("");

	internal static ConfigValue<string> CustomName = new ConfigValue<string>("");

	internal static bool CosmeticsCached = false;

	internal static ConfigValue<int> PlayerRole = new ConfigValue<int>(0);

	internal static ConfigValue<int> SelfNameColor = new ConfigValue<int>(0);

	internal static ConfigValue<int> PlayerNameColor = new ConfigValue<int>(0);

	internal static bool RGBName = false;

	internal static PlayerState? RGBNameTarget;

	internal static PlayerState? SchizoBodyTarget;

	internal static bool LockRoom = false;

	internal static List<NetworkObject> CustomObjects = new List<NetworkObject>();

	internal static PlayerState? SelectedPlayer;

	internal static float NextAllCosmeticSpaz;

	internal static float NextCosmeticSpaz;

	internal static float NextPlayerCosmeticSpaz;

	internal static float chatTimer1;

	internal static float chatTimer2;

	internal static float chatTimer3;

	internal static float chatTimer4;

	internal static float chatTimer5;

	internal static float twerkTimer;

	internal static bool CrashAll = false;

	internal static bool AntiCrash = false;

	internal static bool AntiKick = true;

	internal static bool NoKickVotes = false;

	internal static bool BPAntiKick = false;

	internal static string version = _003CModule_003E.wmwAxPYhuHm("÷èôèö", 198);

	internal static bool SpazColors = false;

	internal static bool SchizoBodiesV1 = false;

	internal static bool SpazCosmetics = false;

	internal static bool PlayerSpamChat = false;

	internal static bool SpamChat = false;

	internal static bool AllSpamChat = false;

	internal static bool SpamSystemChat = false;

	internal static bool SpamErrorChat = false;

	internal static bool SpazCosmeticsGun = false;

	internal static bool TwerkAll = false;

	internal static bool TwerkPlayer = false;

	internal static bool TwerkGun = false;

	internal static bool TwerkSelf = false;

	internal static bool SpazMyCosmetics = false;

	internal static bool LagAll = false;

	internal static bool SpazAllCosmetics = false;

	internal static bool LagGun = false;

	internal static bool GameBreakGun = false;

	internal static bool GameBreakAll = false;

	internal static PlayerState? LagWho = null;

	internal static bool Speedhack = false;

	internal static bool BreakPlayerTasks = false;

	internal static bool SpazSabotages = false;

	internal static float NextShootBody = 0f;

	internal static bool Noclip = false;

	internal static bool NoCooldowns = false;

	internal static bool FlyMod = false;

	internal static ConfigValue<int> FlyUpKey = new ConfigValue<int>(38);

	internal static ConfigValue<int> FlyDownKey = new ConfigValue<int>(40);

	internal static ConfigValue<float> FlySpeed = new ConfigValue<float>(12f);

	internal static bool KickGun = false;

	internal static bool KickGunV2 = false;

	internal static bool InvisGun = false;

	internal static bool SettingPlayerInvis = false;

	internal static bool BodyGun = false;

	internal static bool BreakTasks = false;

	internal static ConfigValue<int> BodyGunPcKey = new ConfigValue<int>(2);

	internal static ConfigValue<int> BodyGunVrInput = new ConfigValue<int>(1);

	internal static bool KillGun = false;

	internal static bool LobbyDoorsToggled = false;

	internal static bool IsJumping = false;

	internal static bool _InGame = false;

	internal static ConfigValue<float> speed = new ConfigValue<float>(12f);

	internal static bool Loading => Time.time - SceneLoadedAt < 3f;

	internal static bool ShowGun
	{
		get
		{
			if (!KickGun && !KillGun && !LagGun && !GameBreakGun && !InvisGun && !SpazCosmeticsGun && !TwerkGun && !MB68Hv.TeleportGunOn && !MB68Hv.PowerupGunOn && !MB68Hv.SnailGunOn && !MB68Hv.VoteGunOn)
			{
				return KickGunV2;
			}
			return true;
		}
	}

	internal static bool IsHost
	{
		get
		{
			XRRig? rig = _7Xh12l.Rig;
			if ((UnityEngine.Object)(UnityEngine.Object)((rig != null) ? rig.PState : null) != (UnityEngine.Object)null)
			{
				return _7Xh12l.Rig.PState.PlayerId == 9;
			}
			return false;
		}
	}

	internal static bool InGame
	{
		get
		{
			if ((UnityEngine.Object)(UnityEngine.Object)_7Xh12l.Rig != (UnityEngine.Object)null)
			{
				return _InGame;
			}
			return false;
		}
	}
}
