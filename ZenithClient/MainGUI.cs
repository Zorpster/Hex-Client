using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using _4UkLzx;
using ArCMp7;
using HarmonyLib;
using Il2CppFusion;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSG.Airlock;
using Il2CppSG.Airlock.Network;
using Il2CppSG.Airlock.XR;
using jW3GPk;
using lGb5Ax;
using m1HGWN;
using MelonLoader;
using ntM78X;
using UnityEngine;
using UnityEngine.InputSystem;
using x4m17F;
using Y5RQF1;
using ZGAsz7;

namespace ZenithClient;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
internal sealed class MainGUI
{
	[Obfuscation(Exclude = true, ApplyToMembers = true)]
	[HarmonyPatch(typeof(UITransformInputModule), "Process")]
	internal static class MenuClickThroughPatch
	{
		private static bool Prefix()
		{
			return !MouseOverMenu;
		}
	}

	private enum ResetRequest
	{
		None,
		Keybinds,
		AllConfig
	}

	private enum ThemeEffect
	{
		Classic,
		Solid,
		Flow,
		Lava,
		Water,
		Aurora,
		Prism
	}

	private enum TutorialTarget
	{
		Window,
		Sidebar,
		Search,
		Content,
		Players
	}

	private string? activeTextControl;

	private readonly System.Collections.Generic.Dictionary<string, float> toggleSlides = new System.Collections.Generic.Dictionary<string, float>();

	private string pendingWord = "";

	private static readonly (int[] First, int[] Second)[] ThemePresets = new (int[], int[])[12]
	{
		(new int[3] { 150, 70, 90 }, new int[3] { 190, 80, 85 }),
		(new int[3] { 45, 85, 100 }, new int[3] { 330, 60, 95 }),
		(new int[3] { 210, 60, 70 }, new int[3] { 260, 45, 80 }),
		(new int[3] { 330, 45, 100 }, new int[3] { 20, 50, 100 }),
		(new int[3] { 15, 85, 100 }, new int[3] { 45, 80, 100 }),
		(new int[3] { 300, 40, 100 }, new int[3] { 200, 40, 100 }),
		(new int[3] { 130, 70, 55 }, new int[3] { 90, 60, 70 }),
		(new int[3] { 350, 85, 75 }, new int[3] { 15, 80, 40 }),
		(new int[3] { 235, 65, 95 }, new int[3] { 270, 70, 60 }),
		(new int[3] { 195, 90, 85 }, new int[3] { 225, 80, 55 }),
		(new int[3] { 290, 90, 100 }, new int[3] { 175, 90, 100 }),
		(new int[3] { 5, 90, 90 }, new int[3] { 35, 95, 100 })
	};

	private static readonly int[] DefaultAccent = new int[3] { 255, 70, 100 };

	private static readonly int[] DefaultSecond = new int[3] { 315, 75, 100 };

	private Texture2D? circle;

	private Texture2D? square;

	private Texture2D? whiteFade;

	private Texture2D? blackFade;

	private Texture2D? rainbow;

	private readonly Texture2D?[] presetTextures = new Texture2D[ThemePresets.Length];

	private bool editingSecond;

	private int picking = -1;

	private static Texture2D? starTexture;

	private const float IntroDuration = 2.2f;

	private const float IntroFadeStart = 1.6f;

	private const int IntroStarCount = 36;

	private static readonly Color IntroTop = new Color(0.18f, 0.04f, 0.02f, 1f);

	private static readonly Color IntroBottom = new Color(0.05f, 0.01f, 0.01f, 1f);

	private static readonly Color IntroAccent = new Color(0.95f, 0.35f, 0.1f, 1f);

	private static readonly Color IntroAccentLight = new Color(1f, 0.65f, 0.4f, 1f);

	private float introT = -1f;
	private int introLastFrame = -1;
	private const float INTRO_SPEED = 1f / 2.2f;
	internal bool IntroActive => introT >= 0f && introT < 1f;
	private bool introPlayed;

	private Vector4[]? introStars;

	private Texture2D? introGradient;

	private GUIStyle? introTitleStyle;

	private GUIStyle? introClientStyle;

	private GUIStyle? introSmallStyle;

	private bool showLicenseKey;

	private GUIStyle? licenseValueStyle;

	private GUIStyle? licenseCaptionStyle;

	private GUIStyle? licenseStatusStyle;

	private string CurrentPage = "Client";

	private readonly System.Collections.Generic.Dictionary<string, Action> pages;

	private string searchText = "";

	private string playerSearchText = "";

	private string playerControlSearchText = "";

	private Rect windowRect = new Rect(100f, 70f, 860f, 530f);

	private bool guiVisible = true;

	private bool dragging;

	private int dragControl;

	private Vector2 dragOffset;

	private Vector2 gridScroll = Vector2.zero;

	private Vector2 playerScroll = Vector2.zero;

	private Vector2 playerControlScroll = Vector2.zero;

	private Vector2 settingsScroll = Vector2.zero;
	private Vector2 sidebarScroll = Vector2.zero;

	private ModuleInfo? settingsTarget;
	private ModuleInfo? selfColorModule;

	private bool editingText;

	private readonly HashSet<string> zenithControlNames = new HashSet<string>();

	private readonly ModuleManager manager;

	private float layoutScale = 1f;

	private float layoutOpacity = 1f;

	private string fpsText = "";

	private float fpsTime;

	private int fpsFrames;

	private readonly System.Collections.Generic.Dictionary<string, Rect> navRects = new System.Collections.Generic.Dictionary<string, Rect>();

	private GUIStyle? scrollbarStyle;

	private GUIStyle? scrollbarThumbStyle;

	private const int VkLeftMouse = 1;

	private bool keyWasDown;

	private bool listeningForKey;

	private const float DescribedCardHeight = 84f;

	private GUIStyle? wrapStyle;

	private GUIStyle? wrapSource;

	private const string DiscordInvite = "discord.gg/TdSwH6ea93";

	private int watermarkFrames;

	private float watermarkWindowStart;

	private int watermarkFps;

	private string watermarkPing = "--";

	private GUIStyle? watermarkTitleStyle;

	private GUIStyle? watermarkLineStyle;

	private GUIStyle? watermarkSubStyle;

	private string settingsPage = "Menu";

	private static readonly string[] VipTabs = new string[4] { "GUI", "Menu", "Notifications", "VR" };

	private static readonly string[] BasicTabs = new string[4] { "Menu", "Notifications", "VR", "GUI" };

	private bool pendingSave;

	private Rect lockedRect;

	private GUIStyle? vipTagStyle;

	private static readonly Color VipGold = new Color(0.96f, 0.76f, 0.26f, 1f);

	internal static bool MouseOverMenu;

	private static readonly int[] BindableKeys = Enumerable.Range(65, 26).Concat(Enumerable.Range(48, 10)).Concat(Enumerable.Range(112, 24))
		.Concat(new int[21]
		{
			32, 162, 163, 160, 161, 164, 165, 9, 13, 8,
			20, 33, 34, 35, 36, 37, 38, 39, 40, 45,
			46
		})
		.ToArray();

	private readonly HashSet<int> heldBeforeCapture = new HashSet<int>();

	private static readonly int[] ShootBindableKeys = new int[5] { 1, 2, 4, 5, 6 }.Concat(BindableKeys).ToArray();

	private Action<int>? customKeybind;

	private float bindingClickBlockUntil;

	private bool bindingMenuKey;

	private string keybindMessage = "";

	private Vector2 menuSettingsScroll;

	private ResetRequest pendingReset;

	private readonly System.Collections.Generic.List<(bool IsKeybind, Action Reset)> settingResets = new System.Collections.Generic.List<(bool, Action)>();

	private static readonly (string Name, Color Accent, Color Secondary, ThemeEffect Effect)[] Themes = new (string, Color, Color, ThemeEffect)[34]
	{
		("Classic", Hex(8745210u), Hex(8745210u), ThemeEffect.Classic),
		("Solid Purple", Hex(8866293u), Hex(8866293u), ThemeEffect.Solid),
		("Solid Blue", Hex(3763711u), Hex(3763711u), ThemeEffect.Solid),
		("Solid Red", Hex(15479125u), Hex(15479125u), ThemeEffect.Solid),
		("Solid Green", Hex(1950844u), Hex(1950844u), ThemeEffect.Solid),
		("Solid Cyan", Hex(1229782u), Hex(1229782u), ThemeEffect.Solid),
		("Solid Pink", Hex(15291558u), Hex(15291558u), ThemeEffect.Solid),
		("Solid Orange", Hex(15764277u), Hex(15764277u), ThemeEffect.Solid),
		("Solid Gold", Hex(14595920u), Hex(14595920u), ThemeEffect.Solid),
		("Solid Mint", Hex(5953713u), Hex(5953713u), ThemeEffect.Solid),
		("Solid Lavender", Hex(11309541u), Hex(11309541u), ThemeEffect.Solid),
		("Solid Navy", Hex(3430316u), Hex(3430316u), ThemeEffect.Solid),
		("Solid Burgundy", Hex(11880040u), Hex(11880040u), ThemeEffect.Solid),
		("Solid Graphite", Hex(9213355u), Hex(9213355u), ThemeEffect.Solid),
		("Solid Black", Hex(4343377u), Hex(4343377u), ThemeEffect.Solid),
		("Purple", Hex(8465407u), Hex(16721294u), ThemeEffect.Aurora),
		("Blue", Hex(1527295u), Hex(56319u), ThemeEffect.Water),
		("Red", Hex(15536703u), Hex(16742410u), ThemeEffect.Flow),
		("Emerald", Hex(51052u), Hex(58815u), ThemeEffect.Aurora),
		("Cyan", Hex(52712u), Hex(5052927u), ThemeEffect.Flow),
		("Rose", Hex(16066201u), Hex(8791551u), ThemeEffect.Prism),
		("Amber", Hex(16747264u), Hex(15604040u), ThemeEffect.Lava),
		("Ice", Hex(4841471u), Hex(5794815u), ThemeEffect.Prism),
		("Graphite", Hex(5727619u), Hex(48075u), ThemeEffect.Flow),
		("RGB", Color.white, Color.white, ThemeEffect.Prism),
		("Blue Magenta", Hex(1319406u), Hex(15728835u), ThemeEffect.Flow),
		("Magenta Cyan", Hex(15335627u), Hex(56302u), ThemeEffect.Prism),
		("Lava", Hex(10159892u), Hex(16745472u), ThemeEffect.Lava),
		("Ocean", Hex(277160u), Hex(54709u), ThemeEffect.Water),
		("Aurora", Hex(4788406u), Hex(56714u), ThemeEffect.Aurora),
		("Sunset", Hex(10819279u), Hex(16737792u), ThemeEffect.Flow),
		("Pastel RGB", Color.white, Color.white, ThemeEffect.Prism),
		("Midnight", Hex(1576560u), Hex(13312767u), ThemeEffect.Aurora),
		("VIP Custom", Color.white, Color.white, ThemeEffect.Flow)
	};

	private const string CustomTheme = "VIP Custom";

	private static readonly ThemeEffect[] CustomEffects = new ThemeEffect[6]
	{
		ThemeEffect.Solid,
		ThemeEffect.Flow,
		ThemeEffect.Aurora,
		ThemeEffect.Water,
		ThemeEffect.Lava,
		ThemeEffect.Prism
	};

	private static readonly string[] CustomEffectNames = new string[6] { "Solid", "Flow", "Aurora", "Water", "Lava", "Prism" };

	private string appliedTheme = "";

	private int activeTheme;

	private int themeFrame = -1;

	private Color secondaryAccent;

	private Color cardSecondary;

	private const float SidebarWidth = 176f;

	private const float CardWidth = 188f;

	private const float CardHeight = 68f;

	private const float CardGap = 12f;

	internal static Color ThemeAccent = new Color(0.57f, 0.45f, 0.99f, 1f);

	internal static Color ThemeCard = new Color(0.155f, 0.125f, 0.29f, 1f);

	internal static Color ThemeActive = new Color(0.37f, 0.27f, 0.82f, 1f);

	internal static Color ThemePanel = new Color(0.11f, 0.085f, 0.22f, 1f);

	private Color ColorBackgroundTop = new Color(0.1f, 0.095f, 0.19f, 0.98f);

	private Color ColorBackgroundBottom = new Color(0.045f, 0.045f, 0.09f, 0.98f);

	private Color ColorSidebar = new Color(0.06f, 0.06f, 0.11f, 1f);

	private Color ColorCard = new Color(0.14f, 0.13f, 0.24f, 1f);

	private Color ColorCardActive = new Color(0.33f, 0.26f, 0.72f, 0.9f);

	private Color ColorAccent = new Color(0.52f, 0.44f, 0.98f, 1f);

	private Color ColorBorder = new Color(0.52f, 0.44f, 0.98f, 0.3f);

	private static readonly Color ColorText = new Color(0.95f, 0.95f, 0.98f, 1f);

	private static readonly Color ColorTextMuted = new Color(0.58f, 0.58f, 0.68f, 1f);

	private Color ColorIconBox = new Color(0.22f, 0.2f, 0.36f, 1f);

	private readonly System.Collections.Generic.Dictionary<Texture2D, GUIStyle> surfaceStyles = new System.Collections.Generic.Dictionary<Texture2D, GUIStyle>();

	private readonly System.Collections.Generic.Dictionary<GUIStyle, GUIStyle> centeredTextStyles = new System.Collections.Generic.Dictionary<GUIStyle, GUIStyle>();

	private bool texturesReady;

	private bool fontsReady;

	private Texture2D panelTexture;

	private Texture2D panelBorderTexture;

	private Texture2D sidebarTexture;

	private Texture2D cardTexture;

	private Texture2D cardActiveTexture;

	private Texture2D iconBoxTexture;

	private Texture2D gearIconTexture;

	private Texture2D searchBarTexture;

	private Texture2D toggleOnTexture;

	private Texture2D toggleOffTexture;

	private Texture2D switchThumbTexture;

	private Texture2D sliderTrackTexture;

	private Texture2D sliderFillTexture;

	private Texture2D popupTexture;

	private Texture2D mountainLogoTexture;

	private static Texture2D? logo;

	private Texture2D logoGlowTexture;

	private Texture2D classicGradientTexture;

	private GUIStyle labelStyle;

	private GUIStyle mutedLabelStyle;

	private GUIStyle smallMutedStyle;

	private GUIStyle titleStyle;

	private GUIStyle cardTitleStyle;

	private GUIStyle moduleTitleStyle;

	private GUIStyle navLabelStyle;

	private GUIStyle navLabelActiveStyle;

	private GUIStyle searchFieldStyle;

	private GUIStyle smallLeftStyle;

	private GUIStyle searchPlaceholderStyle;

	private GUIStyle toggleStateStyle;

	private const int GradientFrames = 24;

	private readonly System.Collections.Generic.Dictionary<(ThemeEffect Effect, bool Card), Texture2D[]> gradientCache = new System.Collections.Generic.Dictionary<(ThemeEffect, bool), Texture2D[]>();

	private float gradientPosition;

	private const float OpenAnimSeconds = 0.28f;

	private const float OpenStartScale = 0.92f;

	private const float TypeSpeed = 42f;

	private const float SidebarWidthValue = 176f;

	private static readonly Color TutorialAccent = new Color(0.52f, 0.44f, 0.98f, 1f);

	private static readonly Color TutorialAccentLight = new Color(0.77f, 0.71f, 1f, 1f);

	private bool tutorialOpen;

	private int tutorialPage;

	private float tutorialPageStart;

	private float tutorialShownAt;

	private float openedAt = -10f;

	private Rect spotlightRect;

	private Rect lastSearchRect;

	private bool spotlightReady;

	private GUIStyle? tutorialTitleStyle;

	private GUIStyle? tutorialBodyStyle;

	private GUIStyle? tutorialStepStyle;

	private Texture2D? tutorialDimTexture;

	private Texture2D? tutorialGlowTexture;

	private Texture2D? tutorialCardTexture;

	private PlayerState? selectedPlayer
	{
		get
		{
			return GHRyge.SelectedPlayer;
		}
		set
		{
			GHRyge.SelectedPlayer = value;
		}
	}

	private MainConfig config => manager.Config;

	private System.Collections.Generic.List<ModuleInfo> modules => manager.Modules;

	private System.Collections.Generic.List<PlayerActionInfo> playerActions => manager.PlayerActions;

	private static MFPdfD? ClassicLayout
	{
		get
		{
			if (!ModuleManager.IsVip)
			{
				return null;
			}
			return GHRyge.ClassicLayout;
		}
	}

	internal static bool EditingControls { get; private set; }

	internal static bool Visible { get; private set; }

	private static bool DescriptionsOn => false;

	private ThemeEffect CurrentEffect
	{
		get
		{
			if (!(Themes[activeTheme].Name == "VIP Custom"))
			{
				return Themes[activeTheme].Effect;
			}
			return CustomEffects[GHRyge.CustomThemeStyle];
		}
	}

	internal static int PresetCount => ThemePresets.Length;

	internal static string StyleName => CustomEffectNames[GHRyge.CustomThemeStyle];

	internal static string CustomThemeName => "VIP Custom";

	internal static Texture2D Logo
	{
		get
		{
			if (!((UnityEngine.Object)(UnityEngine.Object)logo != (UnityEngine.Object)null))
			{
				return logo = CreateHoneycombTexture(48, 48);
			}
			return logo;
		}
	}

	private byte[] pendingLogoBytes;

	private void DownloadLogoAsync()
	{
		System.Threading.Tasks.Task.Run(() =>
		{
			try
			{
				using var http = new System.Net.Http.HttpClient();
				http.DefaultRequestHeaders.UserAgent.ParseAdd("HexClient");
				pendingLogoBytes = http.GetByteArrayAsync("https://github.com/Zorpster/Hex-Client/releases/latest/download/hex-icon.png").Result;
			}
			catch { }
		});
	}

	private void ApplyPendingLogo()
	{
		if (pendingLogoBytes == null) return;
		byte[] data = pendingLogoBytes;
		pendingLogoBytes = null;
		try
		{
			Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
			tex.hideFlags = (HideFlags)61;
			tex.filterMode = FilterMode.Bilinear;
			if (ImageConversion.LoadImage(tex, data))
			{
				int w = tex.width, h = tex.height;
				float radius = Mathf.Min(w, h) * 0.05f;
				for (int py = 0; py < h; py++)
				{
					for (int px = 0; px < w; px++)
					{
						float cdx = 0, cdy = 0;
						if (px < radius && py < radius) { cdx = radius - px; cdy = radius - py; }
						else if (px > w - radius && py < radius) { cdx = px - (w - radius); cdy = radius - py; }
						else if (px < radius && py > h - radius) { cdx = radius - px; cdy = py - (h - radius); }
						else if (px > w - radius && py > h - radius) { cdx = px - (w - radius); cdy = py - (h - radius); }
						if (cdx * cdx + cdy * cdy > radius * radius)
							tex.SetPixel(px, py, new Color(0, 0, 0, 0));
					}
				}
				tex.Apply();
				mountainLogoTexture = tex;
			}
		}
		catch { }
	}

	private static Texture2D CreateHoneycombTexture(int w, int h)
	{
		Texture2D tex = new Texture2D(w, h, (TextureFormat)4, false);
		tex.hideFlags = (HideFlags)61;
		tex.filterMode = (FilterMode)1;
		Color fill = new Color(0.62f, 0.32f, 0.32f, 1f);
		Color edge = new Color(0.55f, 0.04f, 0.04f, 1f);
		Color clear = new Color(0f, 0f, 0f, 0f);
		float cx = w * 0.5f, cy = h * 0.5f;
		float outerR = w * 0.46f;
		float cellR = outerR * 0.28f;
		float edgeThick = 1.8f;
		for (int y = 0; y < h; y++)
		{
			for (int x = 0; x < w; x++)
			{
				float dx = x - cx, dy = y - cy;
				if (!InHexagon(dx, dy, outerR))
				{
					tex.SetPixel(x, y, clear);
					continue;
				}
				if (!InHexagon(dx, dy, outerR - edgeThick))
				{
					tex.SetPixel(x, y, edge);
					continue;
				}
				float[][] cells = new float[][] {
					new float[] {0, 0},
					new float[] {cellR * 1.73f, 0},
					new float[] {-cellR * 1.73f, 0},
					new float[] {cellR * 0.865f, cellR * 1.5f},
					new float[] {-cellR * 0.865f, cellR * 1.5f},
					new float[] {cellR * 0.865f, -cellR * 1.5f},
					new float[] {-cellR * 0.865f, -cellR * 1.5f},
				};
				bool inAnyCell = false;
				bool onCellEdge = false;
				for (int c = 0; c < cells.Length; c++)
				{
					float cdx = dx - cells[c][0], cdy = dy - cells[c][1];
					if (InHexagon(cdx, cdy, cellR))
					{
						inAnyCell = true;
						if (!InHexagon(cdx, cdy, cellR - edgeThick * 0.8f))
							onCellEdge = true;
						break;
					}
				}
				if (onCellEdge || !inAnyCell)
					tex.SetPixel(x, y, edge);
				else
					tex.SetPixel(x, y, fill);
			}
		}
		tex.Apply();
		return tex;
	}

	private static bool InHexagon(float px, float py, float r)
	{
		float ax = Mathf.Abs(px), ay = Mathf.Abs(py);
		return ay <= r * 0.866f && ax <= r && ax + ay * 0.577f <= r;
	}

	private string DrawTextInput(Rect rect, string value, string control, int maxLength = int.MaxValue)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		bool flag = GUI.enabled && (int)Event.current.type == 0 && Event.current.button == 0 && rect.Contains(Event.current.mousePosition);
		if (flag)
		{
			activeTextControl = control;
		}
		int num;
		if (GUI.enabled)
		{
			num = ((activeTextControl == control) ? 1 : 0);
			if (num != 0)
			{
				goto IL_006a;
			}
		}
		else
		{
			num = 0;
		}
		if (GUI.GetNameOfFocusedControl() == control)
		{
			GUI.FocusControl((string)null);
		}
		goto IL_006a;
		IL_006a:
		GUI.SetNextControlName(control);
		zenithControlNames.Add(control);
		string result = GUI.TextField(rect, value, maxLength, searchFieldStyle);
		if (flag)
		{
			GUI.FocusControl(control);
		}
		if (num == 0)
		{
			return value;
		}
		editingText = true;
		return result;
	}

	private Rect DrawCardBackground(Rect rect, Texture2D texture, bool alwaysOn, bool forcePressed = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		Color color = GUI.color;
		bool flag = GUI.enabled && rect.Contains(Event.current.mousePosition);
		bool flag2 = forcePressed || (flag && (GetAsyncKeyState(1) & 0x8000) != 0);
		float num = (flag2 ? 0.82f : 1f);
		GUI.color = new Color(color.r * num, color.g * num, color.b * num, color.a);
		DrawSurface(rect, texture);
		GUI.color = color;
		if (flag && !flag2 && texture == cardTexture)
		{
			DrawSurfaceLayer(rect, cardTexture, new Color(1f, 1f, 1f, 0.06f));
		}
		return rect;
	}

	private void DrawSurface(Rect rect, Texture2D texture)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		DrawSurfaceLayer(rect, texture, SurfaceColor(texture));
		if (texture == panelTexture || texture == popupTexture)
		{
			DrawThemeGradient(rect, card: false, ColorBackgroundBottom);
		}
		else if (texture == cardTexture || texture == cardActiveTexture)
		{
			DrawThemeGradient(rect, card: true, cardSecondary);
		}
	}

	private void DrawSurfaceLayer(Rect rect, Texture2D texture, Color tint)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (!surfaceStyles.TryGetValue(texture, out GUIStyle value))
		{
			value = new GUIStyle();
			value.normal.background = texture;
			int num = Mathf.Min(10, Mathf.Min(((Texture)texture).width, ((Texture)texture).height) / 3);
			value.border = new RectOffset(num, num, num, num);
			surfaceStyles.Add(texture, value);
		}
		Color color = GUI.color;
		GUI.color = color * tint;
		if ((int)Event.current.type == 7)
		{
			value.Draw(rect, false, false, false, false);
		}
		GUI.color = color;
	}

	private bool DrawTextButton(Rect rect, string label, Texture2D baseTexture, GUIStyle textStyle)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0036: Expected Obj, but got Unknown
		DrawCardBackground(rect, baseTexture, alwaysOn: true);
		if (!centeredTextStyles.TryGetValue(textStyle, out GUIStyle value))
		{
			value = new GUIStyle(textStyle)
			{
				alignment = (TextAnchor)4,
				padding = new RectOffset()
			};
			centeredTextStyles.Add(textStyle, value);
		}
		GUI.Label(rect, label, value);
		return GUI.Button(rect, "", GUIStyle.none);
	}

	private void DrawToggleState(Rect rect, bool enabled, string key = "")
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		float num = (enabled ? 1f : 0f);
		float value = num;
		if (key.Length > 0)
		{
			if (!toggleSlides.TryGetValue(key, out value))
			{
				value = num;
			}
			if ((int)Event.current.type == 7)
			{
				value = (toggleSlides[key] = Mathf.MoveTowards(value, num, Time.unscaledDeltaTime * 8f));
			}
		}
		Rect rect2 = new Rect(rect.x, rect.y, 40f, 20f);
		Color color = GUI.color;
		DrawSurface(rect2, toggleOffTexture);
		GUI.color = new Color(color.r, color.g, color.b, color.a * value);
		DrawSurface(rect2, toggleOnTexture);
		GUI.color = color;
		DrawSurface(new Rect(rect2.x + 3f + 20f * value, rect2.y + 3f, 14f, 14f), switchThumbTexture);
	}

	private void DrawSearchHeader(string title, ref string query, ref Vector2 scroll, string subtitle = "")
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		string text = query;
		GUILayout.BeginHorizontal((Il2CppReferenceArray<GUILayoutOption>)null);
		GUILayout.BeginVertical((Il2CppReferenceArray<GUILayoutOption>)null);
		GUILayout.Label(title, titleStyle, (Il2CppReferenceArray<GUILayoutOption>)null);
		if (subtitle.Length > 0)
		{
			GUILayout.Label(subtitle, smallLeftStyle, (Il2CppReferenceArray<GUILayoutOption>)null);
		}
		GUILayout.EndVertical();
		GUILayout.FlexibleSpace();
		Rect rect = GUILayoutUtility.GetRect(240f, 32f, new GUILayoutOption[1] { GUILayout.Width(240f) });
		if ((int)Event.current.type == 7)
		{
			Vector2 val = GUIUtility.GUIToScreenPoint(new Vector2(rect.x, rect.y));
			Vector2 val2 = GUIUtility.GUIToScreenPoint(new Vector2(rect.xMax, rect.yMax));
			lastSearchRect = new Rect(val.x, val.y, val2.x - val.x, val2.y - val.y);
		}
		string text2 = "Search:" + CurrentPage + ":" + ((UnityEngine.Object)(UnityEngine.Object)selectedPlayer != (UnityEngine.Object)null);
		if (activeTextControl == text2)
		{
			DrawSurfaceLayer(new Rect(rect.x - 1f, rect.y - 1f, rect.width + 2f, rect.height + 2f), searchBarTexture, ColorAccent);
		}
		DrawSurface(rect, searchBarTexture);
		Rect val3 = new Rect(rect.xMax - 28f, rect.y + 4f, 22f, 24f);
		if (!string.IsNullOrEmpty(query) && (int)Event.current.type == 0 && val3.Contains(Event.current.mousePosition))
		{
			query = "";
			activeTextControl = null;
			ReleaseFocusIfOurs();
			Event.current.Use();
		}
		query = DrawTextInput(rect, query, text2);
		if (string.IsNullOrEmpty(query))
		{
			GUI.Label(rect, "Search", searchPlaceholderStyle);
		}
		else
		{
			GUI.Label(val3, "×", smallMutedStyle);
		}
		if (query != text)
		{
			scroll = Vector2.zero;
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(8f);
		Rect rect2 = GUILayoutUtility.GetRect(10f, 1f, new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		Color color = GUI.color;
		GUI.color = new Color(1f, 1f, 1f, 0.08f * color.a);
		GUI.DrawTexture(rect2, (Texture)(UnityEngine.Object)Texture2D.whiteTexture);
		GUI.color = color;
		GUILayout.Space(10f);
	}

	private static string NormalizeSearch(string value)
	{
		StringBuilder stringBuilder = new StringBuilder(value.Length);
		foreach (char c in value)
		{
			if (!char.IsWhiteSpace(c))
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	private static bool MatchesSearch(string name, string query)
	{
		return NormalizeSearch(name).IndexOf(NormalizeSearch(query), System.StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private void DrawSettingsPopup()
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		ModuleInfo moduleInfo = settingsTarget;
		float num = (moduleInfo.HasKeybind ? 34f : 0f);
		float num2 = Mathf.Min(windowRect.height - 40f, 136f + num + OptionsHeight(moduleInfo) + (moduleInfo.HasValue ? 44f : 0f));
		float num3 = Mathf.Min(440f, windowRect.width - 20f);
		Rect rect = new Rect(windowRect.width / 2f - num3 / 2f, windowRect.height / 2f - num2 / 2f, num3, num2);
		Color color = GUI.color;
		GUI.color = new Color(0f, 0f, 0f, 0.55f);
		GUI.DrawTexture(new Rect(0f, 0f, windowRect.width, windowRect.height), (Texture)(UnityEngine.Object)Texture2D.whiteTexture);
		GUI.color = color;
		DrawSurface(rect, popupTexture);
		GUI.Label(new Rect(rect.x + 20f, rect.y + 14f, rect.width - 40f, 24f), moduleInfo.Name + " settings", cardTitleStyle);
		if (moduleInfo.HasKeybind)
		{
			GUI.Label(new Rect(rect.x + 20f, rect.y + 50f, 80f, 24f), "Keybind", mutedLabelStyle);
			Rect rect2 = new Rect(rect.x + 110f, rect.y + 47f, 100f, 26f);
			if (DrawTextButton(rect2, (listeningForKey && customKeybind == null) ? "..." : VkName(moduleInfo.Keybind), iconBoxTexture, smallMutedStyle))
			{
				BeginKeybind(menu: false);
			}
			Rect rect3 = new Rect(rect.x + 222f, rect.y + 47f, 64f, 26f);
			if (DrawTextButton(rect3, "Reset", iconBoxTexture, smallMutedStyle))
			{
				CancelKeybind();
				moduleInfo.Keybind = moduleInfo.DefaultKeybind;
				config.Save();
			}
		}
		float num4 = OptionsHeight(moduleInfo) + (moduleInfo.HasValue ? 44f : 0f);
		Rect val = new Rect(rect.x + 20f, rect.y + 50f + num, rect.width - 40f, rect.height - 98f - num);
		settingsScroll = GUI.BeginScrollView(val, settingsScroll, new Rect(0f, 0f, val.width - 18f, Mathf.Max(val.height, num4)));
		float num5 = 0f;
		if (moduleInfo.HasValue)
		{
			GUI.Label(new Rect(0f, num5, 200f, 20f), "Amount " + moduleInfo.Value.ToString("0.00"), mutedLabelStyle);
			Rect rect4 = new Rect(0f, num5 + 22f, val.width - 18f, 16f);
			moduleInfo.Value = DrawSlider(rect4, moduleInfo.Value, moduleInfo.MinValue, moduleInfo.MaxValue);
			num5 += 44f;
		}
		foreach (ModuleOption customOption in moduleInfo.CustomOptions)
		{
			float num6 = customOption.Height?.Invoke() ?? 30f;
			customOption.Draw(new Rect(0f, num5, val.width - 18f, num6));
			num5 += num6 + 6f;
		}
		GUI.EndScrollView();
		bool isJarvis = settingsTarget != null && settingsTarget.Name == JarvisMod.Prefix;
		if (isJarvis)
		{
			Rect confirmRect = new Rect(rect.x + rect.width / 2f - 106f, rect.y + rect.height - 36f, 96f, 26f);
			if (DrawTextButton(confirmRect, "Confirm", cardActiveTexture, cardTitleStyle))
			{
				JarvisMod.ApplyPrefix(config);
				settingsTarget = null;
				CancelKeybind();
			}
			Rect closeRect = new Rect(rect.x + rect.width / 2f + 10f, rect.y + rect.height - 36f, 96f, 26f);
			if (DrawTextButton(closeRect, "Close", cardActiveTexture, cardTitleStyle))
			{
				JarvisMod.PendingPrefix = JarvisMod.Prefix;
				settingsTarget = null;
				CancelKeybind();
			}
		}
		else if (settingsTarget == selfColorModule)
		{
			Rect clearRect = new Rect(rect.x + rect.width / 2f - 116f, rect.y + rect.height - 36f, 110f, 26f);
			if (DrawTextButton(clearRect, "Clear Colour", cardActiveTexture, cardTitleStyle))
			{
				GHRyge.SelfNameHex = "";
				GHRyge.SelfNameColor.Value = 0;
				var rig = _7Xh12l.Rig;
				if (rig != null)
					MB68Hv.enyayi(rig.PState);
				config.Save();
				settingsTarget = null;
				CancelKeybind();
			}
			Rect closeRect2 = new Rect(rect.x + rect.width / 2f + 6f, rect.y + rect.height - 36f, 96f, 26f);
			if (DrawTextButton(closeRect2, "Close", cardActiveTexture, cardTitleStyle))
			{
				settingsTarget = null;
				CancelKeybind();
				config.Save();
			}
		}
		else
		{
			Rect rect5 = new Rect(rect.x + rect.width / 2f - 48f, rect.y + rect.height - 36f, 96f, 26f);
			if (DrawTextButton(rect5, "Close", cardActiveTexture, cardTitleStyle))
			{
				settingsTarget = null;
				CancelKeybind();
				config.Save();
			}
		}
	}

	private void DrawRoundedBar(Rect rect, Texture2D gradientTex)
	{
		GUI.DrawTexture(rect, gradientTex, ScaleMode.StretchToFill);
		GUI.color = new Color(0.3f, 0.3f, 0.3f, 0.5f);
		GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, 1f), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(rect.x, rect.y + rect.height - 1f, rect.width, 1f), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(rect.x, rect.y, 1f, rect.height), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(rect.x + rect.width - 1f, rect.y, 1f, rect.height), Texture2D.whiteTexture);
		GUI.color = Color.white;
	}

	private float DrawBarHandle(Rect barRect, float value)
	{
		float handleX = barRect.x + value * barRect.width;
		GUI.color = Color.white;
		GUI.DrawTexture(new Rect(handleX - 6f, barRect.y - 2f, 12f, barRect.height + 4f), Texture2D.whiteTexture);
		GUI.color = new Color(0.15f, 0.15f, 0.15f);
		GUI.DrawTexture(new Rect(handleX - 4f, barRect.y, 8f, barRect.height), Texture2D.whiteTexture);
		GUI.color = Color.white;
		if (Event.current.type == EventType.MouseDown || Event.current.type == EventType.MouseDrag)
		{
			Vector2 mp2 = Event.current.mousePosition;
			if (mp2.y >= barRect.y - 6f && mp2.y <= barRect.y + barRect.height + 6f &&
				mp2.x >= barRect.x - 10f && mp2.x <= barRect.x + barRect.width + 10f)
			{
				float newVal = Mathf.Clamp01((mp2.x - barRect.x) / barRect.width);
				Event.current.Use();
				return newVal;
			}
		}
		return value;
	}

	private static string ColorToHex3(Color c)
	{
		int r = Mathf.RoundToInt(c.r * 15f);
		int g = Mathf.RoundToInt(c.g * 15f);
		int b = Mathf.RoundToInt(c.b * 15f);
		return r.ToString("X1") + g.ToString("X1") + b.ToString("X1");
	}

	private float DrawSlider(Rect rect, float value, float min, float max)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return GUI.HorizontalSlider(rect, value, min, max);
	}

	private void OpenModuleSettings(ModuleInfo module)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		CancelKeybind();
		settingsTarget = module;
		settingsScroll = Vector2.zero;
		guiVisible = true;
	}

	private void RegisterNameSetting(ModuleInfo module, ConfigValue<string> value)
	{
		RegisterSessionText(module, "Name", value);
		Func<bool> action = module.Action;
		module.Action = () =>
		{
			if (string.IsNullOrEmpty(value.Value))
			{
				OpenModuleSettings(module);
				return true;
			}
			return action?.Invoke() ?? true;
		};
	}

	private float LabelWidth(string label, float total, float minimum, float maximumShare)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return Mathf.Clamp(labelStyle.CalcSize(new GUIContent(label)).x + 12f, minimum, total * maximumShare);
	}

	private static float OptionsHeight(ModuleInfo module)
	{
		float num = 0f;
		foreach (ModuleOption customOption in module.CustomOptions)
		{
			num += (customOption.Height?.Invoke() ?? 30f) + 6f;
		}
		return num;
	}

	private static System.Collections.Generic.List<string> Words(ConfigValue<string> value)
	{
		return (from q9lfHP in (value.Value ?? "").Split(new char[2] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
			select q9lfHP.Trim().ToLowerInvariant() into HhuOyg
			where HhuOyg.Length > 0
			select HhuOyg).Distinct().ToList();
	}

	private void RegisterWordList(ModuleInfo module, string label, string hint, ConfigValue<string> value)
	{
		module.CustomOptions.Add(new ModuleOption
		{
			Label = label,
			Height = () => (float)(Words(value).Count + 2) * 34f - 6f,
			Draw = (Rect ZjFvBx) =>
			{
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0071: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
				//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
				//IL_013f: Unknown result type (might be due to invalid IL or missing references)
				//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
				//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
				//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
				//IL_0207: Unknown result type (might be due to invalid IL or missing references)
				//IL_0271: Unknown result type (might be due to invalid IL or missing references)
				List<string> list = Words(value);
				float y = ZjFvBx.y;
				GUI.Label(new Rect(ZjFvBx.x, y, ZjFvBx.width * 0.45f, 28f), label, labelStyle);
				GUI.Label(new Rect(ZjFvBx.x + ZjFvBx.width * 0.45f, y, ZjFvBx.width * 0.55f, 28f), hint, smallMutedStyle);
				y += 34f;
				for (int i = 0; i < list.Count; i++)
				{
					Rect rect = new Rect(ZjFvBx.x, y, ZjFvBx.width, 28f);
					DrawCardBackground(rect, iconBoxTexture, alwaysOn: false);
					GUI.Label(new Rect(rect.x + 10f, rect.y, rect.width - 50f, rect.height), list[i], labelStyle);
					if (DrawTextButton(new Rect(rect.xMax - 34f, rect.y + 2f, 30f, 24f), _003CModule_003E.wmwAxPYhuHm("º", 109), cardTexture, labelStyle))
					{
						list.RemoveAt(i);
						value.Value = string.Join(_003CModule_003E.wmwAxPYhuHm("e", 73), list);
						config.Save();
						return;
					}
					y += 34f;
				}
				Rect rect2 = new Rect(ZjFvBx.x, y, ZjFvBx.width - 70f, 28f);
				DrawCardBackground(rect2, iconBoxTexture, alwaysOn: false);
				pendingWord = DrawTextInput(rect2, pendingWord, module.Name + _003CModule_003E.wmwAxPYhuHm("9", 3) + label + _003CModule_003E.wmwAxPYhuHm("Á\u009a\u009f\u009f", 251), 24);
				if (DrawTextButton(new Rect(rect2.xMax + 6f, y, 64f, 28f), _003CModule_003E.wmwAxPYhuHm("\v..", 74), cardActiveTexture, labelStyle))
				{
					string text = pendingWord.Trim().ToLowerInvariant();
					if (text.Length > 0 && !list.Contains(text))
					{
						list.Add(text);
						value.Value = string.Join(_003CModule_003E.wmwAxPYhuHm("F", 106), list);
						config.Save();
					}
					pendingWord = "";
				}
			}
		});
	}

	private void RegisterSessionText(ModuleInfo module, string label, ConfigValue<string> value, int maxLength = 16)
	{
		settingResets.Add((false, () =>
		{
			value.Value = "";
		}));
		string control = module.Name + ":" + label;
		module.CustomOptions.Add(new ModuleOption
		{
			Label = label,
			Draw = (Rect j78N0h) =>
			{
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				//IL_0082: Unknown result type (might be due to invalid IL or missing references)
				//IL_008d: Unknown result type (might be due to invalid IL or missing references)
				//IL_009b: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
				float num = LabelWidth(label, j78N0h.width, 64f, 0.45f);
				GUI.Label(new Rect(j78N0h.x, j78N0h.y, num, j78N0h.height), label, labelStyle);
				Rect rect = new Rect(j78N0h.x + num + 6f, j78N0h.y, j78N0h.width - num - 6f, j78N0h.height);
				DrawCardBackground(rect, iconBoxTexture, alwaysOn: false);
				value.Value = DrawTextInput(rect, value.Value ?? "", control, maxLength);
			}
		});
	}

	private ConfigValue<int> RegisterModuleKeybind(ModuleInfo module, string key, string label, int defaultValue)
	{
		string configKey = module.Name + ":" + key;
		int value = ((config.ModuleSettings.TryGetValue(configKey, out string value2) && int.TryParse(value2, out var result) && Array.IndexOf(ShootBindableKeys, result) >= 0) ? result : defaultValue);
		ConfigValue<int> value3 = new ConfigValue<int>(value);
		Action<int> changed = (int value4) =>
		{
			value3.Value = value4;
			config.ModuleSettings[configKey] = value4.ToString(CultureInfo.InvariantCulture);
		};
		settingResets.Add((true, () =>
		{
			changed(defaultValue);
		}));
		module.CustomOptions.Add(new ModuleOption
		{
			Label = label,
			Draw = (Rect LW9eQX) =>
			{
				//IL_0041: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
				float num = LabelWidth(label, LW9eQX.width, LW9eQX.width * 0.3f, 0.6f);
				GUI.Label(new Rect(LW9eQX.x, LW9eQX.y, num, LW9eQX.height), label, labelStyle);
				bool flag = listeningForKey && (Delegate?)customKeybind == (Delegate?)changed;
				if (DrawTextButton(new Rect(LW9eQX.x + num, LW9eQX.y, LW9eQX.width - num, LW9eQX.height), flag ? _003CModule_003E.wmwAxPYhuHm("\u0087¥²¤¤÷¼²®\u20f1", 215) : VkName(value3.Value), iconBoxTexture, smallMutedStyle))
				{
					BeginKeybind(menu: false);
					customKeybind = changed;
				}
			}
		});
		return value3;
	}

	private ConfigValue<int> RegisterModuleChoice(ModuleInfo module, string key, string label, int defaultValue, string[] choices, int[]? values = null, bool allowReset = false, bool isKeybind = false)
	{
		string configKey = module.Name + ":" + key;
		int num2;
		if (config.ModuleSettings.TryGetValue(configKey, out string value) && int.TryParse(value, out var result))
		{
			bool num;
			if (values == null)
			{
				if (result < 0)
				{
					goto IL_009f;
				}
				num = result < choices.Length;
			}
			else
			{
				num = Array.IndexOf(values, result) >= 0;
			}
			if (num)
			{
				num2 = result;
				goto IL_00a8;
			}
		}
		goto IL_009f;
		IL_00a8:
		int value2 = num2;
		config.ModuleSettings[configKey] = value2.ToString(CultureInfo.InvariantCulture);
		ConfigValue<int> value3 = new ConfigValue<int>(value2);
		settingResets.Add((isKeybind, () =>
		{
			value3.Value = defaultValue;
			config.ModuleSettings[configKey] = defaultValue.ToString(CultureInfo.InvariantCulture);
		}));
		module.CustomOptions.Add(new ModuleOption
		{
			Label = label,
			Draw = (Rect k96Th1) =>
			{
				//IL_0041: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
				//IL_011e: Unknown result type (might be due to invalid IL or missing references)
				//IL_015d: Unknown result type (might be due to invalid IL or missing references)
				//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
				float num3 = LabelWidth(label, k96Th1.width, k96Th1.width * 0.3f, 0.55f);
				GUI.Label(new Rect(k96Th1.x, k96Th1.y, num3, k96Th1.height), label, labelStyle);
				float num4 = k96Th1.x + num3;
				float num5 = k96Th1.width - num3 - (allowReset ? 48f : 0f);
				int num6 = ((values != null) ? Array.IndexOf(values, value3.Value) : value3.Value);
				int num7 = 0;
				if (DrawTextButton(new Rect(num4, k96Th1.y, 24f, k96Th1.height), _003CModule_003E.wmwAxPYhuHm("\u20d8", 225), iconBoxTexture, smallMutedStyle))
				{
					num7 = -1;
				}
				GUI.Label(new Rect(num4 + 26f, k96Th1.y, num5 - 52f, k96Th1.height), choices[num6], smallMutedStyle);
				if (DrawTextButton(new Rect(num4 + num5 - 24f, k96Th1.y, 24f, k96Th1.height), _003CModule_003E.wmwAxPYhuHm("₼", 134), iconBoxTexture, smallMutedStyle))
				{
					num7 = 1;
				}
				bool flag = allowReset && DrawTextButton(new Rect(k96Th1.xMax - 44f, k96Th1.y, 44f, k96Th1.height), _003CModule_003E.wmwAxPYhuHm("9\u000e\u0018\u000e\u001f", 107), iconBoxTexture, smallMutedStyle);
				if (num7 != 0 || flag)
				{
					CancelKeybind();
					num6 = (num6 + num7 + choices.Length) % choices.Length;
					ref int value4 = ref value3.Value;
					int num8 = (flag ? defaultValue : ((values != null) ? values[num6] : num6));
					value4 = num8;
					config.ModuleSettings[configKey] = value3.Value.ToString(CultureInfo.InvariantCulture);
					config.Save();
				}
			}
		});
		return value3;
		IL_009f:
		num2 = defaultValue;
		goto IL_00a8;
	}

	private ConfigValue<bool> RegisterModuleToggle(ModuleInfo module, string key, string label, bool defaultValue)
	{
		string configKey = module.Name + ":" + key;
		bool value = ((config.ModuleSettings.TryGetValue(configKey, out string value2) && bool.TryParse(value2, out var result)) ? result : defaultValue);
		ConfigValue<bool> value3 = new ConfigValue<bool>(value);
		settingResets.Add((false, () =>
		{
			value3.Value = defaultValue;
			config.ModuleSettings[configKey] = defaultValue.ToString(CultureInfo.InvariantCulture);
		}));
		module.CustomOptions.Add(new ModuleOption
		{
			Label = label,
			Draw = (Rect val) =>
			{
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_006b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0076: Unknown result type (might be due to invalid IL or missing references)
				//IL_008c: Unknown result type (might be due to invalid IL or missing references)
				GUI.Label(new Rect(val.x, val.y, val.width - 70f, val.height), label, labelStyle);
				Rect rect = new Rect(val.x + val.width - 58f, val.y + 3f, 48f, 22f);
				DrawToggleState(rect, value3.Value);
				if (GUI.Button(val, "", GUIStyle.none))
				{
					value3.Value = !value3.Value;
					config.ModuleSettings[configKey] = value3.Value.ToString(CultureInfo.InvariantCulture);
					config.Save();
				}
			}
		});
		return value3;
	}

	private ConfigValue<float> RegisterModuleSlider(ModuleInfo module, string key, string label, float defaultValue, float min, float max)
	{
		string configKey = module.Name + ":" + key;
		float value = ((config.ModuleSettings.TryGetValue(configKey, out string value2) && float.TryParse(value2, NumberStyles.Float, CultureInfo.InvariantCulture, out var result)) ? result : defaultValue);
		ConfigValue<float> value3 = new ConfigValue<float>(value);
		settingResets.Add((false, () =>
		{
			value3.Value = defaultValue;
			config.ModuleSettings[configKey] = defaultValue.ToString(CultureInfo.InvariantCulture);
		}));
		module.CustomOptions.Add(new ModuleOption
		{
			Label = label,
			Draw = (Rect RfOM4i) =>
			{
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				//IL_0059: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
				GUI.Label(new Rect(RfOM4i.x, RfOM4i.y, RfOM4i.width - 64f, 20f), label, labelStyle);
				GUI.Label(new Rect(RfOM4i.xMax - 60f, RfOM4i.y, 60f, 20f), value3.Value.ToString(_003CModule_003E.wmwAxPYhuHm("\u00b8¦\u00b8\u00b8", 136), CultureInfo.InvariantCulture), smallMutedStyle);
				Rect rect = new Rect(RfOM4i.x, RfOM4i.y + 20f, RfOM4i.width, 10f);
				float num = DrawSlider(rect, value3.Value, min, max);
				if (!Mathf.Approximately(num, value3.Value))
				{
					value3.Value = num;
					config.ModuleSettings[configKey] = value3.Value.ToString(CultureInfo.InvariantCulture);
					config.Save();
				}
			}
		});
		return value3;
	}

	private static Color Hsv(int[] value)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return Color.HSVToRGB((float)value[0] / 360f, (float)value[1] / 100f, (float)value[2] / 100f);
	}

	private void DrawCustomThemeCard()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Invalid comparison between Unknown and I4
		Rect rect = GUILayoutUtility.GetRect(10f, 236f, new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		DrawCardBackground(rect, cardTexture, alwaysOn: false);
		GUILayout.Space(10f);
		GUI.Label(new Rect(rect.x + 16f, rect.y + 12f, 160f, 24f), "Custom Theme", cardTitleStyle);
		DrawVipTag(new Rect(rect.x + 136f, rect.y + 15f, 36f, 18f), locked: false);
		if (DrawTextButton(new Rect(rect.xMax - 86f, rect.y + 12f, 70f, 24f), "Reset", iconBoxTexture, smallMutedStyle))
		{
			ResetCustomTheme();
		}
		float num = rect.x + 16f;
		for (int i = 0; i < ThemePresets.Length; i++)
		{
			Rect val = new Rect(num + (float)i * 42f, rect.y + 50f, 32f, 32f);
			if (val.xMax > rect.xMax - 16f)
			{
				break;
			}
			(int[], int[]) tuple = ThemePresets[i];
			if (Same(tuple.Item1, GHRyge.CustomAccent) && Same(tuple.Item2, GHRyge.CustomSecond))
			{
				Tint(Grow(val, 3f), Circle(), Color.white);
			}
			GUI.DrawTexture(val, (Texture)(UnityEngine.Object)PresetTexture(i));
			if (GUI.Button(val, "", GUIStyle.none))
			{
				tuple.Item1.CopyTo(GHRyge.CustomAccent, 0);
				tuple.Item2.CopyTo(GHRyge.CustomSecond, 0);
				UseCustom(save: true);
			}
		}
		bool flag = GHRyge.CustomThemeStyle == 0;
		if (flag)
		{
			editingSecond = false;
		}
		int[] value = (editingSecond ? GHRyge.CustomSecond : GHRyge.CustomAccent);
		Rect field = new Rect(num, rect.y + 98f, 176f, 104f);
		DrawPicker(hue: new Rect(num, field.yMax + 10f, field.width, 10f), field: field, value: value);
		float num2 = field.xMax + 24f;
		ColorDot(new Rect(num2, field.y + 2f, 36f, 36f), "Accent", GHRyge.CustomAccent, !editingSecond, () =>
		{
			editingSecond = false;
		});
		if (!flag)
		{
			ColorDot(new Rect(num2 + 84f, field.y + 2f, 36f, 36f), "Second", GHRyge.CustomSecond, editingSecond, () =>
			{
				editingSecond = true;
			});
		}
		float num3 = field.y + 66f;
		for (int num4 = 0; num4 < CustomEffectNames.Length; num4++)
		{
			Rect rect2 = new Rect(num2 + (float)(num4 % 3) * 76f, num3 + (float)(num4 / 3) * 32f, 70f, 26f);
			bool flag2 = GHRyge.CustomThemeStyle == num4;
			if (DrawTextButton(rect2, CustomEffectNames[num4], flag2 ? cardActiveTexture : iconBoxTexture, smallMutedStyle) && !flag2)
			{
				GHRyge.CustomThemeStyle = num4;
				UseCustom(save: true);
			}
		}
		if (picking >= 0 && (int)Event.current.rawType == 1)
		{
			picking = -1;
			pendingSave = true;
		}
	}

	private void DrawPicker(Rect field, Rect hue, int[] value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Invalid comparison between Unknown and I4
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		Tint(field, Square(), Color.HSVToRGB((float)value[0] / 360f, 1f, 1f));
		GUI.DrawTexture(field, (Texture)(UnityEngine.Object)WhiteFade());
		GUI.DrawTexture(field, (Texture)(UnityEngine.Object)BlackFade());
		GUI.DrawTexture(hue, (Texture)(UnityEngine.Object)Rainbow());
		Vector2 center = new Vector2(field.x + field.width * (float)value[1] / 100f, field.y + field.height * (1f - (float)value[2] / 100f));
		Knob(center, Hsv(value));
		Knob(new Vector2(hue.x + hue.width * (float)value[0] / 359f, hue.center.y), Color.HSVToRGB((float)value[0] / 360f, 1f, 1f));
		Event current = Event.current;
		if ((int)current.type == 0 && current.button == 0)
		{
			Rect val = Grow(field, 6f);
			if (val.Contains(current.mousePosition))
			{
				picking = 0;
			}
			else
			{
				val = Grow(hue, 8f);
				if (val.Contains(current.mousePosition))
				{
					picking = 1;
				}
			}
		}
		if (picking >= 0 && ((int)current.type == 0 || (int)current.type == 3))
		{
			Vector2 mousePosition = current.mousePosition;
			if (picking == 0)
			{
				value[1] = Mathf.RoundToInt(Mathf.Clamp01((mousePosition.x - field.x) / field.width) * 100f);
				value[2] = Mathf.RoundToInt((1f - Mathf.Clamp01((mousePosition.y - field.y) / field.height)) * 100f);
			}
			else
			{
				value[0] = Mathf.RoundToInt(Mathf.Clamp01((mousePosition.x - hue.x) / hue.width) * 359f);
			}
			UseCustom(save: false);
			current.Use();
		}
	}

	private void ColorDot(Rect rect, string label, int[] value, bool active, Action select)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (active)
		{
			Tint(Grow(rect, 3f), Circle(), Color.white);
		}
		Tint(rect, Circle(), Hsv(value));
		GUI.Label(new Rect(rect.x - 20f, rect.yMax + 2f, rect.width + 40f, 18f), label, smallMutedStyle);
		if (GUI.Button(rect, "", GUIStyle.none))
		{
			select();
		}
	}

	private void Knob(Vector2 center, Color fill)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		Tint(new Rect(center.x - 8f, center.y - 8f, 16f, 16f), Circle(), Color.white);
		Tint(new Rect(center.x - 5.5f, center.y - 5.5f, 11f, 11f), Circle(), fill);
	}

	private void UseCustom(bool save)
	{
		config.MenuTheme = "VIP Custom";
		themeFrame = -1;
		if (save)
		{
			pendingSave = true;
		}
	}

	private void ResetCustomTheme()
	{
		DefaultAccent.CopyTo(GHRyge.CustomAccent, 0);
		DefaultSecond.CopyTo(GHRyge.CustomSecond, 0);
		GHRyge.CustomThemeStyle = 1;
		editingSecond = false;
		themeFrame = -1;
		pendingSave = true;
	}

	private static bool Same(int[] a, int[] b)
	{
		if (a[0] == b[0] && a[1] == b[1])
		{
			return a[2] == b[2];
		}
		return false;
	}

	private static Rect Grow(Rect rect, float amount)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		return new Rect(rect.x - amount, rect.y - amount, rect.width + amount * 2f, rect.height + amount * 2f);
	}

	private static void Tint(Rect rect, Texture2D texture, Color color)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Color color2 = GUI.color;
		GUI.color = new Color(color2.r * color.r, color2.g * color.g, color2.b * color.b, color2.a * color.a);
		GUI.DrawTexture(rect, (Texture)(UnityEngine.Object)texture);
		GUI.color = color2;
	}

	private static byte Byte(float value)
	{
		return (byte)(Mathf.Clamp01(value) * 255f + 0.5f);
	}

	private Texture2D Circle()
	{
		return circle ?? (circle = Paint(48, 48, 24f, (float A4ItXj, float TZKlNV) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return Color.white;
		}));
	}

	private Texture2D Square()
	{
		return square ?? (square = Paint(88, 52, 8f, (float qo4b6g, float lb9ahe) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return Color.white;
		}));
	}

	private Texture2D WhiteFade()
	{
		return whiteFade ?? (whiteFade = Paint(88, 52, 8f, (float GKz5Ze, float hWn0Yx) =>
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			return new Color(1f, 1f, 1f, 1f - GKz5Ze);
		}));
	}

	private Texture2D BlackFade()
	{
		return blackFade ?? (blackFade = Paint(88, 52, 8f, (float Gqw8tB, float vApOv1) =>
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			return new Color(0f, 0f, 0f, 1f - vApOv1);
		}));
	}

	private Texture2D Rainbow()
	{
		return rainbow ?? (rainbow = Paint(180, 10, 5f, (float PO5Mba, float KXtpLD) =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return Color.HSVToRGB(PO5Mba, 1f, 1f);
		}));
	}

	private Texture2D PresetTexture(int index)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = presetTextures[index];
		if ((UnityEngine.Object)(UnityEngine.Object)val != (UnityEngine.Object)null)
		{
			return val;
		}
		Color first = Hsv(ThemePresets[index].First);
		Color second = Hsv(ThemePresets[index].Second);
		val = Paint(48, 48, 24f, (float dyROWV, float FJSFqn) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			return HueMix(first, second, Mathf.Clamp01(dyROWV * 0.6f + FJSFqn * 0.4f));
		});
		presetTextures[index] = val;
		return val;
	}

	private static Texture2D Paint(int w, int h, float radius, Func<float, float, Color> shade)
	{
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		Color32[] array = new Color32[w * h];
		for (int i = 0; i < h; i++)
		{
			for (int j = 0; j < w; j++)
			{
				float num = (float)j + 0.5f;
				float num2 = (float)i + 0.5f;
				float num3 = Mathf.Max(0f, Mathf.Max(radius - num, num - ((float)w - radius)));
				float num4 = Mathf.Max(0f, Mathf.Max(radius - num2, num2 - ((float)h - radius)));
				float num5 = Mathf.Clamp01(radius + 0.5f - Mathf.Sqrt(num3 * num3 + num4 * num4));
				Color val = shade(num / (float)w, num2 / (float)h);
				array[i * w + j] = new Color32
				{
					r = Byte(val.r),
					g = Byte(val.g),
					b = Byte(val.b),
					a = Byte(val.a * num5)
				};
			}
		}
		Texture2D val2 = new Texture2D(w, h, (TextureFormat)4, false)
		{
			hideFlags = (HideFlags)61,
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1
		};
		val2.SetPixels32((Il2CppStructArray<Color32>)(array));
		val2.Apply(false, true);
		return val2;
	}

	private void DrawFavoritesPage()
	{
		DrawModuleFilterPage("Favorites", (ModuleInfo module) => config.Favorites.Contains(module.Name), "No favorites yet. Hold Shift and click a card to add it.");
	}

	private void DrawEnabledPage()
	{
		DrawModuleFilterPage("Enabled", (ModuleInfo IQl4WL) => !IQl4WL.IsAction && IQl4WL.Enabled, "No toggles are on right now.");
	}

	private void DrawModuleFilterPage(string title, Func<ModuleInfo, bool> filter, string emptyText)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		DrawSearchHeader(title, ref searchText, ref gridScroll);
		gridScroll = GUILayout.BeginScrollView(gridScroll, (Il2CppReferenceArray<GUILayoutOption>)null);
		GridCardWidth(out var columns);
		int num = 0;
		bool flag = false;
		GUILayout.BeginHorizontal((Il2CppReferenceArray<GUILayoutOption>)null);
		foreach (ModuleInfo module in modules)
		{
			if (filter(module) && MatchesSearch(module.Name, searchText))
			{
				flag = true;
				DrawModuleCard(module);
				GUILayout.Space(12f);
				if (++num >= columns)
				{
					num = 0;
					GUILayout.EndHorizontal();
					GUILayout.Space(12f);
					GUILayout.BeginHorizontal((Il2CppReferenceArray<GUILayoutOption>)null);
				}
			}
		}
		GUILayout.EndHorizontal();
		if (!flag)
		{
			GUILayout.Label(emptyText, mutedLabelStyle, (Il2CppReferenceArray<GUILayoutOption>)null);
		}
		GUILayout.EndScrollView();
	}

	private void ToggleFavorite(ModuleInfo module)
	{
		if (!config.Favorites.Remove(module.Name))
		{
			config.Favorites.Add(module.Name);
		}
		config.Save();
	}

	private static Rect FavoriteRect(Rect card)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		return new Rect(card.xMax - 30f, card.yMax - 26f, 18f, 18f);
	}

	private void DrawFavoriteClick(Rect card, ModuleInfo module)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (GUI.Button(FavoriteRect(card), "", GUIStyle.none))
		{
			ToggleFavorite(module);
		}
	}

	private void DrawFavoriteLabel(Rect card, ModuleInfo module)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = config.Favorites.Contains(module.Name);
		Rect val = FavoriteRect(card);
		bool flag2 = val.Contains(Event.current.mousePosition);
		Color color = GUI.color;
		GUI.color = (flag ? new Color(1f, 0.8f, 0.3f, color.a) : new Color(1f, 1f, 1f, (flag2 ? 0.7f : 0.3f) * color.a));
		GUI.DrawTexture(FavoriteRect(card), (Texture)(UnityEngine.Object)Star());
		GUI.color = color;
	}

	private static Texture2D Star()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected Obj, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(UnityEngine.Object)starTexture != (UnityEngine.Object)null)
		{
			return starTexture;
		}
		Vector2[] array = new Vector2[10];
		for (int i = 0; i < 10; i++)
		{
			float num = (90f + (float)i * 36f) * ((float)System.Math.PI / 180f);
			float num2 = ((i % 2 == 0) ? 0.48f : 0.21f) * 36f;
			array[i] = new Vector2(18f + Mathf.Cos(num) * num2, 18f + Mathf.Sin(num) * num2);
		}
		Color32[] array2 = new Color32[1296];
		for (int j = 0; j < 36; j++)
		{
			for (int k = 0; k < 36; k++)
			{
				int num3 = 0;
				for (int l = 0; l < 9; l++)
				{
					if (InsideStar(array, new Vector2((float)k + ((float)(l % 3) + 0.5f) / 3f, (float)j + ((float)(l / 3) + 0.5f) / 3f)))
					{
						num3++;
					}
				}
				array2[j * 36 + k] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(num3 * 255 / 9));
			}
		}
		starTexture = new Texture2D(36, 36, (TextureFormat)4, false)
		{
			hideFlags = (HideFlags)61
		};
		starTexture.SetPixels32((Il2CppStructArray<Color32>)(array2));
		starTexture.Apply();
		return starTexture;
	}

	private static bool InsideStar(Vector2[] points, Vector2 p)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		int num = 0;
		int num2 = points.Length - 1;
		while (num < points.Length)
		{
			Vector2 val = points[num];
			Vector2 val2 = points[num2];
			if (val.y > p.y != val2.y > p.y && p.x < (val2.x - val.x) * (p.y - val.y) / (val2.y - val.y) + val.x)
			{
				flag = !flag;
			}
			num2 = num++;
		}
		return flag;
	}

	internal void ReplayIntro()
	{
		introPlayed = true;
		introT = 0f;
	}

	private static float Smooth(float x)
	{
		x = Mathf.Clamp01(x);
		return x * x * x * (x * (x * 6f - 15f) + 10f);
	}

	private Texture2D IntroGradient()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(UnityEngine.Object)introGradient != (UnityEngine.Object)null)
		{
			return introGradient;
		}
		Texture2D val = new Texture2D(1, 128, (TextureFormat)4, false)
		{
			hideFlags = (HideFlags)61,
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1
		};
		for (int i = 0; i < 128; i++)
		{
			val.SetPixel(0, i, Color.Lerp(IntroTop, IntroBottom, (float)i / 127f));
		}
		val.Apply();
		introGradient = val;
		return val;
	}

	private void DrawIntroStars(Rect area, float t, float alpha)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (introStars == null)
		{
			introStars = new Vector4[36];
			for (int i = 0; i < 36; i++)
			{
				introStars[i] = new Vector4(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.Range(0.03f, 0.08f), UnityEngine.Random.Range(1f, 2f));
			}
		}
		Color color = GUI.color;
		for (int j = 0; j < introStars.Length; j++)
		{
			Vector4 val = introStars[j];
			float num = Mathf.Repeat(val.y - t * val.z, 1f);
			float num2 = 0.55f + 0.45f * Mathf.Sin(t * 1.8f + (float)j * 1.7f);
			GUI.color = new Color(IntroAccentLight.r, IntroAccentLight.g, IntroAccentLight.b, alpha * num2 * 0.45f);
			GUI.DrawTexture(new Rect(area.x + val.x * area.width, area.y + (1f - num) * area.height, val.w, val.w), (Texture)(UnityEngine.Object)Texture2D.whiteTexture);
		}
		GUI.color = color;
	}

	private struct SpacedCharCache
	{
		public GUIContent content;
		public float width;
		public float xOffset;
	}
	private static readonly System.Collections.Generic.Dictionary<string, SpacedCharCache[]> spacedTextCache = new();

	private void DrawSpacedText(string text, float centerX, float y, float spacing, float t, float start, float stagger, float duration, float fade, GUIStyle style, float rise)
	{
		string cacheKey = text + "_" + style.fontSize;
		if (!spacedTextCache.TryGetValue(cacheKey, out SpacedCharCache[]? chars))
		{
			chars = new SpacedCharCache[text.Length];
			float totalW = 0f;
			for (int i = 0; i < text.Length; i++)
			{
				chars[i].content = new GUIContent(text[i].ToString());
				chars[i].width = style.CalcSize(chars[i].content).x;
				chars[i].xOffset = totalW;
				totalW += chars[i].width + spacing;
			}
			totalW -= spacing;
			float halfW = totalW * 0.5f;
			for (int i = 0; i < text.Length; i++)
				chars[i].xOffset -= halfW;
			spacedTextCache[cacheKey] = chars;
		}
		float styleH = (float)style.fontSize * 1.6f;
		for (int j = 0; j < chars.Length; j++)
		{
			float num3 = Smooth((t - start - (float)j * stagger) / duration);
			GUI.color = new Color(1f, 1f, 1f, num3 * fade);
			GUI.Label(new Rect(centerX + chars[j].xOffset, y + (1f - num3) * rise, chars[j].width + 12f, styleH), chars[j].content, style);
		}
	}

	private bool DrawIntro()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Expected Obj, but got Unknown
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Expected Obj, but got Unknown
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Expected Obj, but got Unknown
		if (!introPlayed)
		{
			introPlayed = true;
			if (config.ShowIntro)
				introT = 0f;
		}
		if (introT < 0f || introT >= 1f)
			return false;
		int frame = Time.frameCount;
		if (frame != introLastFrame)
		{
			introLastFrame = frame;
			float dt = Mathf.Clamp(Time.unscaledDeltaTime, 0.001f, 0.05f);
			introT += INTRO_SPEED * dt;
		}
		float num = introT * 2.2f;
		float num2 = Screen.width;
		float num3 = Screen.height;
		if (introTitleStyle == null)
		{
			GUIStyle val2 = new GUIStyle(GUI.skin.label)
			{
				fontStyle = (FontStyle)1,
				alignment = (TextAnchor)0
			};
			val2.normal.textColor = Color.white;
			introTitleStyle = val2;
		}
		introTitleStyle.fontSize = Mathf.RoundToInt(num3 * 0.1f);
		if (introClientStyle == null)
		{
			GUIStyle val3 = new GUIStyle(GUI.skin.label)
			{
				fontStyle = (FontStyle)0,
				alignment = (TextAnchor)0
			};
			val3.normal.textColor = IntroAccentLight;
			introClientStyle = val3;
		}
		introClientStyle.fontSize = Mathf.RoundToInt(num3 * 0.028f);
		if (introSmallStyle == null)
		{
			GUIStyle val4 = new GUIStyle(GUI.skin.label)
			{
				alignment = (TextAnchor)4
			};
			val4.normal.textColor = IntroAccentLight;
			introSmallStyle = val4;
		}
		introSmallStyle.fontSize = Mathf.RoundToInt(num3 * 0.016f);
		string hexKey = "HEX_" + introTitleStyle.fontSize;
		string clientKey = "CLIENT_" + introClientStyle.fontSize;
		if (!spacedTextCache.ContainsKey(hexKey))
		{
			DrawSpacedText("HEX", 0, -9999, num3 * 0.01f, -99f, 0.25f, 0.04f, 0.32f, 0f, introTitleStyle, 14f);
			DrawSpacedText("CLIENT", 0, -9999, num3 * 0.004f, -99f, 0.95f, 0.03f, 0.3f, 0f, introClientStyle, 8f);
		}
		Rect val = new Rect(0f, 0f, num2, num3);
		float num4 = ((num < 1.6f) ? 1f : (1f - Smooth((num - 1.6f) / 0.6f)));
		Color color = GUI.color;
		GUI.color = new Color(1f, 1f, 1f, Smooth(num / 0.4f) * num4);
		GUI.DrawTexture(val, (Texture)(UnityEngine.Object)IntroGradient());
		DrawIntroStars(val, num, Smooth(num / 0.6f) * num4);
		float num5 = Smooth((num - 0.05f) / 0.55f);
		float num6 = num3 * 0.2f * Mathf.Lerp(0.8f, 1f, num5);
		float num7 = num3 * 0.33f + (1f - num5) * 14f;
		float num8 = num6 * 2.2f;
		GUI.color = new Color(IntroAccent.r, IntroAccent.g, IntroAccent.b, 0.35f * num5 * num4);
		GUI.DrawTexture(new Rect(num2 * 0.5f - num8 * 0.5f, num7 - num8 * 0.5f, num8, num8), (Texture)(UnityEngine.Object)logoGlowTexture);
		GUI.color = new Color(1f, 1f, 1f, num5 * num4);
		GUI.DrawTexture(new Rect(num2 * 0.5f - num6 * 0.5f, num7 - num6 * 0.5f, num6, num6), (Texture)(UnityEngine.Object)mountainLogoTexture);
		float num9 = Smooth((num - 0.2f) / 0.5f);
		GUI.color = new Color(IntroAccent.r, IntroAccent.g, IntroAccent.b, 0.18f * num9 * num4);
		GUI.DrawTexture(new Rect(num2 * 0.5f - num2 * 0.25f, num3 * 0.44f, num2 * 0.5f, num3 * 0.2f), (Texture)(UnityEngine.Object)logoGlowTexture);
		float num10 = num3 * 0.48f;
		DrawSpacedText("HEX", num2 * 0.5f, num10, num3 * 0.01f, num, 0.25f, 0.04f, 0.32f, num4, introTitleStyle, 14f);
		float num11 = Smooth((num - 0.7f) / 0.4f);
		float num12 = Mathf.Min(num2 * 0.22f, 300f) * num11;
		GUI.color = new Color(IntroAccent.r, IntroAccent.g, IntroAccent.b, 0.9f * num4);
		GUI.DrawTexture(new Rect(num2 * 0.5f - num12 * 0.5f, num10 + num3 * 0.12f, num12, 1.5f), (Texture)(UnityEngine.Object)Texture2D.whiteTexture);
		DrawSpacedText("CLIENT", num2 * 0.5f, num10 + num3 * 0.135f, num3 * 0.004f, num, 0.95f, 0.03f, 0.3f, num4, introClientStyle, 8f);
		float num13 = Smooth((num - 1.3f) / 0.35f);
		GUI.color = new Color(1f, 1f, 1f, num13 * num4 * 0.55f);
		GUI.Label(new Rect(0f, num3 * 0.9f, num2, num3 * 0.04f), "v" + GHRyge.version, introSmallStyle);
		GUI.color = color;
		return true;
	}

	private void DrawIntroCard()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		GUILayout.Space(18f);
		Rect rect = GUILayoutUtility.GetRect(10f, 48f, new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		DrawCardBackground(rect, cardTexture, alwaysOn: false);
		GUI.Label(new Rect(rect.x + 14f, rect.y + 12f, 240f, 24f), "Intro Animation", cardTitleStyle);
		if (DrawTextButton(new Rect(rect.xMax - 236f, rect.y + 10f, 102f, 28f), config.ShowIntro ? "On" : "Off", iconBoxTexture, smallMutedStyle))
		{
			config.ShowIntro = !config.ShowIntro;
			config.Save();
		}
		if (DrawTextButton(new Rect(rect.xMax - 130f, rect.y + 10f, 116f, 28f), "Replay", iconBoxTexture, smallMutedStyle))
		{
			ReplayIntro();
		}
	}

	private void DrawLicenseCard()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected Obj, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected Obj, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected Obj, but got Unknown
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		LicenseInfo current = f18gkX.Current;
		Rect rect = GUILayoutUtility.GetRect(10f, (current == null) ? 78f : 216f, new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		DrawCardBackground(rect, cardTexture, alwaysOn: false);
		GUI.Label(new Rect(rect.x + 14f, rect.y + 8f, 180f, 24f), "Your License", cardTitleStyle);
		if (current == null)
		{
			GUI.Label(new Rect(rect.x + 14f, rect.y + 40f, rect.width - 28f, 24f), "License details unavailable. Update the loader and sign in again.", mutedLabelStyle);
			GUILayout.Space(12f);
			return;
		}
		if (licenseValueStyle == null)
		{
			licenseValueStyle = new GUIStyle(labelStyle)
			{
				richText = false,
				padding = new RectOffset(0, 0, 0, 0),
				contentOffset = Vector2.zero
			};
		}
		if (licenseCaptionStyle == null)
		{
			licenseCaptionStyle = new GUIStyle(mutedLabelStyle)
			{
				padding = new RectOffset(0, 0, 0, 0),
				contentOffset = Vector2.zero
			};
		}
		if (licenseStatusStyle == null)
		{
			licenseStatusStyle = new GUIStyle(smallMutedStyle)
			{
				fontStyle = (FontStyle)1
			};
		}
		licenseStatusStyle.normal.textColor = (Color)(current.Expired ? new Color(1f, 0.4f, 0.45f) : (ModuleManager.IsVip ? new Color(0.94f, 0.75f, 0.27f) : ColorAccent));
		Rect val = new Rect(rect.xMax - 98f, rect.y + 9f, 84f, 22f);
		DrawCardBackground(val, iconBoxTexture, alwaysOn: false);
		Rect val2 = val;
		string text;
		if (current.Expired)
		{
			text = "Expired";
		}
		else if (ModuleManager.IsVip)
		{
			text = "VIP";
		}
		else
		{
			text = (current.Trial ? "Trial" : "Active");
		}
		GUI.Label(val2, text, licenseStatusStyle);
		string licenseKey = current.LicenseKey;
		string text2;
		if (licenseKey.Length != 0)
		{
			text2 = (showLicenseKey ? licenseKey : MaskLicenseKey(licenseKey));
		}
		else
		{
			text2 = "License key unavailable";
		}
		DrawCardBackground(new Rect(rect.x + 14f, rect.y + 38f, rect.width - 28f, 30f), iconBoxTexture, alwaysOn: false);
		GUI.Label(new Rect(rect.x + 22f, rect.y + 41f, rect.width - 158f, 24f), text2, licenseValueStyle);
		if (licenseKey.Length > 0)
		{
			if (DrawTextButton(new Rect(rect.xMax - 126f, rect.y + 40f, 52f, 26f), showLicenseKey ? "Hide" : "Show", cardTexture, smallMutedStyle))
			{
				showLicenseKey = !showLicenseKey;
			}
			if (DrawTextButton(new Rect(rect.xMax - 66f, rect.y + 40f, 52f, 26f), "Copy", cardTexture, smallMutedStyle))
			{
				GUIUtility.systemCopyBuffer = licenseKey;
			}
		}
		float num = (rect.width - 42f) / 2f;
		float num2 = rect.x + 14f;
		float x = num2 + num + 14f;
		string text3 = (string.IsNullOrEmpty(current.DiscordUsername) ? "User unavailable" : ("@" + current.DiscordUsername));
		if (!string.IsNullOrEmpty(current.DiscordDisplayName) && current.DiscordDisplayName != current.DiscordUsername)
		{
			text3 = current.DiscordDisplayName + " (" + text3 + ")";
		}
		LicenseField(num2, rect.y + 76f, num, "Discord", text3);
		LicenseField(x, rect.y + 76f, num, "Discord ID", string.IsNullOrEmpty(current.DiscordId) ? "Not linked" : current.DiscordId);
		string value;
		if (ModuleManager.IsVip)
		{
			value = "VIP Lifetime";
		}
		else if (current.Trial)
		{
			value = "Free Trial";
		}
		else
		{
			value = (string.IsNullOrEmpty(current.Plan) ? "Unknown" : (char.ToUpperInvariant(current.Plan[0]) + current.Plan.Substring(1)));
		}
		LicenseField(num2, rect.y + 120f, num, "Plan", value);
		LicenseField(x, rect.y + 120f, num, "Expires", current.Lifetime ? "Never" : LicenseDate(current.ExpiresAt));
		LicenseField(num2, rect.y + 164f, num, "Buyer since", LicenseDate(current.RedeemedAt, time: false));
		LicenseField(x, rect.y + 164f, num, "Injections", current.Authentications.ToString());
		GUILayout.Space(12f);
	}

	private void LicenseField(float x, float y, float width, string label, string value)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		GUI.Label(new Rect(x, y, width, 18f), label, licenseCaptionStyle);
		GUI.Label(new Rect(x, y + 18f, width, 22f), value, licenseValueStyle);
	}

	private static string MaskLicenseKey(string key)
	{
		string[] array = key.Split('-');
		if (array.Length < 3)
		{
			if (key.Length >= 3)
			{
				return key[0] + new string('*', key.Length - 2) + key[key.Length - 1];
			}
			return new string('*', key.Length);
		}
		for (int i = 1; i < array.Length - 1; i++)
		{
			array[i] = new string('*', array[i].Length);
		}
		return string.Join("-", array);
	}

	private static string LicenseDate(long? value, bool time = true)
	{
		return LicenseInfo.Date(value)?.ToLocalTime().ToString(time ? "dd MMM yyyy  HH:mm" : "dd MMM yyyy") ?? "Unknown";
	}

	private void ReleaseFocusIfOurs()
	{
		string nameOfFocusedControl = GUI.GetNameOfFocusedControl();
		if (!string.IsNullOrEmpty(nameOfFocusedControl) && zenithControlNames.Contains(nameOfFocusedControl))
		{
			GUI.FocusControl((string)null);
		}
	}

	internal MainGUI(ModuleManager manager)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		MainGUI mainGUI = this;
		this.manager = manager;
		pages = new Dictionary<string, Action>
		{
			["Settings"] = DrawMenuSettings,
			["Client"] = DrawModulesPage,
			["Game"] = DrawModulesPage,
			["Overpowered"] = DrawModulesPage
		};
		foreach (ModuleInfo module in modules)
		{
			pages.TryAdd(module.Category, DrawModulesPage);
		}
		pages.Add("Players", DrawPlayersPage);
		pages.Add("Enabled", DrawEnabledPage);
		pages.Add("Favorites", DrawFavoritesPage);
		ModuleInfo giveRole = new ModuleInfo
		{
			Name = "Give Role [H]",
			HasKeybind = false
		};
		string[] roleNames = new string[6] { "Choose role", "Impostor", "Crewmate", "Vigilante", "Engineer", "Tracker" };
		int[] roleValues = new int[6] { 0, 2, 1, 5, 3, 10 };
		GHRyge.PlayerRole = RegisterModuleChoice(giveRole, "selected_role", "Role", 0, roleNames, roleValues);
		PlayerActionInfo playerActionInfo = playerActions.Find((PlayerActionInfo FbIcT2) => FbIcT2.Label == giveRole.Name);
		if (playerActionInfo != null)
		{
			playerActionInfo.OpenSettings = (PlayerState djhEdh) =>
			{
				mainGUI.OpenModuleSettings(giveRole);
			};
			playerActionInfo.ReadDetail = () => (GHRyge.PlayerRole.Value != 0) ? roleNames[System.Math.Max(0, Array.IndexOf(roleValues, GHRyge.PlayerRole.Value))] : _003CModule_003E.wmwAxPYhuHm("uZ_U]\u0016BY\u0016U^YYES\u0016DYZS", 54);
			Action<PlayerState> run = playerActionInfo.Run;
			playerActionInfo.Run = (PlayerState IHg7x2) =>
			{
				if (GHRyge.PlayerRole.Value == 0)
				{
					mainGUI.OpenModuleSettings(giveRole);
				}
				else
				{
					run(IHg7x2);
				}
			};
		}
		ModuleInfo moduleInfo = modules.Find((ModuleInfo epZbRM) => epZbRM.Name == _003CModule_003E.wmwAxPYhuHm("æÀÓÑ×ÀÁ", 178));
		string[] colorNames = new string[13]
		{
			"Choose color", "Red", "Orange", "Yellow", "Green", "Cyan", "Blue", "Purple", "Magenta", "Pink",
			"White", "Gray", "Black"
		};
		ModuleInfo playerColorSettings = new ModuleInfo
		{
			Name = "Give Color Name [H]",
			HasKeybind = false
		};
		GHRyge.PlayerNameColor = RegisterModuleChoice(playerColorSettings, "color", "Color", 0, colorNames);
		PlayerActionInfo playerActionInfo2 = playerActions.Find((PlayerActionInfo VjWtPq) => VjWtPq.Label == playerColorSettings.Name);
		if (playerActionInfo2 != null)
		{
			playerActionInfo2.OpenSettings = (PlayerState hdDtjs) =>
			{
				mainGUI.OpenModuleSettings(playerColorSettings);
			};
			playerActionInfo2.ReadDetail = () => (GHRyge.PlayerNameColor.Value != 0) ? colorNames[GHRyge.PlayerNameColor.Value] : _003CModule_003E.wmwAxPYhuHm("Þñôþö½éò½þõòòîø½þòñòï", 157);
			Action<PlayerState> run2 = playerActionInfo2.Run;
			playerActionInfo2.Run = (PlayerState zMXDZb) =>
			{
				if (GHRyge.PlayerNameColor.Value == 0)
				{
					mainGUI.OpenModuleSettings(playerColorSettings);
				}
				else
				{
					run2(zMXDZb);
				}
			};
		}
		ModuleInfo selfColor = modules.Find((ModuleInfo NPy7E0) => NPy7E0.Name == _003CModule_003E.wmwAxPYhuHm("S\u007f|\u007fb0^q}u", 16));
		selfColorModule = selfColor;
		if (selfColor != null)
		{
			GHRyge.SelfNameColor = RegisterModuleChoice(selfColor, "color", "Color", 0, colorNames);
			float selfHue = 0f, selfSat = 1f, selfBri = 1f;
			bool selfWheelActive = false;
			if (!string.IsNullOrEmpty(GHRyge.SelfNameHex))
			{
				if (ColorUtility.TryParseHtmlString("#" + GHRyge.SelfNameHex, out Color parsed))
					Color.RGBToHSV(parsed, out selfHue, out selfSat, out selfBri);
			}
			Texture2D wheelTex = null;
			Texture2D satGradTex = null;
			Texture2D briGradTex = null;
			selfColor.CustomOptions.Clear();
			selfColor.CustomOptions.Add(new ModuleOption
			{
				Label = "Color Wheel",
				Height = () => 420f,
				Draw = (Rect r) =>
				{
					int wheelSize = 160;
					float wheelRadius = wheelSize / 2f;
					float ringWidth = 18f;

					if (wheelTex == null)
					{
						wheelTex = new Texture2D(wheelSize, wheelSize, TextureFormat.RGBA32, false);
						wheelTex.filterMode = FilterMode.Bilinear;
						Color transparent = new Color(0, 0, 0, 0);
						for (int py = 0; py < wheelSize; py++)
						{
							for (int px2 = 0; px2 < wheelSize; px2++)
							{
								float dx2 = px2 - wheelRadius;
								float dy2 = -(py - wheelRadius);
								float dist2 = Mathf.Sqrt(dx2 * dx2 + dy2 * dy2);
								float innerR = wheelRadius - ringWidth;
								if (dist2 >= innerR - 1f && dist2 <= wheelRadius)
								{
									float hue2 = Mathf.Atan2(dy2, dx2) / (Mathf.PI * 2f);
									if (hue2 < 0f) hue2 += 1f;
									Color c2 = Color.HSVToRGB(hue2, 1f, 1f);
									float edge = Mathf.Clamp01((dist2 - innerR + 1f) * 2f);
									float outerEdge = Mathf.Clamp01((wheelRadius - dist2) * 2f);
									c2.a = Mathf.Min(edge, outerEdge);
									wheelTex.SetPixel(px2, py, c2);
								}
								else
								{
									wheelTex.SetPixel(px2, py, transparent);
								}
							}
						}
						wheelTex.Apply();
					}

					float cx = r.x + r.width / 2f;
					float wheelY = r.y + wheelRadius + 6f;
					Rect wheelRect = new Rect(cx - wheelRadius, wheelY - wheelRadius, wheelSize, wheelSize);
					GUI.DrawTexture(wheelRect, wheelTex);

					float hRad = selfHue * Mathf.PI * 2f;
					float midR = wheelRadius - ringWidth / 2f;
					float dotX = cx + Mathf.Cos(hRad) * midR;
					float dotY = wheelY + Mathf.Sin(hRad) * midR;
					GUI.color = new Color(0, 0, 0, 0.8f);
					GUI.DrawTexture(new Rect(dotX - 7f, dotY - 7f, 14f, 14f), Texture2D.whiteTexture);
					GUI.color = Color.HSVToRGB(selfHue, 1f, 1f);
					GUI.DrawTexture(new Rect(dotX - 5f, dotY - 5f, 10f, 10f), Texture2D.whiteTexture);
					GUI.color = Color.white;

					if (Event.current.type == EventType.MouseDown || Event.current.type == EventType.MouseDrag)
					{
						Vector2 mp = Event.current.mousePosition;
						float dx3 = mp.x - cx;
						float dy3 = mp.y - wheelY;
						float dist3 = Mathf.Sqrt(dx3 * dx3 + dy3 * dy3);
						if (dist3 >= wheelRadius - ringWidth - 4f && dist3 <= wheelRadius + 4f)
						{
							selfHue = Mathf.Atan2(dy3, dx3) / (Mathf.PI * 2f);
							if (selfHue < 0) selfHue += 1f;
							selfWheelActive = true;
							Event.current.Use();
						}
					}

					Color currentColor = Color.HSVToRGB(selfHue, selfSat, selfBri);
					float previewY = wheelY + wheelRadius + 12f;
					GUI.color = currentColor;
					GUI.DrawTexture(new Rect(cx - 30f, previewY, 60f, 24f), Texture2D.whiteTexture);
					GUI.color = Color.white;
					string hex3 = ColorToHex3(currentColor);
					GUI.Label(new Rect(cx - 30f, previewY + 26f, 60f, 20f), "#" + hex3, smallMutedStyle);

					float sliderY = previewY + 50f;
					float sliderW = r.width - 86f;
					float sliderH = 14f;

					// Saturation gradient bar
					GUI.Label(new Rect(r.x, sliderY, 82f, 20f), "Saturation", labelStyle);
					Rect satBarRect = new Rect(r.x + 84f, sliderY + 3f, sliderW, sliderH);
					if (satGradTex == null || satGradTex.width != (int)sliderW)
					{
						int tw = Mathf.Max(2, (int)sliderW);
						satGradTex = new Texture2D(tw, 1, TextureFormat.RGBA32, false);
						satGradTex.wrapMode = TextureWrapMode.Clamp;
						satGradTex.filterMode = FilterMode.Bilinear;
					}
					for (int sx = 0; sx < satGradTex.width; sx++)
					{
						float t2 = sx / (float)(satGradTex.width - 1);
						satGradTex.SetPixel(sx, 0, Color.HSVToRGB(selfHue, t2, selfBri));
					}
					satGradTex.Apply();
					DrawRoundedBar(satBarRect, satGradTex);
					float newSat = DrawBarHandle(satBarRect, selfSat);
					if (newSat != selfSat) { selfSat = newSat; selfWheelActive = true; }

					sliderY += 26f;
					GUI.Label(new Rect(r.x, sliderY, 82f, 20f), "Brightness", labelStyle);
					Rect briBarRect = new Rect(r.x + 84f, sliderY + 3f, sliderW, sliderH);
					if (briGradTex == null || briGradTex.width != (int)sliderW)
					{
						int tw2 = Mathf.Max(2, (int)sliderW);
						briGradTex = new Texture2D(tw2, 1, TextureFormat.RGBA32, false);
						briGradTex.wrapMode = TextureWrapMode.Clamp;
						briGradTex.filterMode = FilterMode.Bilinear;
					}
					for (int bx = 0; bx < briGradTex.width; bx++)
					{
						float t3 = bx / (float)(briGradTex.width - 1);
						briGradTex.SetPixel(bx, 0, Color.HSVToRGB(selfHue, selfSat, t3));
					}
					briGradTex.Apply();
					DrawRoundedBar(briBarRect, briGradTex);
					float newBri = DrawBarHandle(briBarRect, selfBri);
					if (newBri != selfBri) { selfBri = newBri; selfWheelActive = true; }

					sliderY += 30f;
					if (DrawTextButton(new Rect(r.x, sliderY, 110f, 26f), "White Colour", iconBoxTexture, smallMutedStyle))
					{
						selfHue = 0f; selfSat = 0f; selfBri = 1f;
						selfWheelActive = true;
					}

					sliderY += 32f;
					GUI.Label(new Rect(r.x, sliderY, 40f, 24f), "Hex", labelStyle);
					Rect hexInputRect = new Rect(r.x + 44f, sliderY, 80f, 24f);
					DrawCardBackground(hexInputRect, iconBoxTexture, alwaysOn: false);
					string currentHex = hex3;
					string newHex = DrawTextInput(hexInputRect, currentHex, "SelfColor:Hex", 3);
					if (newHex != currentHex && newHex.Length == 3)
					{
						string expanded = "" + newHex[0] + newHex[0] + newHex[1] + newHex[1] + newHex[2] + newHex[2];
						if (ColorUtility.TryParseHtmlString("#" + expanded, out Color parsed2))
						{
							Color.RGBToHSV(parsed2, out selfHue, out selfSat, out selfBri);
							selfWheelActive = true;
						}
					}

					sliderY += 32f;
					GUI.Label(new Rect(r.x, sliderY, 80f, 20f), "Presets", labelStyle);
					sliderY += 22f;
					string[] presetNames = { "Red", "Orange", "Yellow", "Green", "Cyan", "Aqua", "Blue", "Sky", "Black", "Brown", "Grey" };
					Color[] presetColors = {
						new Color(1f, 0.2f, 0.2f), new Color(1f, 0.6f, 0.2f), new Color(1f, 1f, 0.2f),
						new Color(0.2f, 1f, 0.2f), new Color(0f, 1f, 1f), new Color(0.3f, 0.9f, 0.9f),
						new Color(0.2f, 0.4f, 1f), new Color(0.5f, 0.8f, 1f), new Color(0.1f, 0.1f, 0.1f),
						new Color(0.4f, 0.2f, 0.07f), new Color(0.5f, 0.5f, 0.5f)
					};
					float pxStart = r.x;
					for (int i = 0; i < presetNames.Length; i++)
					{
						float bw = 50f;
						if (pxStart + bw > r.x + r.width)
						{
							pxStart = r.x;
							sliderY += 28f;
						}
						Rect presetRect = new Rect(pxStart, sliderY, bw - 4f, 24f);
						GUI.color = presetColors[i];
						GUI.DrawTexture(presetRect, Texture2D.whiteTexture);
						GUI.color = Color.white;
						if (GUI.Button(presetRect, "", GUIStyle.none))
						{
							Color.RGBToHSV(presetColors[i], out selfHue, out selfSat, out selfBri);
							selfWheelActive = true;
						}
						pxStart += bw;
					}

					if (selfWheelActive)
					{
						selfWheelActive = false;
						Color final2 = Color.HSVToRGB(selfHue, selfSat, selfBri);
						string finalHex = ColorToHex3(final2);
						string expanded2 = "" + finalHex[0] + finalHex[0] + finalHex[1] + finalHex[1] + finalHex[2] + finalHex[2];
						GHRyge.SelfNameHex = expanded2;
						GHRyge.SelfNameColor.Value = 0;
						var rig = _7Xh12l.Rig;
						if (rig != null)
							MB68Hv.ApplyCustomHexColor(rig.PState, expanded2);
						config.Save();
					}
				}
			});
			selfColor.ReadDetail = () => !string.IsNullOrEmpty(GHRyge.SelfNameHex) ? ("#" + GHRyge.SelfNameHex.Substring(0, System.Math.Min(3, GHRyge.SelfNameHex.Length))) : ((GHRyge.SelfNameColor.Value != 0) ? colorNames[GHRyge.SelfNameColor.Value] : _003CModule_003E.wmwAxPYhuHm("T{~t|7cx7t\u007fxxdr7tx{xe", 23));
			Func<bool> run3 = selfColor.Action;
			selfColor.Action = () =>
			{
				mainGUI.OpenModuleSettings(selfColor);
				return true;
			};
		}
		if (moduleInfo != null)
		{
			RnWCgO.RGBTracers = RegisterModuleToggle(moduleInfo, "rgb", "RGB Tracers", defaultValue: false);
		}
		ModuleInfo moduleInfo2 = modules.Find((ModuleInfo ji88Iz) => ji88Iz.Name == _003CModule_003E.wmwAxPYhuHm("Hogn!Us`bdsr", 1));
		if (moduleInfo2 != null)
		{
			RnWCgO.RGBInfoTracers = RegisterModuleToggle(moduleInfo2, "rgb", "RGB Tracers", defaultValue: false);
		}
		ModuleInfo moduleInfo3 = modules.Find((ModuleInfo moduleInfo11) => moduleInfo11.Name == _003CModule_003E.wmwAxPYhuHm("@}~w2F`sqw`a2IZO", 18));
		if (moduleInfo3 != null)
		{
			RnWCgO.RoleInfo = RegisterModuleToggle(moduleInfo3, "info", "Show Distance", defaultValue: false);
			RnWCgO.RGBRoleInfo = RegisterModuleToggle(moduleInfo3, "rgb_info", "RGB Info", defaultValue: false);
		}
		ModuleInfo moduleInfo4 = modules.Find((ModuleInfo LzafFY) => LzafFY.Name == _003CModule_003E.wmwAxPYhuHm("\u00b8\u009f\u0097\u0094\u0092\u0085\u0094\u0095Ñ¥\u0083\u0090\u0092\u0094\u0083\u0082", 241));
		if (moduleInfo4 != null)
		{
			RnWCgO.InfectedInfo = RegisterModuleToggle(moduleInfo4, "info", "Show Distance", defaultValue: false);
			RnWCgO.RGBInfectedInfo = RegisterModuleToggle(moduleInfo4, "rgb_info", "RGB Info", defaultValue: false);
		}
		ModuleInfo moduleInfo5 = modules.Find((ModuleInfo c7TjOf) => c7TjOf.Name == "Speed Boost");
		if (moduleInfo5 != null)
		{
			GHRyge.speed = RegisterModuleSlider(moduleInfo5, "speed", "Speed Boost Speed", 12f, 0f, 100f);
		}
		ModuleInfo moduleInfo6 = modules.Find((ModuleInfo mgIfIg) => mgIfIg.Name == _003CModule_003E.wmwAxPYhuHm("\v6914x\u001f-6x\u0003\u0010\u0005", 88));
		if (moduleInfo6 != null)
		{
			MB68Hv.SnailSpeed = RegisterModuleSlider(moduleInfo6, "snail_speed", "Snail Speed", 4f, 1f, 20f);
		}
		ModuleInfo rename = new ModuleInfo
		{
			Name = "SS Change Name [H]",
			HasKeybind = false
		};
		RegisterSessionText(rename, "Name", GHRyge.SSName);
		PlayerActionInfo playerActionInfo3 = playerActions.Find((PlayerActionInfo W3DbwJ) => W3DbwJ.Label == rename.Name);
		if (playerActionInfo3 != null)
		{
			Action<PlayerState> action = playerActionInfo3.Run;
			playerActionInfo3.OpenSettings = delegate
			{
				mainGUI.OpenModuleSettings(rename);
			};
			playerActionInfo3.Run = (PlayerState gi0cY1) =>
			{
				if (string.IsNullOrEmpty(GHRyge.SSName.Value))
				{
					mainGUI.OpenModuleSettings(rename);
				}
				else
				{
					action(gi0cY1);
				}
			};
		}
		ModuleInfo moduleInfo7 = modules.Find((ModuleInfo EHTngX) => EHTngX.Name == _003CModule_003E.wmwAxPYhuHm("ââ\u0091òÙÐßÖÔ\u0091ôÇÔÃÈÞßÔ\u0096Â\u0091ÿÐÜÔ\u0091êùì", 177));
		if (moduleInfo7 != null)
		{
			RegisterNameSetting(moduleInfo7, GHRyge.SSAllNames);
		}
		ModuleInfo moduleInfo8 = modules.Find((ModuleInfo dm5tp3) => dm5tp3.Name == _003CModule_003E.wmwAxPYhuHm("(\u001e\u000f[8\u000e\b\u000f\u0014\u0016[5\u001a\u0016\u001e", 123));
		if (moduleInfo8 != null)
		{
			RegisterNameSetting(moduleInfo8, GHRyge.CustomName);
		}
		ModuleInfo moduleInfo9 = modules.Find((ModuleInfo To9HPe) => To9HPe.Name == "Fly Mod");
		if (moduleInfo9 != null)
		{
			GHRyge.FlyUpKey = RegisterModuleKeybind(moduleInfo9, "up_key", "Up Key", 38);
			GHRyge.FlyDownKey = RegisterModuleKeybind(moduleInfo9, "down_key", "Down Key", 40);
			GHRyge.FlySpeed = RegisterModuleSlider(moduleInfo9, "fly_speed", "Fly Speed", 12f, 1f, 50f);
		}
		ModuleInfo? jarvisMod = modules.Find((ModuleInfo m) => m.Name == JarvisMod.Prefix || m.Name == "Jarvis");
		if (jarvisMod != null)
		{
			jarvisMod.CustomOptions.Add(new ModuleOption
			{
				Label = "Prefix",
				Height = () => 36f,
				Draw = (Rect r) =>
				{
					float labelW = LabelWidth("Prefix", r.width, 64f, 0.3f);
					GUI.Label(new Rect(r.x, r.y, labelW, r.height), "Prefix", labelStyle);
					Rect inputRect = new Rect(r.x + labelW + 6f, r.y, r.width - labelW - 6f, 28f);
					DrawCardBackground(inputRect, iconBoxTexture, alwaysOn: false);
					JarvisMod.PendingPrefix = DrawTextInput(inputRect, JarvisMod.PendingPrefix, "Jarvis:Prefix", 20);
				}
			});
		}
		ModuleInfo moduleInfo10 = modules.Find((ModuleInfo zQFtdr) => zQFtdr.Name == _003CModule_003E.wmwAxPYhuHm("zW\\A\u0018\u007fMV\u0018cpe", 56));
		if (moduleInfo10 == null)
		{
			return;
		}
		GHRyge.BodyGunPcKey = RegisterModuleChoice(moduleInfo10, "shoot_pc", "PC Shoot", 2, new string[2] { "Left Click", "Right Click" }, new int[2] { 1, 2 }, allowReset: true, isKeybind: true);
		string key = moduleInfo10.Name + ":shoot_vr";
		if (!config.ModuleSettings.ContainsKey(key))
		{
			int.TryParse(config.ModuleSettings.GetValueOrDefault(moduleInfo10.Name + ":shoot_vr_hand", "0"), out var result);
			if (!int.TryParse(config.ModuleSettings.GetValueOrDefault(moduleInfo10.Name + ":shoot_vr_button", "1"), out var result2))
			{
				result2 = 1;
			}
			config.ModuleSettings[key] = (System.Math.Clamp(result, 0, 1) * 6 + System.Math.Clamp(result2, 0, 5)).ToString();
		}
		GHRyge.BodyGunVrInput = RegisterModuleChoice(moduleInfo10, "shoot_vr", "VR Shoot", 1, new string[12]
		{
			"Left Trigger", "Left Grip", "Left Primary", "Left Secondary", "Left Stick Click", "Left Menu", "Right Trigger", "Right Grip", "Right Primary", "Right Secondary",
			"Right Stick Click", "Right Menu"
		}, null, allowReset: false, isKeybind: true);
	}

	internal void ResetPlayers()
	{
		selectedPlayer = null;
	}

	internal void Draw()
	{
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Invalid comparison between Unknown and I4
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Invalid comparison between Unknown and I4
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Invalid comparison between Unknown and I4
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Invalid comparison between Unknown and I4
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected Obj, but got Unknown
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Invalid comparison between Unknown and I4
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		ApplyPendingLogo();
		editingText = false;
		if (DrawIntro())
		{
			return;
		}
		DrawWatermark();
		if (!guiVisible || (int)Event.current.type == 0 || ((int)Event.current.type == 4 && ((int)Event.current.keyCode == 27 || (int)Event.current.keyCode == 13)))
		{
			activeTextControl = null;
			ReleaseFocusIfOurs();
		}
		if (dragging && (!guiVisible || settingsTarget != null))
		{
			if (GUIUtility.hotControl == dragControl)
			{
				GUIUtility.hotControl = 0;
			}
			dragging = false;
		}
		UpdateTheme();
		if (!guiVisible || roIXKv.DeskMode)
		{
			return;
		}
		ApplyClassicLayout();
		if (Time.unscaledTime < bindingClickBlockUntil && (Event.current.isMouse || Event.current.isKey))
		{
			Event.current.Use();
		}
		if ((int)Event.current.type == 4 && (int)Event.current.keyCode == 27 && pendingReset != ResetRequest.None)
		{
			pendingReset = ResetRequest.None;
			Event.current.Use();
		}
		if ((int)Event.current.type == 4 && (int)Event.current.keyCode == 27 && settingsTarget != null)
		{
			if (listeningForKey)
			{
				CancelKeybind();
			}
			else
			{
				settingsTarget = null;
				config.Save();
			}
			Event.current.Use();
		}
		if (!fontsReady)
		{
			BuildFontStyles();
		}
		if (!texturesReady || (UnityEngine.Object)panelTexture == (UnityEngine.Object)null)
		{
			BuildTextures();
		}
		if (settingsTarget == null && !tutorialOpen)
		{
			HandleDragging();
		}
		DrawKeybindHint();
		if (!config.TutorialSeen && !tutorialOpen)
		{
			ShowTutorial();
		}
		if (tutorialOpen && OpenProgress() >= 1f)
		{
			Event current = Event.current;
			if (current != null && (current.isMouse || (int)current.type == 6))
			{
				Rect val = TutorialCardRect();
				if (!val.Contains(current.mousePosition))
				{
					val = CurrentTutorialTarget();
					if (!val.Contains(current.mousePosition))
					{
						current.Use();
					}
				}
			}
		}
		Matrix4x4 matrix = GUI.matrix;
		Color color = GUI.color;
		float num = OpenProgress();
		float num2 = Mathf.Lerp(0.92f, 1f, num);
		Vector2 center = windowRect.center;
		Vector2 position = windowRect.position;
		GUI.matrix = matrix * Matrix4x4.Translate((Vector2)(position)) * Matrix4x4.Scale(new Vector3(layoutScale, layoutScale, 1f)) * Matrix4x4.Translate((Vector2)(-position)) * Matrix4x4.Translate((Vector2)(center)) * Matrix4x4.Scale(new Vector3(num2, num2, 1f)) * Matrix4x4.Translate((Vector2)(-center));
		GUI.color = new Color(color.r, color.g, color.b, color.a * num * layoutOpacity);
		for (int i = 1; i <= 4; i++)
		{
			float num3 = (float)i * 4f;
			DrawSurfaceLayer(new Rect(windowRect.x - num3, windowRect.y - num3 + 4f, windowRect.width + num3 * 2f, windowRect.height + num3 * 2f), panelTexture, new Color(0f, 0f, 0f, 0.13f));
		}
		GUISkin skin = GUI.skin;
		GUIStyle verticalScrollbar = skin.verticalScrollbar;
		GUIStyle verticalScrollbarThumb = skin.verticalScrollbarThumb;
		skin.verticalScrollbar = ScrollbarStyle(thumb: false);
		skin.verticalScrollbarThumb = ScrollbarStyle(thumb: true);
		GUI.BeginGroup(windowRect);
		try
		{
			DrawSurface(new Rect(0f, 0f, windowRect.width, windowRect.height), panelBorderTexture);
			DrawSurface(new Rect(1f, 1f, windowRect.width - 2f, windowRect.height - 2f), panelTexture);
			bool enabled = GUI.enabled;
			GUI.enabled = enabled && settingsTarget == null;
			DrawSidebar();
			GUILayout.BeginArea(new Rect(196f, 18f, windowRect.width - 218f, windowRect.height - 36f));
			try
			{
				pages[CurrentPage]();
			}
			finally
			{
				GUILayout.EndArea();
				GUI.enabled = enabled;
			}
			if (settingsTarget != null)
			{
				DrawSettingsPopup();
			}
		}
		catch (System.Exception ex)
		{
			MelonLogger.Error("GUI draw failed: " + ex);
		}
		finally
		{
			GUI.EndGroup();
			GUI.matrix = matrix;
			skin.verticalScrollbar = verticalScrollbar;
			skin.verticalScrollbarThumb = verticalScrollbarThumb;
			GUI.color = color;
			if (!editingText)
			{
				activeTextControl = null;
				ReleaseFocusIfOurs();
			}
		}
		if (tutorialOpen)
		{
			DrawTutorialOverlay();
		}
	}

	private Rect ScaledWindow()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		return new Rect(windowRect.x, windowRect.y, windowRect.width * layoutScale, windowRect.height * layoutScale);
	}

	private void ApplyClassicLayout()
	{
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Invalid comparison between Unknown and I4
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		MFPdfD classicLayout = ClassicLayout;
		layoutScale = ((classicLayout == null || tutorialOpen) ? 1f : classicLayout.Scale) * GHRyge.MenuScale;
		layoutOpacity = classicLayout?.Opacity ?? 1f;
		windowRect.width = ((float?)classicLayout?.Width) ?? 860f;
		windowRect.height = ((float?)classicLayout?.Height) ?? 530f;
		float num = windowRect.width * layoutScale;
		float num2 = windowRect.height * layoutScale;
		if (classicLayout != null && !dragging)
		{
			if (classicLayout.X <= -2f)
			{
				classicLayout.X = Mathf.Max(0f, ((float)Screen.width - num) * 0.5f);
				classicLayout.Y = Mathf.Max(0f, ((float)Screen.height - num2) * 0.5f);
				config.Save();
			}
			windowRect.position = (classicLayout.Placed ? new Vector2(classicLayout.X, classicLayout.Y) : new Vector2(100f, 70f));
		}
		windowRect.x = Mathf.Clamp(windowRect.x, 0f, Mathf.Max(0f, (float)Screen.width - num));
		windowRect.y = Mathf.Clamp(windowRect.y, 0f, Mathf.Max(0f, (float)Screen.height - num2));
		if ((int)Event.current.type == 7)
		{
			fpsFrames++;
			if (!(Time.unscaledTime - fpsTime < 0.5f))
			{
				fpsText = Mathf.RoundToInt((float)fpsFrames / (Time.unscaledTime - fpsTime)) + " FPS";
				fpsTime = Time.unscaledTime;
				fpsFrames = 0;
			}
		}
	}

	private void DrawKeybindHint()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		GUI.Label(new Rect(14f, (float)Screen.height - 34f, 260f, 22f), VkName(config.MenuKey) + "  MENU", mutedLabelStyle);
	}

	private void DrawSidebar()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		DrawSurface(new Rect(0f, 0f, 176f, windowRect.height), sidebarTexture);
		GUI.DrawTexture(new Rect(30f, 2f, 116f, 52f), mountainLogoTexture, ScaleMode.ScaleToFit);
		bool isVip = ModuleManager.IsVip;

		// Bottom pinned: Settings at very bottom, then FPS, then Enabled/Favorites
		MFPdfD? classicLayout = ClassicLayout;
		bool showFps = classicLayout != null && classicLayout.Fps;
		float settingsY = windowRect.height - 42f;
		float aboveSettings = settingsY;
		if (showFps) aboveSettings -= 20f;
		int bottomCount = 0;
		if (pages.ContainsKey("Enabled")) bottomCount++;
		if (pages.ContainsKey("Favorites")) bottomCount++;
		float separatorY = aboveSettings - bottomCount * 34f - 14f;

		float scrollTop = 60f;
		float scrollAreaH = Mathf.Max(36f, separatorY - scrollTop);

		float contentH = 0f;
		if (isVip && pages.ContainsKey("VIP")) contentH += 34f;
		foreach (string key in pages.Keys)
		{
			if (key != "Settings" && key != "Enabled" && key != "Favorites" && key != "VIP" && (key != "Admin" || _2neYFX.Enabled))
				contentH += 34f;
		}
		if (!isVip && pages.ContainsKey("VIP")) contentH += 38f;

		bool needsScroll = contentH > scrollAreaH;
		if (needsScroll)
		{
			sidebarScroll = GUI.BeginScrollView(new Rect(0f, scrollTop, 176f, scrollAreaH), sidebarScroll, new Rect(0f, 0f, 160f, contentH), false, true, GUIStyle.none, GUI.skin.verticalScrollbar);
		}

		float num = needsScroll ? 0f : scrollTop;
		if (isVip && pages.ContainsKey("VIP"))
		{
			num = DrawNavItem("VIP", num);
		}
		foreach (string key in pages.Keys)
		{
			if (key != "Settings" && key != "Enabled" && key != "Favorites" && key != "VIP" && (key != "Admin" || _2neYFX.Enabled))
			{
				num = DrawNavItem(key, num);
			}
		}
		if (!isVip && pages.ContainsKey("VIP"))
		{
			float num2 = num;
			Rect rect = new Rect(10f, num2, 156f, 34f);
			DrawVipTag(new Rect(rect.x + 12f, rect.y + 8f, 40f, 18f), locked: true);
			DrawLocked(() =>
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				GUI.Label(new Rect(rect.xMax - 52f, rect.y, 48f, rect.height), _003CModule_003E.wmwAxPYhuHm("X{w\u007fqp", 20), smallMutedStyle);
			});
			num += 40f;
		}
		if (!isVip && CurrentPage == "VIP")
		{
			CurrentPage = "Client";
		}

		if (needsScroll)
		{
			GUI.EndScrollView();
		}

		// Separator
		Color color = GUI.color;
		GUI.color = new Color(1f, 1f, 1f, 0.08f * color.a);
		GUI.DrawTexture(new Rect(18f, separatorY + 2f, 140f, 1f), (Texture)(UnityEngine.Object)Texture2D.whiteTexture);
		GUI.color = color;

		// Enabled + Favorites pinned
		float bottomY = separatorY + 14f;
		string[] array = new string[2] { "Enabled", "Favorites" };
		foreach (string text in array)
		{
			if (pages.ContainsKey(text))
			{
				bottomY = DrawNavItem(text, bottomY);
			}
		}
		if (showFps)
		{
			GUI.Label(new Rect(18f, settingsY - 20f, 140f, 18f), fpsText, smallMutedStyle);
		}
		if (pages.ContainsKey("Settings"))
		{
			DrawNavItem("Settings", settingsY);
		}
	}

	private void DrawSelected(Rect rect)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		DrawSurfaceLayer(rect, cardTexture, new Color(ColorAccent.r, ColorAccent.g, ColorAccent.b, 0.2f));
		DrawAccentTexture(new Rect(rect.x + 4f, rect.y + rect.height * 0.5f - 8f, 3f, 16f), Texture2D.whiteTexture);
	}

	[Obfuscation(Exclude = true, ApplyToMembers = true)]
	private float DrawNavItem(string page, float y)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(page))
		{
			return y;
		}
		bool flag = CurrentPage == page;
		Rect val = new Rect(10f, y, 156f, 34f);
		navRects[page] = val;
		if (flag || (GUI.enabled && val.Contains(Event.current.mousePosition)))
		{
			DrawCardBackground(val, cardTexture, flag);
		}
		if (flag)
		{
			DrawSelected(val);
		}
		if (GUI.Button(val, "", GUIStyle.none))
		{
			CancelKeybind();
			pendingReset = ResetRequest.None;
			CurrentPage = page;
		}
		if (page == "VIP")
		{
			DrawVipTag(new Rect(val.x + 12f, val.y + 8f, 40f, 18f), locked: false);
		}
		else
		{
			GUI.Label(new Rect(val.x + 14f, val.y, val.width - 14f, val.height), page, flag ? navLabelActiveStyle : navLabelStyle);
		}
		int num = ((page == "Enabled") ? Enumerable.Count(modules, (ModuleInfo moduleInfo) => !moduleInfo.IsAction && moduleInfo.Enabled) : ((page == "Favorites") ? config.Favorites.Count : 0));
		if (num > 0)
		{
			GUI.Label(new Rect(val.xMax - 30f, val.y, 26f, val.height), num.ToString(), smallMutedStyle);
		}
		return y + 34f;
	}

	private GUIStyle ScrollbarStyle(bool thumb)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		//IL_0038: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_005d: Expected Obj, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (scrollbarStyle == null || scrollbarThumbStyle == null)
		{
			scrollbarStyle = new GUIStyle
			{
				fixedWidth = 6f,
				margin = new RectOffset(6, 2, 2, 2)
			};
			scrollbarThumbStyle = new GUIStyle
			{
				fixedWidth = 6f,
				border = new RectOffset(3, 3, 3, 3)
			};
			scrollbarThumbStyle.normal.background = CreateRoundedTexture(8, 16, 3f, new Color(1f, 1f, 1f, 0.22f));
		}
		if (!thumb)
		{
			return scrollbarStyle;
		}
		return scrollbarThumbStyle;
	}

	[DllImport("user32.dll")]
	private static extern short GetAsyncKeyState(int virtualKey);

	internal void Update()
	{
		Visible = guiVisible;
		UpdateMouseOverMenu();
		EditingControls = guiVisible && (settingsTarget != null || listeningForKey || editingText);
		if (editingText && EditingControls && !listeningForKey)
		{
			keyWasDown = IsKeyDown(config.MenuKey);
			return;
		}
		bool flag = IsKeyDown(config.MenuKey);
		if (listeningForKey)
		{
			keyWasDown = flag;
			PollForKeybind();
			return;
		}
		if (flag && !keyWasDown)
		{
			guiVisible = !guiVisible;
			if (guiVisible)
			{
				StartOpenAnimation();
			}
		}
		keyWasDown = flag;
		PollModuleHotkeys();
	}

	private void PollForKeybind()
	{
		if (IsKeyDown(27))
		{
			CancelKeybind();
			return;
		}
		int[] array = ((customKeybind != null) ? ShootBindableKeys : BindableKeys);
		foreach (int vk in array)
		{
			if (!IsKeyDown(vk))
			{
				heldBeforeCapture.Remove(vk);
			}
			else
			{
				if (heldBeforeCapture.Contains(vk))
				{
					continue;
				}
				if ((bindingMenuKey || vk != config.MenuKey) && (customKeybind != null || !modules.Exists((ModuleInfo GWFdw4) => (bindingMenuKey || GWFdw4 != settingsTarget) && GWFdw4.Keybind == vk)))
				{
					if (customKeybind != null)
					{
						customKeybind(vk);
						bindingClickBlockUntil = Time.unscaledTime + 0.15f;
					}
					else if (bindingMenuKey)
					{
						config.MenuKey = vk;
					}
					else if (settingsTarget != null)
					{
						settingsTarget.Keybind = vk;
						settingsTarget.Held = true;
					}
					CancelKeybind();
					config.Save();
					break;
				}
				keybindMessage = "That key is already assigned.";
			}
		}
	}

	private void PollModuleHotkeys()
	{
		foreach (ModuleInfo module in modules)
		{
			if (module.Keybind == 0)
			{
				continue;
			}
			if ((GetAsyncKeyState(module.Keybind) & 0x8000) == 0)
			{
				module.Held = false;
			}
			else if (!module.Held)
			{
				module.Held = true;
				if (module.IsAction)
				{
					module.PressedUntil = Time.unscaledTime + 0.12f;
				}
				manager.Trigger(module);
			}
		}
	}

	private void HandleDragging()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Invalid comparison between Unknown and I4
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Invalid comparison between Unknown and I4
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Invalid comparison between Unknown and I4
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Invalid comparison between Unknown and I4
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		Event current = Event.current;
		dragControl = GUIUtility.GetControlID(1514426951, (FocusType)2);
		float num = layoutScale;
		Rect val = new Rect(windowRect.x, windowRect.y, windowRect.width * num, 58f * num);
		Rect val2 = new Rect(windowRect.x + (windowRect.width - 292f) * num, windowRect.y + 18f * num, 270f * num, 34f * num);
		if ((int)current.type == 0 && current.button == 0 && GUIUtility.hotControl == 0)
		{
			MFPdfD? classicLayout = ClassicLayout;
			if ((classicLayout == null || !classicLayout.Locked) && val.Contains(current.mousePosition) && !val2.Contains(current.mousePosition))
			{
				GUIUtility.hotControl = dragControl;
				ReleaseFocusIfOurs();
				dragging = true;
				dragOffset = current.mousePosition - windowRect.position;
				current.Use();
			}
		}
		if (!dragging || GUIUtility.hotControl != dragControl)
		{
			return;
		}
		if ((int)current.type == 3)
		{
			Vector2 val3 = current.mousePosition - dragOffset;
			windowRect.x = Mathf.Clamp(val3.x, 0f, Mathf.Max(0f, (float)Screen.width - windowRect.width * num));
			windowRect.y = Mathf.Clamp(val3.y, 0f, Mathf.Max(0f, (float)Screen.height - windowRect.height * num));
			current.Use();
		}
		else if (((int)current.type == 1 && current.button == 0) || (int)current.type == 11)
		{
			GUIUtility.hotControl = 0;
			dragging = false;
			if ((int)current.type == 1)
			{
				current.Use();
			}
			if (ClassicLayout != null)
			{
				ClassicLayout.X = windowRect.x;
				ClassicLayout.Y = windowRect.y;
				config.Save();
			}
		}
	}

	private static string VkName(int vk)
	{
		switch (vk)
		{
		case 0:
			return "None";
		case 112:
		case 113:
		case 114:
		case 115:
		case 116:
		case 117:
		case 118:
		case 119:
		case 120:
		case 121:
		case 122:
		case 123:
		case 124:
		case 125:
		case 126:
		case 127:
		case 128:
		case 129:
		case 130:
		case 131:
		case 132:
		case 133:
		case 134:
		case 135:
			return "F" + (vk - 111);
		default:
			if (vk >= 65 && vk <= 90)
			{
				return ((char)vk).ToString();
			}
			if (vk >= 48 && vk <= 57)
			{
				return ((char)vk).ToString();
			}
			return vk switch
			{
				1 => "Left Mouse", 
				2 => "Right Mouse", 
				4 => "Middle Mouse", 
				5 => "Mouse 4", 
				6 => "Mouse 5", 
				32 => "Space", 
				162 => "Left Ctrl", 
				163 => "Right Ctrl", 
				160 => "Left Shift", 
				161 => "Right Shift", 
				164 => "Left Alt", 
				165 => "Right Alt", 
				9 => "Tab", 
				13 => "Enter", 
				8 => "Backspace", 
				20 => "Caps Lock", 
				33 => "Page Up", 
				34 => "Page Down", 
				35 => "End", 
				36 => "Home", 
				37 => "Left", 
				38 => "Up", 
				39 => "Right", 
				40 => "Down", 
				45 => "Insert", 
				46 => "Delete", 
				_ => "Key " + vk, 
			};
		}
	}

	private void DrawModulesPage()
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		foreach (ModuleInfo module in modules)
		{
			if (!(module.Category != CurrentPage))
			{
				num++;
				if (!module.IsAction && module.Enabled)
				{
					num2++;
				}
			}
		}
		DrawSearchHeader(CurrentPage, ref searchText, ref gridScroll, num + " modules" + ((num2 > 0) ? ("  ·  " + num2 + " on") : ""));
		gridScroll = GUILayout.BeginScrollView(gridScroll, (Il2CppReferenceArray<GUILayoutOption>)null);
		int num3 = 0;
		bool flag = false;
		GridCardWidth(out var columns);
		GUILayout.BeginHorizontal((Il2CppReferenceArray<GUILayoutOption>)null);
		foreach (ModuleInfo module2 in modules)
		{
			if (module2.Category == CurrentPage && MatchesSearch(module2.Name, searchText))
			{
				flag = true;
				DrawModuleCard(module2);
				GUILayout.Space(12f);
				if (++num3 >= columns)
				{
					num3 = 0;
					GUILayout.EndHorizontal();
					GUILayout.Space(12f);
					GUILayout.BeginHorizontal((Il2CppReferenceArray<GUILayoutOption>)null);
				}
			}
		}
		GUILayout.EndHorizontal();
		if (!flag)
		{
			GUILayout.Label("No matching modules.", mutedLabelStyle, (Il2CppReferenceArray<GUILayoutOption>)null);
		}
		GUILayout.EndScrollView();
	}

	private void DrawModuleCard(ModuleInfo module)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		float num = GridCardWidth(out var _);
		Rect rect = GUILayoutUtility.GetRect(num, DescriptionsOn ? 84f : 68f, new GUILayoutOption[1] { GUILayout.Width(num) });
		DrawFavoriteClick(rect, module);
		string detail = module.ReadDetail?.Invoke() ?? module.Detail;
		bool flag = DrawControlCard(rect, module.Name, detail, !module.IsAction, module.Enabled, hasSettings: true, out var settingsClicked, module.Keybind, module.IsAction && Time.unscaledTime < module.PressedUntil, DescriptionsOn);
		if (settingsClicked)
		{
			settingsTarget = module;
			settingsScroll = Vector2.zero;
		}
		if (flag && GHRyge.ShiftFavorite && IsKeyDown(16))
		{
			ToggleFavorite(module);
		}
		else if (flag)
		{
			manager.Trigger(module);
		}
		DrawFavoriteLabel(rect, module);
	}

	private void DrawPlayersPage()
	{
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(UnityEngine.Object)selectedPlayer == (UnityEngine.Object)null)
		{
			DrawSearchHeader("Players", ref playerSearchText, ref playerScroll);
		}
		else
		{
			DrawSearchHeader("Players", ref playerControlSearchText, ref playerControlScroll);
		}
		SpawnManager spawn = _7Xh12l.Spawn;
		if ((UnityEngine.Object)(UnityEngine.Object)spawn == (UnityEngine.Object)null)
		{
			GUILayout.Label("No players found.", mutedLabelStyle, (Il2CppReferenceArray<GUILayoutOption>)null);
			return;
		}
		var activePlayerStates = spawn.ActivePlayerStates;
		if (activePlayerStates == null || activePlayerStates.Count == 0)
		{
			selectedPlayer = null;
			GUILayout.Label("No players found.", mutedLabelStyle, (Il2CppReferenceArray<GUILayoutOption>)null);
			return;
		}
		ModuleManager.Target();
		if ((UnityEngine.Object)(UnityEngine.Object)selectedPlayer == (UnityEngine.Object)null)
		{
			List<PlayerState> list = new List<PlayerState>();
			for (int i = 0; i < activePlayerStates.Count; i++)
			{
				PlayerState val = activePlayerStates[i];
				if ((UnityEngine.Object)(UnityEngine.Object)val != (UnityEngine.Object)null)
				{
					list.Add(val);
				}
			}
			list.Sort((PlayerState GGzqMG, PlayerState P2my3R) => P2my3R.PlayerId.CompareTo(GGzqMG.PlayerId));
			bool flag = false;
			playerScroll = GUILayout.BeginScrollView(playerScroll, (Il2CppReferenceArray<GUILayoutOption>)null);
			for (int num = 0; num < list.Count; num++)
			{
				PlayerState val2 = list[num];
				if (MatchesSearch(val2.NetworkName.Value + " " + _7Xh12l.cluxVB(val2) + " " + val2.PlayerId, playerSearchText))
				{
					flag = true;
					Rect rect = GUILayoutUtility.GetRect(10f, 68f, new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
					string value = val2.NetworkName.Value;
					int playerId = val2.PlayerId;
					XRRig? rig = _7Xh12l.Rig;
					int? num2;
					if (rig == null)
					{
						num2 = null;
					}
					else
					{
						PlayerState pState = rig.PState;
						num2 = ((pState != null) ? new int?(pState.PlayerId) : ((int?)null));
					}
					string label = value + ((playerId == num2) ? " (You)" : "") + "  |  " + _7Xh12l.cluxVB(val2);
					if (DrawControlCard(rect, label, "Player ID " + val2.PlayerId, isToggle: false, enabled: false, hasSettings: false, out var _))
					{
						selectedPlayer = val2;
						playerControlScroll = Vector2.zero;
					}
					GUILayout.Space(6f);
				}
			}
			if (!flag)
			{
				GUILayout.Label("No matching players.", mutedLabelStyle, (Il2CppReferenceArray<GUILayoutOption>)null);
			}
			GUILayout.EndScrollView();
		}
		else
		{
			if (!((UnityEngine.Object)(UnityEngine.Object)selectedPlayer != (UnityEngine.Object)null))
			{
				return;
			}
			PlayerState val3 = selectedPlayer;
			GUILayout.BeginHorizontal((Il2CppReferenceArray<GUILayoutOption>)null);
			Rect rect2 = GUILayoutUtility.GetRect(84f, 32f, new GUILayoutOption[1] { GUILayout.Width(84f) });
			if (DrawTextButton(rect2, "← Players", cardTexture, smallMutedStyle))
			{
				manager.DisablePlayerToggles(val3);
				selectedPlayer = null;
				GUILayout.EndHorizontal();
				return;
			}
			GUILayout.Space(10f);
			GUILayout.Label(val3.NetworkName.Value, cardTitleStyle, (Il2CppReferenceArray<GUILayoutOption>)null);
			GUILayout.EndHorizontal();
			GUILayout.Space(10f);
			playerControlScroll = GUILayout.BeginScrollView(playerControlScroll, (Il2CppReferenceArray<GUILayoutOption>)null);
			List<PlayerActionInfo> list2 = playerActions.FindAll((PlayerActionInfo action) => MatchesSearch(action.Label, playerControlSearchText));
			float num3 = GridCardWidth(out var columns);
			int num4 = 0;
			GUILayout.BeginHorizontal((Il2CppReferenceArray<GUILayoutOption>)null);
			foreach (PlayerActionInfo item in list2)
			{
				Rect rect3 = GUILayoutUtility.GetRect(num3, 68f, new GUILayoutOption[1] { GUILayout.Width(num3) });
				if (item.ReadToggle != null && item.SetToggle != null)
				{
					string text = MainConfig.PlayerKey("PlayerToggle:" + item.Label, val3);
					bool flag2 = item.ReadToggle(val3);
					if (config.PlayerToggles.TryGetValue(text, out var value2))
					{
						flag2 = value2;
						if (manager.AppliedPlayerToggles.Add(text))
						{
							item.SetToggle(val3, flag2);
						}
					}
					if (DrawControlCard(rect3, item.Label, item.ReadDetail?.Invoke() ?? item.Detail, isToggle: true, flag2, item.OpenSettings != null, out var settingsClicked2))
					{
						try
						{
							item.SetToggle(val3, !flag2);
						}
						catch (System.Exception ex)
						{
							MelonLogger.Error(item.Label + " failed: " + ex.Message);
						}
					}
					if (settingsClicked2 && item.OpenSettings != null)
					{
						item.OpenSettings(val3);
					}
				}
				else
				{
					bool flag3 = DrawControlCard(rect3, item.Label, item.ReadDetail?.Invoke() ?? item.Detail, isToggle: false, enabled: false, item.OpenSettings != null, out var settingsClicked3);
					if ((item.OpenSettings != null) & settingsClicked3)
					{
						try
						{
							item.OpenSettings(val3);
						}
						catch (System.Exception ex2)
						{
							MelonLogger.Error(item.Label + " settings failed: " + ex2.Message);
						}
					}
					if (flag3)
					{
						try
						{
							item.Run(val3);
						}
						catch (System.Exception ex3)
						{
							MelonLogger.Error(item.Label + " failed: " + ex3.Message);
						}
					}
				}
				GUILayout.Space(12f);
				if (++num4 % columns == 0 && num4 < list2.Count)
				{
					GUILayout.EndHorizontal();
					GUILayout.Space(12f);
					GUILayout.BeginHorizontal((Il2CppReferenceArray<GUILayoutOption>)null);
				}
			}
			GUILayout.EndHorizontal();
			if (list2.Count == 0)
			{
				GUILayout.Label("No matching controls.", mutedLabelStyle, (Il2CppReferenceArray<GUILayoutOption>)null);
			}
			GUILayout.EndScrollView();
		}
	}

	private bool DrawControlCard(Rect rect, string label, string detail, bool isToggle, bool enabled, bool hasSettings, out bool settingsClicked, int keybind = 0, bool pressed = false, bool wrapDetail = false)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected Obj, but got Unknown
		//IL_013b: Expected Obj, but got Unknown
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		bool flag = isToggle & enabled;
		DrawCardBackground(rect, cardTexture, flag, pressed);
		if (flag)
		{
			DrawSelected(rect);
		}
		float num = rect.yMax - (wrapDetail ? 22f : 25f);
		Rect val = new Rect(rect.x, rect.y, hasSettings ? (rect.width - 40f) : rect.width, 36f);
		GUI.Label(new Rect(rect.x + 14f, rect.y + (wrapDetail ? 3f : 5f), rect.width - (hasSettings ? 58f : 28f), wrapDetail ? 26f : 38f), label, moduleTitleStyle);
		if (wrapDetail && !string.IsNullOrEmpty(detail))
		{
			if (wrapStyle == null || wrapSource != mutedLabelStyle)
			{
				wrapSource = mutedLabelStyle;
				wrapStyle = new GUIStyle(mutedLabelStyle)
				{
					fontSize = 11,
					wordWrap = true,
					clipping = (TextClipping)1,
					alignment = (TextAnchor)0,
					padding = new RectOffset(0, 0, 0, 0)
				};
			}
			GUI.Label(new Rect(rect.x + 14f, rect.y + 28f, rect.width - 28f, num - rect.y - 29f), detail, wrapStyle);
		}
		if (isToggle)
		{
			DrawToggleState(new Rect(rect.x + 14f, num, 58f, 20f), enabled, label);
		}
		else if (!wrapDetail && !string.IsNullOrEmpty(detail))
		{
			GUI.Label(new Rect(rect.x + 14f, num, rect.width - ((keybind != 0) ? 104f : 50f), 18f), detail, mutedLabelStyle);
		}
		if (keybind != 0)
		{
			Rect rect2 = new Rect(rect.xMax - 86f, num, 50f, 18f);
			DrawSurface(rect2, iconBoxTexture);
			GUI.Label(new Rect(rect2.x + 7f, rect2.y, rect2.width - 9f, rect2.height), VkName(keybind), smallMutedStyle);
		}
		if (hasSettings)
		{
			Rect val2 = new Rect(rect.x + rect.width - 36f, rect.y + 9f, 24f, 24f);
			DrawCardBackground(val2, iconBoxTexture, alwaysOn: true);
			DrawAccentTexture(new Rect(val2.x + 4f, val2.y + 4f, 16f, 16f), gearIconTexture);
			settingsClicked = GUI.Button(val2, "", GUIStyle.none);
		}
		else
		{
			settingsClicked = false;
		}
		bool flag2 = GUI.Button(val, "", GUIStyle.none);
		bool flag3 = GUI.Button(new Rect(rect.x, rect.y + 36f, rect.width, rect.height - 36f), "", GUIStyle.none);
		return flag2 | flag3;
	}

	private void DrawWatermark()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected Obj, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected Obj, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected Obj, but got Unknown
		if (config.ShowWatermark)
		{
			if ((int)Event.current.type == 7)
			{
				watermarkFrames++;
			}
			float unscaledTime = Time.unscaledTime;
			if (watermarkWindowStart <= 0f)
			{
				watermarkWindowStart = unscaledTime;
			}
			if (unscaledTime - watermarkWindowStart >= 1f)
			{
				watermarkFps = Mathf.RoundToInt((float)watermarkFrames / (unscaledTime - watermarkWindowStart));
				watermarkFrames = 0;
				watermarkWindowStart = unscaledTime;
				watermarkPing = WatermarkPing();
			}
			if (watermarkTitleStyle == null)
			{
				watermarkTitleStyle = new GUIStyle(GUI.skin.label)
				{
					alignment = (TextAnchor)2,
					fontSize = 16,
					fontStyle = (FontStyle)1,
					clipping = (TextClipping)0
				};
			}
			if (watermarkLineStyle == null)
			{
				GUIStyle val = new GUIStyle(GUI.skin.label)
				{
					alignment = (TextAnchor)2,
					fontSize = 12,
					clipping = (TextClipping)0
				};
				val.normal.textColor = new Color(1f, 1f, 1f, 0.68f);
				watermarkLineStyle = val;
			}
			if (watermarkSubStyle == null)
			{
				GUIStyle val2 = new GUIStyle(GUI.skin.label)
				{
					alignment = (TextAnchor)2,
					fontSize = 13,
					clipping = (TextClipping)0
				};
				val2.normal.textColor = new Color(1f, 1f, 1f, 0.82f);
				watermarkSubStyle = val2;
			}
			float t = Mathf.PingPong(unscaledTime * 0.4f, 1f);
			watermarkTitleStyle.normal.textColor = Color.Lerp(new Color(0.6f, 0.04f, 0.04f, 1f), new Color(0.15f, 0.0f, 0.0f, 1f), t);
			float num = (float)Screen.width - 265f - 14f;
			float num2 = (float)Screen.height - 94f;
			GUI.Label(new Rect(num, num2, 265f, 24f), "Hex", watermarkTitleStyle);
			GUI.Label(new Rect(num, num2 + 22f, 265f, 20f), "FPS " + watermarkFps + "   PING " + watermarkPing, watermarkLineStyle);
			GUI.Label(new Rect(num, num2 + 42f, 265f, 22f), "By Notz", watermarkSubStyle);
		}
	}

	private static string WatermarkPing()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkRunner networkRunner = _7Xh12l.networkRunner;
		XRRig? rig = _7Xh12l.Rig;
		PlayerState val = ((rig != null) ? rig.PState : null);
		if ((UnityEngine.Object)(UnityEngine.Object)networkRunner == (UnityEngine.Object)null || !networkRunner.IsRunning || (UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null)
		{
			return "--";
		}
		return Mathf.RoundToInt((float)networkRunner.GetPlayerRtt((PlayerRef)(val.PlayerId)) * 1000f) + " ms";
	}

	private void DrawSettingsTabs()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		Rect rect = GUILayoutUtility.GetRect(10f, 32f, new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		bool isVip = ModuleManager.IsVip;
		string[] array = (isVip ? VipTabs : BasicTabs);
		if (!isVip && settingsPage == "GUI")
		{
			settingsPage = "Menu";
		}
		for (int i = 0; i < array.Length; i++)
		{
			Rect tab = new Rect(rect.x + (float)i * 136f, rect.y, 128f, 32f);
			if (!isVip && array[i] == "GUI")
			{
				DrawLocked(() =>
				{
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					DrawTextButton(tab, _003CModule_003E.wmwAxPYhuHm("\u0099\u008b\u0097", 222), iconBoxTexture, navLabelStyle);
				});
				DrawVipTag(new Rect(tab.xMax - 44f, tab.y + 7f, 36f, 18f), locked: true);
				continue;
			}
			bool flag = array[i] == settingsPage;
			if (DrawTextButton(tab, array[i], flag ? cardActiveTexture : iconBoxTexture, flag ? navLabelActiveStyle : navLabelStyle))
			{
				settingsPage = array[i];
				menuSettingsScroll = Vector2.zero;
			}
			if (array[i] == "GUI")
			{
				DrawVipTag(new Rect(tab.xMax - 44f, tab.y + 7f, 36f, 18f), locked: false);
			}
		}
		GUILayout.Space(14f);
	}

	private Rect SettingCard(string label)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Rect rect = GUILayoutUtility.GetRect(10f, 48f, new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		DrawCardBackground(rect, cardTexture, alwaysOn: false);
		GUI.Label(new Rect(rect.x + 14f, rect.y + 12f, 300f, 24f), label, cardTitleStyle);
		GUILayout.Space(10f);
		return rect;
	}

	private bool SwitchCard(string label, bool value)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Rect val = SettingCard(label);
		if (!DrawTextButton(new Rect(val.xMax - 130f, val.y + 10f, 116f, 28f), value ? "On" : "Off", value ? cardActiveTexture : iconBoxTexture, smallMutedStyle))
		{
			return value;
		}
		value = !value;
		pendingSave = true;
		return value;
	}

	private float StepCard(string label, float value, float step, float min, float max, string format)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		Rect val = SettingCard(label);
		float num = val.xMax - 200f;
		float num2 = value;
		if (DrawTextButton(new Rect(num, val.y + 10f, 32f, 28f), "‹", iconBoxTexture, cardTitleStyle))
		{
			num2 = Mathf.Max(min, value - step);
		}
		GUI.Label(new Rect(num + 36f, val.y + 10f, 114f, 28f), string.Format(CultureInfo.InvariantCulture, format, value), smallMutedStyle);
		if (DrawTextButton(new Rect(num + 154f, val.y + 10f, 32f, 28f), "›", iconBoxTexture, cardTitleStyle))
		{
			num2 = Mathf.Min(max, value + step);
		}
		if (!Mathf.Approximately(num2, value))
		{
			pendingSave = true;
		}
		return Mathf.Round(num2 * 10f) / 10f;
	}

	private void SaveIfChanged()
	{
		if (pendingSave)
		{
			pendingSave = false;
			config.Save();
		}
	}

	private void DrawNotificationSettings()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		GHRyge.ShowNotifications = SwitchCard("Show Notifications", GHRyge.ShowNotifications);
		GHRyge.NotificationsOnTop = SwitchCard("Notifications On Top", GHRyge.NotificationsOnTop);
		GHRyge.NotificationTime = StepCard("Notification Time", GHRyge.NotificationTime, 0.5f, 1f, 10f, "{0:0.0} seconds");
		GHRyge.NotificationScale = StepCard("Notification Scale", GHRyge.NotificationScale, 0.1f, 0.5f, 2f, "{0:0.0}x");
		Rect val = SettingCard("Notification Position");
		if (DrawTextButton(new Rect(val.xMax - 130f, val.y + 10f, 116f, 28f), GHRyge.NotificationCorners[GHRyge.NotificationCorner], iconBoxTexture, smallMutedStyle))
		{
			GHRyge.NotificationCorner = (GHRyge.NotificationCorner + 1) % GHRyge.NotificationCorners.Length;
			pendingSave = true;
		}
		Rect val2 = SettingCard("Test Notification");
		if (DrawTextButton(new Rect(val2.xMax - 130f, val2.y + 10f, 116f, 28f), "Send", iconBoxTexture, smallMutedStyle))
		{
			XhuKLn.cG434o("[<color=cyan>TEST</color>] Notifications are working", eESlwC: true);
		}
		SaveIfChanged();
	}

	private void DrawVrSettings()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Rect val = SettingCard("VR Menu Button");
		if (DrawTextButton(new Rect(val.xMax - 130f, val.y + 10f, 116f, 28f), roIXKv.ButtonNames[config.VRMenuButton], iconBoxTexture, smallMutedStyle))
		{
			config.VRMenuButton = (config.VRMenuButton + 1) % roIXKv.ButtonNames.Length;
			pendingSave = true;
		}
		GHRyge.ForceVrMenu = SwitchCard("Force VR Menu Open", GHRyge.ForceVrMenu);
		SaveIfChanged();
	}

	private void DrawGuiSettings()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		GHRyge.VipGuiBeta = SwitchCard("VIP GUI Beta", GHRyge.VipGuiBeta);
		MFPdfD mFPdfD = (GHRyge.VipGuiBeta ? GHRyge.BetaLayout : GHRyge.ClassicLayout);
		Rect val = TallCard("Window", 88f);
		GUI.Label(new Rect(val.x + 14f, val.y + 40f, 130f, 20f), GHRyge.VipGuiBeta ? "Beta menu" : "Classic menu", mutedLabelStyle);
		float num = val.x + 150f;
		float x = num + 236f;
		mFPdfD.Scale = Tenth(Stepper(num, val.y + 10f, "Size", mFPdfD.Scale, 0.1f, 0.5f, 2f, "{0:0.0}x"));
		mFPdfD.Opacity = Tenth(Stepper(x, val.y + 10f, "Opacity", mFPdfD.Opacity, 0.1f, 0.4f, 1f, "{0:0%}"));
		mFPdfD.Width = (int)Stepper(num, val.y + 50f, "Width", mFPdfD.Width, 20f, mFPdfD.MinWidth, mFPdfD.MaxWidth, "{0:0}");
		mFPdfD.Height = (int)Stepper(x, val.y + 50f, "Height", mFPdfD.Height, 20f, mFPdfD.MinHeight, mFPdfD.MaxHeight, "{0:0}");
		Rect val2 = SettingCard("Options");
		float num2 = val2.xMax - 384f - 10f;
		if (Pill(new Rect(num2, val2.y + 10f, 90f, 28f), "Lock", mFPdfD.Locked))
		{
			mFPdfD.Locked = !mFPdfD.Locked;
		}
		if (Pill(new Rect(num2 + 96f, val2.y + 10f, 90f, 28f), "FPS", mFPdfD.Fps))
		{
			mFPdfD.Fps = !mFPdfD.Fps;
		}
		if (Pill(new Rect(num2 + 192f, val2.y + 10f, 90f, 28f), "Center", on: false))
		{
			mFPdfD.Center();
		}
		if (Pill(new Rect(num2 + 288f, val2.y + 10f, 90f, 28f), "Reset", on: false))
		{
			mFPdfD.Reset();
		}
		DrawCustomThemeCard();
		SaveIfChanged();
	}

	private static float Tenth(float value)
	{
		return Mathf.Round(value * 10f) / 10f;
	}

	private Rect TallCard(string label, float height)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		Rect rect = GUILayoutUtility.GetRect(10f, height, new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		DrawCardBackground(rect, cardTexture, alwaysOn: false);
		GUI.Label(new Rect(rect.x + 14f, rect.y + 12f, 130f, 24f), label, cardTitleStyle);
		GUILayout.Space(10f);
		return rect;
	}

	private float Stepper(float x, float y, string label, float value, float step, float min, float max, string format)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		GUI.Label(new Rect(x, y, 66f, 28f), label, smallMutedStyle);
		float num = value;
		if (DrawTextButton(new Rect(x + 70f, y, 28f, 28f), "‹", iconBoxTexture, cardTitleStyle))
		{
			num = Mathf.Max(min, value - step);
		}
		GUI.Label(new Rect(x + 102f, y, 78f, 28f), string.Format(CultureInfo.InvariantCulture, format, value), smallMutedStyle);
		if (DrawTextButton(new Rect(x + 184f, y, 28f, 28f), "›", iconBoxTexture, cardTitleStyle))
		{
			num = Mathf.Min(max, value + step);
		}
		if (!Mathf.Approximately(num, value))
		{
			pendingSave = true;
		}
		return num;
	}

	private bool Pill(Rect rect, string label, bool on)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (!DrawTextButton(rect, label, on ? cardActiveTexture : iconBoxTexture, smallMutedStyle))
		{
			return false;
		}
		pendingSave = true;
		return true;
	}

	private static void DrawLocked(Action draw)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		bool enabled = GUI.enabled;
		Color color = GUI.color;
		GUI.enabled = false;
		GUI.color = new Color(color.r, color.g, color.b, color.a * 0.45f);
		try
		{
			draw();
		}
		finally
		{
			GUI.enabled = enabled;
			GUI.color = color;
		}
	}

	private void LockedCard(string label)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		DrawLocked(() =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Rect val = SettingCard(label);
			lockedRect = val;
		});
		DrawVipTag(new Rect(lockedRect.xMax - 58f, lockedRect.y + 15f, 44f, 18f), locked: true);
	}

	private void DrawVipTag(Rect rect, bool locked)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (vipTagStyle == null)
		{
			vipTagStyle = new GUIStyle(smallMutedStyle)
			{
				alignment = (TextAnchor)4,
				fontStyle = (FontStyle)1
			};
			vipTagStyle.normal.textColor = new Color(0.17f, 0.11f, 0.02f, 1f);
		}
		Color tint = (Color)(locked ? new Color(VipGold.r * 0.75f, VipGold.g * 0.75f, VipGold.b * 0.75f, 0.85f) : VipGold);
		DrawSurfaceLayer(rect, cardTexture, tint);
		GUI.Label(rect, "VIP", vipTagStyle);
	}

	private void DrawWatermarkCard()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		GUILayout.Space(18f);
		Rect rect = GUILayoutUtility.GetRect(10f, 48f, new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		DrawCardBackground(rect, cardTexture, alwaysOn: false);
		GUI.Label(new Rect(rect.x + 14f, rect.y + 12f, 240f, 24f), "Corner Watermark", cardTitleStyle);
		if (DrawTextButton(new Rect(rect.xMax - 130f, rect.y + 10f, 116f, 28f), config.ShowWatermark ? "On" : "Off", iconBoxTexture, smallMutedStyle))
		{
			config.ShowWatermark = !config.ShowWatermark;
			config.Save();
		}
	}

	private void UpdateMouseOverMenu()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Mouse current = Mouse.current;
		if (current == null || !guiVisible || roIXKv.DeskMode)
		{
			MouseOverMenu = false;
			return;
		}
		Vector2 val = ((InputControl<Vector2>)(object)((UnityEngine.InputSystem.Pointer)current).position).ReadValue();
		Rect val2 = ScaledWindow();
		MouseOverMenu = val2.Contains(new Vector2(val.x, (float)Screen.height - val.y));
	}

	internal static bool IsBindableKey(int key)
	{
		return Array.IndexOf(BindableKeys, key) >= 0;
	}

	private static bool IsKeyDown(int key)
	{
		if (key != 0)
		{
			return (GetAsyncKeyState(key) & 0x8000) != 0;
		}
		return false;
	}

	private void BeginKeybind(bool menu)
	{
		customKeybind = null;
		bindingMenuKey = menu;
		listeningForKey = true;
		keybindMessage = "";
		heldBeforeCapture.Clear();
		int[] shootBindableKeys = ShootBindableKeys;
		foreach (int num in shootBindableKeys)
		{
			if (IsKeyDown(num))
			{
				heldBeforeCapture.Add(num);
			}
		}
		GUI.FocusControl((string)null);
	}

	private void CancelKeybind()
	{
		customKeybind = null;
		keyWasDown = IsKeyDown(config.MenuKey);
		foreach (ModuleInfo module in modules)
		{
			module.Held = IsKeyDown(module.Keybind);
		}
		listeningForKey = false;
		bindingMenuKey = false;
		keybindMessage = "";
		heldBeforeCapture.Clear();
	}

	private void DrawMenuSettings()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		GUILayout.Label("Settings", titleStyle, (Il2CppReferenceArray<GUILayoutOption>)null);
		GUILayout.Space(12f);
		DrawSettingsTabs();
		menuSettingsScroll = GUILayout.BeginScrollView(menuSettingsScroll, (Il2CppReferenceArray<GUILayoutOption>)null);
		if (settingsPage == "Notifications")
		{
			DrawNotificationSettings();
		}
		else if (settingsPage == "VR")
		{
			DrawVrSettings();
		}
		else if (settingsPage == "GUI" && ModuleManager.IsVip)
		{
			DrawGuiSettings();
		}
		else
		{
			DrawGeneralSettings();
		}
		GUILayout.EndScrollView();
	}

	private void DrawGeneralSettings()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		GHRyge.MenuScale = StepCard("Menu Scale", GHRyge.MenuScale, 0.1f, 0.1f, 5f, "{0:0.0}x");
		Rect reloadRect = GUILayoutUtility.GetRect(10f, 48f, new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		DrawCardBackground(reloadRect, cardTexture, alwaysOn: false);
		GUI.Label(new Rect(reloadRect.x + 14f, reloadRect.y + 10f, 220f, 24f), "Reload Menu", cardTitleStyle);
		bool loaderBusy = false;
		string reloadLabel = "Download & Reload";
		try
		{
			var loaderType = System.Type.GetType("HexLoader.HexLoaderMod, HexLoader");
			if (loaderType != null)
			{
				var downloading = loaderType.GetProperty("IsDownloading", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
				if (downloading != null)
					loaderBusy = (bool)downloading.GetValue(null);
			}
		}
		catch { }
		if (loaderBusy) reloadLabel = "Downloading...";
		if (DrawTextButton(new Rect(reloadRect.xMax - 160f, reloadRect.y + 10f, 140f, 28f),
			reloadLabel, iconBoxTexture, smallMutedStyle) && !loaderBusy)
		{
			try
			{
				var loaderType = System.Type.GetType("HexLoader.HexLoaderMod, HexLoader");
				loaderType?.GetMethod("RequestReload", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)?.Invoke(null, null);
			}
			catch { }
		}
		Rect rect = GUILayoutUtility.GetRect(10f, 48f, new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		DrawCardBackground(rect, cardTexture, alwaysOn: false);
		GUI.Label(new Rect(rect.x + 14f, rect.y + 10f, 220f, 24f), "Menu Toggle Key", cardTitleStyle);
		MainGUI mainGUI = this;
		Rect rect2 = new Rect(rect.xMax - 204f, rect.y + 10f, 112f, 28f);
		string label;
		if (!listeningForKey || !bindingMenuKey)
		{
			label = VkName(config.MenuKey);
		}
		else
		{
			label = ((keybindMessage.Length > 0) ? "Key in use" : "Press key…");
		}
		if (mainGUI.DrawTextButton(rect2, label, iconBoxTexture, smallMutedStyle))
		{
			BeginKeybind(menu: true);
		}
		if (DrawTextButton(new Rect(rect.xMax - 80f, rect.y + 10f, 66f, 28f), "Reset", iconBoxTexture, smallMutedStyle))
		{
			CancelKeybind();
			config.MenuKey = 162;
			foreach (ModuleInfo module in modules)
			{
				if (module.Keybind == config.MenuKey)
				{
					module.Keybind = 0;
				}
			}
			keyWasDown = IsKeyDown(config.MenuKey);
			config.Save();
		}
		GUILayout.Space(12f);
		Rect rect3 = GUILayoutUtility.GetRect(10f, 60f, new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		DrawCardBackground(rect3, cardTexture, alwaysOn: false);
		GUI.Label(new Rect(rect3.x + 14f, rect3.y + 18f, 140f, 24f), "Menu Theme", cardTitleStyle);
		float num = rect3.xMax - 320f;
		if (DrawTextButton(new Rect(num, rect3.y + 14f, 32f, 32f), "‹", iconBoxTexture, cardTitleStyle))
		{
			CycleTheme(-1);
		}
		GUI.Label(new Rect(num + 40f, rect3.y + 14f, 228f, 32f), config.MenuTheme, smallMutedStyle);
		if (DrawTextButton(new Rect(num + 276f, rect3.y + 14f, 32f, 32f), "›", iconBoxTexture, cardTitleStyle))
		{
			CycleTheme(1);
		}
		GUILayout.Space(18f);
		DrawTutorialReplayCard();
		DrawIntroCard();
		DrawWatermarkCard();
		GUILayout.Space(10f);
		GHRyge.ShiftFavorite = SwitchCard("Shift-Click to Favorite", GHRyge.ShiftFavorite);
		SaveIfChanged();
		Rect rect4 = GUILayoutUtility.GetRect(10f, 36f, new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		float num2 = (rect4.width - 12f) / 2f;
		if (DrawTextButton(new Rect(rect4.x, rect4.y, num2, 36f), "Reset All Keybinds", cardTexture, labelStyle))
		{
			CancelKeybind();
			pendingReset = ResetRequest.Keybinds;
		}
		if (DrawTextButton(new Rect(rect4.x + num2 + 12f, rect4.y, num2, 36f), "Reset All Config", cardTexture, labelStyle))
		{
			CancelKeybind();
			pendingReset = ResetRequest.AllConfig;
		}
		if (pendingReset != ResetRequest.None)
		{
			GUILayout.Space(12f);
			Rect rect5 = GUILayoutUtility.GetRect(10f, 90f, new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
			DrawCardBackground(rect5, cardTexture, alwaysOn: false);
			string text = ((pendingReset == ResetRequest.AllConfig) ? "Reset all config and turn off active mods?" : "Reset all keybinds to their defaults?");
			GUI.Label(new Rect(rect5.x + 14f, rect5.y + 8f, rect5.width - 28f, 28f), text, labelStyle);
			if (DrawTextButton(new Rect(rect5.x + 14f, rect5.y + 45f, 100f, 30f), "Confirm", cardActiveTexture, labelStyle))
			{
				ResetConfiguration(pendingReset == ResetRequest.AllConfig);
			}
			if (DrawTextButton(new Rect(rect5.x + 126f, rect5.y + 45f, 90f, 30f), "Cancel", iconBoxTexture, labelStyle))
			{
				pendingReset = ResetRequest.None;
			}
		}
		if (!ModuleManager.IsVip)
		{
			GUILayout.Space(12f);
			LockedCard("Custom Theme");
			LockedCard("VIP GUI Beta");
		}
	}

	private void ResetConfiguration(bool all)
	{
		CancelKeybind();
		if (all)
		{
			manager.DisableAll();
			config.PlayerToggles.Clear();
			config.PlayerSettings.Clear();
			config.ModuleSettings.Clear();
			config.MenuTheme = "Classic";
			GHRyge.VipGuiBeta = false;
			GHRyge.BetaLayout.Reset();
			GHRyge.ClassicLayout.Reset();
		}
		config.MenuKey = 162;
		foreach (ModuleInfo module in modules)
		{
			module.Keybind = module.DefaultKeybind;
			module.Held = IsKeyDown(module.Keybind);
			if (all)
			{
				module.Value = 0f;
			}
		}
		foreach (var settingReset in settingResets)
		{
			if (all || settingReset.IsKeybind)
			{
				settingReset.Reset();
			}
		}
		MB68Hv.YLEQoS();
		keyWasDown = IsKeyDown(config.MenuKey);
		pendingReset = ResetRequest.None;
		config.Save();
	}

	private void CycleTheme(int direction)
	{
		CancelKeybind();
		int num = System.Math.Max(0, Array.FindIndex(Themes, ((string Name, Color Accent, Color Secondary, ThemeEffect Effect) theme) => theme.Name == config.MenuTheme));
		do
		{
			num = (num + direction + Themes.Length) % Themes.Length;
		}
		while (Themes[num].Name == "VIP Custom" && !ModuleManager.IsVip);
		config.MenuTheme = Themes[num].Name;
		config.Save();
	}

	private static Color Hex(uint value)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		return new Color((float)((value >> 16) & 0xFF) / 255f, (float)((value >> 8) & 0xFF) / 255f, (float)(value & 0xFF) / 255f, 1f);
	}

	private static Color Mix(Color a, Color b, float t)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		return new Color(a.r + (b.r - a.r) * t, a.g + (b.g - a.g) * t, a.b + (b.b - a.b) * t, a.a + (b.a - a.a) * t);
	}

	private static void GetThemeColors(int index, float time, out Color first, out Color second)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		(string, Color, Color, ThemeEffect) tuple = Themes[index];
		if (tuple.Item1 == "VIP Custom")
		{
			first = Hsv(GHRyge.CustomAccent);
			second = ((CustomEffects[GHRyge.CustomThemeStyle] == ThemeEffect.Solid) ? first : Hsv(GHRyge.CustomSecond));
		}
		else if (tuple.Item1 == "RGB" || tuple.Item1 == "Pastel RGB")
		{
			float num = time * 0.015f % 1f;
			float num2 = ((tuple.Item1 == "RGB") ? 0.95f : 0.45f);
			first = Color.HSVToRGB(num, num2, 1f);
			second = Color.HSVToRGB((num + 0.35f) % 1f, num2, 1f);
		}
		else
		{
			first = tuple.Item2;
			second = tuple.Item3;
		}
	}

	private void UpdateTheme()
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		string wanted = ((config.MenuTheme == "VIP Custom" && !ModuleManager.IsVip) ? Themes[0].Name : config.MenuTheme);
		if (appliedTheme != wanted)
		{
			activeTheme = Array.FindIndex(Themes, ((string Name, Color Accent, Color Secondary, ThemeEffect Effect) UMQqj6) => UMQqj6.Name == wanted);
			if (activeTheme < 0)
			{
				activeTheme = 0;
				config.MenuTheme = Themes[0].Name;
			}
			appliedTheme = Themes[activeTheme].Name;
			themeFrame = -1;
		}
		if (themeFrame != Time.frameCount)
		{
			themeFrame = Time.frameCount;
			GetThemeColors(activeTheme, Time.unscaledTime, out ColorAccent, out secondaryAccent);
			ApplySurfaces(ColorAccent, secondaryAccent);
			if (CurrentEffect == ThemeEffect.Classic)
			{
				ColorBackgroundTop = new Color(0.11f, 0.085f, 0.22f, 1f);
				ColorBackgroundBottom = new Color(0.047f, 0.04f, 0.1f, 1f);
				ColorSidebar = new Color(0.065f, 0.055f, 0.13f, 1f);
				ColorCard = new Color(0.155f, 0.125f, 0.29f, 1f);
				ColorCardActive = new Color(0.37f, 0.27f, 0.82f, 1f);
				ColorAccent = new Color(0.57f, 0.45f, 0.99f, 1f);
				ColorBorder = new Color(0.57f, 0.45f, 0.99f, 0.42f);
				ColorIconBox = new Color(0.27f, 0.2f, 0.48f, 1f);
			}
			gradientPosition = Time.unscaledTime * 0.035f % 1f * 24f;
			ThemeAccent = ColorAccent;
			ThemeCard = ColorCard;
			ThemeActive = ColorCardActive;
			ThemePanel = ColorBackgroundTop;
		}
	}

	private void ApplySurfaces(Color accent, Color second)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		(Color, Color, Color, Color, Color, Color, Color, Color, Color) tuple = Surfaces(accent, second);
		ColorBackgroundTop = tuple.Item1;
		ColorBackgroundBottom = tuple.Item2;
		ColorSidebar = tuple.Item3;
		ColorCard = tuple.Item4;
		ColorCardActive = tuple.Item5;
		ColorIconBox = tuple.Item6;
		cardSecondary = tuple.Item7;
		ColorAccent = tuple.Item8;
		secondaryAccent = tuple.Item9;
		ColorBorder = new Color(ColorAccent.r, ColorAccent.g, ColorAccent.b, 0.45f);
	}

	private static (Color Top, Color Bottom, Color Sidebar, Color Card, Color Active, Color Icon, Color CardSecond, Color Accent, Color Second) Surfaces(Color accent, Color second)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		ToHsv(accent, out var hue, out var saturation, out var value);
		ToHsv(second, out var hue2, out var saturation2, out value);
		float t = Mathf.Clamp01(saturation / 0.55f);
		float t2 = Mathf.Clamp01(saturation2 / 0.55f);
		return (Top: Make(hue, t, 0.6f, 0.21f), Bottom: Make(hue2, t2, 0.6f, 0.1f), Sidebar: Make(hue, t, 0.58f, 0.13f), Card: Make(hue, t, 0.56f, 0.29f), Active: Make(hue, t, 0.66f, 0.78f), Icon: Make(hue, t, 0.56f, 0.45f), CardSecond: Make(hue2, t2, 0.56f, 0.34f), Accent: Make(hue, t, 0.55f, 0.99f), Second: Make(hue2, t2, 0.55f, 0.99f));
		static Color Make(float h, float num, float s, float v)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			return Color.HSVToRGB(h, s * num, v);
		}
	}

	private static Color HueMix(Color a, Color b, float t)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		ToHsv(a, out var hue, out var saturation, out var value);
		ToHsv(b, out var hue2, out var saturation2, out var value2);
		if (saturation < 0.05f)
		{
			hue = hue2;
		}
		if (saturation2 < 0.05f)
		{
			hue2 = hue;
		}
		float num = hue2 - hue;
		if (num > 0.5f)
		{
			num--;
		}
		if (num < -0.5f)
		{
			num++;
		}
		float num2 = hue + num * t;
		Color result = Color.HSVToRGB(num2 - Mathf.Floor(num2), saturation + (saturation2 - saturation) * t, value + (value2 - value) * t);
		result.a = a.a + (b.a - a.a) * t;
		return result;
	}

	private static void ToHsv(Color color, out float hue, out float saturation, out float value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Max(color.r, Mathf.Max(color.g, color.b));
		float num2 = Mathf.Min(color.r, Mathf.Min(color.g, color.b));
		float num3 = num - num2;
		value = num;
		saturation = ((num <= 0f) ? 0f : (num3 / num));
		if (num3 <= 0f)
		{
			hue = 0f;
			return;
		}
		if (num == color.r)
		{
			hue = (color.g - color.b) / num3 % 6f;
		}
		else if (num == color.g)
		{
			hue = (color.b - color.r) / num3 + 2f;
		}
		else
		{
			hue = (color.r - color.g) / num3 + 4f;
		}
		hue /= 6f;
		if (hue < 0f)
		{
			hue++;
		}
	}

	private void DrawAccentTexture(Rect rect, Texture2D texture)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Color color = GUI.color;
		GUI.color = color * ColorAccent;
		GUI.DrawTexture(rect, (Texture)(UnityEngine.Object)texture);
		GUI.color = color;
	}

	private Color SurfaceColor(Texture2D texture)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentEffect == ThemeEffect.Classic)
		{
			if (texture == toggleOnTexture)
			{
				return new Color(0.19f, 0.42f, 0.34f, 1f);
			}
			if (texture == toggleOffTexture)
			{
				return new Color(0.28f, 0.28f, 0.38f, 1f);
			}
		}
		if (texture == panelBorderTexture)
		{
			return new Color(ColorBorder.r, ColorBorder.g, ColorBorder.b, 0.6f);
		}
		if (texture == searchBarTexture)
		{
			return ColorCard;
		}
		if (texture == panelTexture || texture == popupTexture)
		{
			return ColorBackgroundTop;
		}
		if (texture == sidebarTexture)
		{
			return ColorSidebar;
		}
		if (texture == cardTexture)
		{
			return ColorCard;
		}
		if (texture == cardActiveTexture || texture == toggleOnTexture)
		{
			return ColorCardActive;
		}
		if (texture == toggleOffTexture)
		{
			return Mix(Hex(3422793u), secondaryAccent, 0.15f);
		}
		if (texture == sliderFillTexture)
		{
			return ColorAccent;
		}
		if (texture == switchThumbTexture)
		{
			return Hex(15790330u);
		}
		return ColorIconBox;
	}

	internal static string KeyName(int key)
	{
		return VkName(key);
	}

	internal static string NextTheme(string current, int direction)
	{
		int num = System.Math.Max(0, Array.FindIndex(Themes, ((string Name, Color Accent, Color Secondary, ThemeEffect Effect) L84VbM) => L84VbM.Name == current));
		do
		{
			num = (num + direction + Themes.Length) % Themes.Length;
		}
		while (Themes[num].Name == "VIP Custom" && !ModuleManager.IsVip);
		return Themes[num].Name;
	}

	internal static int CurrentPreset()
	{
		for (int i = 0; i < ThemePresets.Length; i++)
		{
			if (Same(ThemePresets[i].First, GHRyge.CustomAccent) && Same(ThemePresets[i].Second, GHRyge.CustomSecond))
			{
				return i;
			}
		}
		return -1;
	}

	internal static void ApplyPreset(int index)
	{
		(int[] First, int[] Second) tuple = ThemePresets[(index % ThemePresets.Length + ThemePresets.Length) % ThemePresets.Length];
		tuple.First.CopyTo(GHRyge.CustomAccent, 0);
		tuple.Second.CopyTo(GHRyge.CustomSecond, 0);
	}

	internal static void ResetCustomColors()
	{
		DefaultAccent.CopyTo(GHRyge.CustomAccent, 0);
		DefaultSecond.CopyTo(GHRyge.CustomSecond, 0);
		GHRyge.CustomThemeStyle = 1;
	}

	private float GridCardWidth(out int columns)
	{
		float num = windowRect.width - 236f - 12f;
		columns = Mathf.Max(1, Mathf.FloorToInt((num + 12f) / 200f));
		return (num - (float)(columns - 1) * 12f) / (float)columns;
	}

	private void BuildTextures()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		panelBorderTexture = CreateRoundedTexture(128, 128, 9f, Color.white);
		panelTexture = CreateRoundedTexture(128, 128, 8f, Color.white);
		sidebarTexture = CreateRoundedTexture(16, 16, 0f, Color.white);
		cardTexture = CreateRoundedTexture(96, 48, 7f, Color.white);
		cardActiveTexture = CreateRoundedTexture(96, 48, 7f, Color.white);
		iconBoxTexture = CreateRoundedTexture(32, 32, 6f, Color.white);
		searchBarTexture = CreateRoundedTexture(128, 32, 8f, Color.white);
		toggleOnTexture = CreateRoundedTexture(64, 32, 9f, Color.white);
		toggleOffTexture = CreateRoundedTexture(64, 32, 9f, Color.white);
		switchThumbTexture = CreateRoundedTexture(16, 16, 8f, Color.white);
		mountainLogoTexture = Logo;
		DownloadLogoAsync();
		logoGlowTexture = CreateGlowTexture(32, Color.white, 0.5f);
		gearIconTexture = CreateGearTexture(24, Color.white);
		sliderTrackTexture = CreateRoundedTexture(64, 16, 3f, Color.white);
		sliderFillTexture = CreateRoundedTexture(64, 16, 3f, Color.white);
		popupTexture = CreateRoundedTexture(128, 128, 8f, Color.white);
		Color topLeft = new Color(1f, 1f, 1f, 0f);
		classicGradientTexture = CreateRoundedGradientTexture(128, 128, 8f, topLeft, Color.white);
		texturesReady = true;
	}

	private void BuildFontStyles()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected Obj, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected Obj, but got Unknown
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected Obj, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected Obj, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected Obj, but got Unknown
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected Obj, but got Unknown
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected Obj, but got Unknown
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Expected Obj, but got Unknown
		//IL_0207: Expected Obj, but got Unknown
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Expected Obj, but got Unknown
		//IL_0291: Expected Obj, but got Unknown
		labelStyle = new GUIStyle(GUI.skin.label)
		{
			fontSize = 13,
			alignment = (TextAnchor)3,
			wordWrap = false,
			clipping = (TextClipping)1
		};
		labelStyle.normal.textColor = ColorText;
		mutedLabelStyle = new GUIStyle(labelStyle)
		{
			fontSize = 12
		};
		mutedLabelStyle.normal.textColor = ColorTextMuted;
		smallMutedStyle = new GUIStyle(mutedLabelStyle)
		{
			fontSize = 11,
			alignment = (TextAnchor)4
		};
		toggleStateStyle = new GUIStyle(smallMutedStyle)
		{
			fontSize = 10,
			fontStyle = (FontStyle)1,
			alignment = (TextAnchor)4
		};
		toggleStateStyle.normal.textColor = ColorText;
		titleStyle = new GUIStyle(labelStyle)
		{
			fontSize = 20,
			fontStyle = (FontStyle)1
		};
		titleStyle.normal.textColor = ColorText;
		cardTitleStyle = new GUIStyle(labelStyle)
		{
			fontSize = 14,
			wordWrap = true,
			fontStyle = (FontStyle)1
		};
		moduleTitleStyle = new GUIStyle(cardTitleStyle)
		{
			padding = new RectOffset(0, 0, 0, 0),
			contentOffset = Vector2.zero
		};
		navLabelStyle = new GUIStyle(labelStyle)
		{
			fontSize = 13,
			alignment = (TextAnchor)3
		};
		navLabelStyle.normal.textColor = ColorTextMuted;
		smallLeftStyle = new GUIStyle(smallMutedStyle)
		{
			alignment = (TextAnchor)3
		};
		navLabelActiveStyle = new GUIStyle(navLabelStyle)
		{
			fontStyle = (FontStyle)1
		};
		navLabelActiveStyle.normal.textColor = ColorText;
		searchFieldStyle = new GUIStyle(GUI.skin.textField)
		{
			fontSize = 13,
			alignment = (TextAnchor)3,
			padding = new RectOffset(12, 32, 0, 0)
		};
		searchFieldStyle.normal.textColor = ColorText;
		searchFieldStyle.normal.background = null;
		searchFieldStyle.focused.background = null;
		searchFieldStyle.hover.background = null;
		searchFieldStyle.active.background = null;
		searchPlaceholderStyle = new GUIStyle(mutedLabelStyle)
		{
			fontSize = 12,
			alignment = (TextAnchor)3,
			padding = new RectOffset(12, 32, 0, 0)
		};
		fontsReady = true;
	}

	private Texture2D CreateRoundedTexture(int width, int height, float radius, Color fill)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		return CreateRoundedShape(width, height, radius, delegate
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return fill;
		});
	}

	private Texture2D CreateRoundedGradientTexture(int width, int height, float radius, Color topLeft, Color bottomRight)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return CreateRoundedShape(width, height, radius, (int wgBhyy, int CUSYL6) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			return Mix(topLeft, bottomRight, ((float)wgBhyy / (float)width + (float)CUSYL6 / (float)height) / 2f);
		});
	}

	private Texture2D CreateRoundedShape(int width, int height, float radius, Func<int, int, Color> colorAt)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(width, height, (TextureFormat)4, false)
		{
			hideFlags = (HideFlags)61,
			filterMode = (FilterMode)1,
			wrapMode = (TextureWrapMode)1
		};
		Color32[] array = new Color32[width * height];
		for (int i = 0; i < height; i++)
		{
			for (int j = 0; j < width; j++)
			{
				float num = (float)j + 0.5f;
				float num2 = (float)i + 0.5f;
				float num3 = System.Math.Max(0f, System.Math.Max(radius - num, num - ((float)width - radius)));
				float num4 = System.Math.Max(0f, System.Math.Max(radius - num2, num2 - ((float)height - radius)));
				float num5 = ((radius <= 0f) ? 1f : System.Math.Clamp(radius + 0.5f - (float)System.Math.Sqrt(num3 * num3 + num4 * num4), 0f, 1f));
				Color val2 = colorAt(j, i);
				val2.a *= num5;
				array[i * width + j] = (Color32)(val2);
			}
		}
		val.SetPixels32((Il2CppStructArray<Color32>)(array));
		val.Apply();
		return val;
	}

	private static Texture2D CreateMountainTexture(int width, int height, Color peakColor, Color baseColor, Color snowColor)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		int num = width * 2;
		int num2 = height * 2;
		Texture2D val = new Texture2D(width, height, (TextureFormat)4, false)
		{
			hideFlags = (HideFlags)61,
			filterMode = (FilterMode)1,
			wrapMode = (TextureWrapMode)1
		};
		Vector2 a = new Vector2((float)num * -0.02f, (float)num2);
		Vector2 val2 = new Vector2((float)num * 0.33f, (float)num2 * 0.22f);
		Vector2 c = new Vector2((float)num * 0.64f, (float)num2);
		Vector2 a2 = new Vector2((float)num * 0.14f, (float)num2);
		Vector2 val3 = new Vector2((float)num * 0.7f, (float)num2 * -0.03f);
		Vector2 val4 = new Vector2((float)num * 1.02f, (float)num2);
		Color val5 = Color.Lerp(peakColor, Color.white, 0.55f);
		Color val6 = Color.Lerp(baseColor, Color.black, 0.35f);
		Color val7 = Color.Lerp(baseColor, Color.black, 0.55f);
		float num3 = (float)num * 0.012f;
		Color32[] array = new Color32[width * height];
		for (int i = 0; i < height; i++)
		{
			for (int j = 0; j < width; j++)
			{
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				float num7 = 0f;
				for (int k = 0; k < 2; k++)
				{
					for (int l = 0; l < 2; l++)
					{
						Vector2 val8 = new Vector2((float)(j * 2 + l) + 0.5f, (float)(i * 2 + k) + 0.5f);
						bool flag = PointInTriangle(val8, a, val2, c);
						bool flag2 = PointInTriangle(val8, a2, val3, val4);
						if (flag | flag2)
						{
							num4++;
							Vector2 val9 = (flag2 ? val3 : val2);
							float num8 = (float)num2 - val9.y;
							if (Vector2.Distance(val8, val9) < num8 * 0.24f)
							{
								num5++;
							}
							num7 += ((val8.x < val9.x) ? 0.2f : (-0.16f));
							if ((flag2 ? Mathf.Min(DistanceToSegment(val8, a2, val3), DistanceToSegment(val8, val3, val4)) : DistanceToSegment(val8, a, val2)) < num3)
							{
								num6++;
							}
						}
					}
				}
				int num9 = 4;
				float num10 = (float)num4 / (float)num9;
				if (num10 <= 0f)
				{
					array[(height - 1 - i) * width + j] = new Color32((byte)0, (byte)0, (byte)0, (byte)0);
					continue;
				}
				float num11 = num7 / (float)num9;
				Color val10 = Color.Lerp(baseColor, peakColor, 1f - (float)i / (float)height);
				val10 = Color.Lerp(val10, val5, Mathf.Clamp01(num11));
				val10 = Color.Lerp(val10, val6, Mathf.Clamp01(0f - num11));
				val10 = Color.Lerp(val10, snowColor, (float)num5 / (float)num9);
				val10 = Color.Lerp(val10, val7, (float)num6 / (float)num9 * 0.8f);
				val10.a = num10;
				array[(height - 1 - i) * width + j] = (Color32)(val10);
			}
		}
		val.SetPixels32((Il2CppStructArray<Color32>)(array));
		val.Apply();
		return val;
	}

	private Texture2D CreateGlowTexture(int size, Color color, float maxAlpha)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(size, size, (TextureFormat)4, false)
		{
			hideFlags = (HideFlags)61,
			filterMode = (FilterMode)1,
			wrapMode = (TextureWrapMode)1
		};
		Vector2 val2 = new Vector2((float)size / 2f, (float)size / 2f);
		Color32[] array = new Color32[size * size];
		for (int i = 0; i < size; i++)
		{
			for (int j = 0; j < size; j++)
			{
				float num = Mathf.Clamp01(1f - Vector2.Distance(new Vector2((float)j + 0.5f, (float)i + 0.5f), val2) / ((float)size / 2f));
				Color val3 = color;
				val3.a = num * num * maxAlpha;
				array[i * size + j] = (Color32)(val3);
			}
		}
		val.SetPixels32((Il2CppStructArray<Color32>)(array));
		val.Apply();
		return val;
	}

	private Texture2D CreateGearTexture(int size, Color color)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		int num = size * 2;
		Vector2 val = new Vector2((float)num / 2f, (float)num / 2f);
		float num2 = (float)num * 0.16f;
		float num3 = (float)num * 0.3f;
		float num4 = (float)num * 0.47f;
		Texture2D val2 = new Texture2D(size, size, (TextureFormat)4, false)
		{
			hideFlags = (HideFlags)61,
			filterMode = (FilterMode)1,
			wrapMode = (TextureWrapMode)1
		};
		Color32[] array = new Color32[size * size];
		for (int i = 0; i < size; i++)
		{
			for (int j = 0; j < size; j++)
			{
				int num5 = 0;
				for (int k = 0; k < 2; k++)
				{
					for (int l = 0; l < 2; l++)
					{
						Vector2 val3 = new Vector2((float)(j * 2 + l) + 0.5f, (float)(i * 2 + k) + 0.5f);
						float num6 = Vector2.Distance(val3, val);
						if (num6 < num2)
						{
							continue;
						}
						if (num6 <= num3)
						{
							num5++;
						}
						else if (!(num6 > num4))
						{
							float num7 = Mathf.Atan2(val3.y - val.y, val3.x - val.x) / ((float)System.Math.PI * 2f) * 8f;
							if (num7 - Mathf.Floor(num7) < 0.5f)
							{
								num5++;
							}
						}
					}
				}
				Color val4 = color;
				val4.a = (float)num5 / 4f;
				array[i * size + j] = (Color32)(val4);
			}
		}
		val2.SetPixels32((Il2CppStructArray<Color32>)(array));
		val2.Apply();
		return val2;
	}

	private static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = b - a;
		float sqrMagnitude = val.sqrMagnitude;
		if (sqrMagnitude < 0.0001f)
		{
			return Vector2.Distance(p, a);
		}
		float num = Mathf.Clamp01(Vector2.Dot(p - a, val) / sqrMagnitude);
		return Vector2.Distance(p, a + val * num);
	}

	private static bool PointInTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		float num = Cross(p, a, b);
		float num2 = Cross(p, b, c);
		float num3 = Cross(p, c, a);
		bool flag = num < 0f || num2 < 0f || num3 < 0f;
		bool flag2 = num > 0f || num2 > 0f || num3 > 0f;
		return !(flag & flag2);
	}

	private static float Cross(Vector2 p, Vector2 a, Vector2 b)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		return (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x);
	}

	private static Color Shade(Color color, float brightness)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return new Color(color.r * brightness, color.g * brightness, color.b * brightness, 1f);
	}

	private void DrawThemeGradient(Rect rect, bool card, Color color)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		ThemeEffect currentEffect = CurrentEffect;
		switch (currentEffect)
		{
		case ThemeEffect.Solid:
			return;
		case ThemeEffect.Classic:
			if (!card)
			{
				DrawSurfaceLayer(rect, classicGradientTexture, color);
			}
			return;
		}
		color = HueMix(card ? ColorCard : ColorBackgroundTop, color, card ? 0.35f : 0.45f);
		(ThemeEffect, bool) key = (currentEffect, card);
		if (!gradientCache.TryGetValue(key, out Texture2D[] value))
		{
			value = CreateGradientFrames(key.Item1, card);
			gradientCache.Add(key, value);
		}
		int num = (int)gradientPosition;
		float num2 = gradientPosition - (float)num;
		Color tint = color;
		Color tint2 = color;
		tint.a *= 1f - num2;
		tint2.a *= num2;
		DrawSurfaceLayer(rect, value[num], tint);
		if (num2 > 0.001f)
		{
			DrawSurfaceLayer(rect, value[(num + 1) % 24], tint2);
		}
	}

	private static Texture2D[] CreateGradientFrames(ThemeEffect effect, bool card)
	{
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Expected Obj, but got Unknown
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		int num = (card ? 32 : 64);
		float num2 = (card ? 7f : 8f);
		Texture2D[] array = new Texture2D[24];
		Color32[] array2 = new Color32[64 * num];
		for (int i = 0; i < array.Length; i++)
		{
			double num3 = (double)i * System.Math.PI * 2.0 / (double)array.Length;
			for (int j = 0; j < num; j++)
			{
				for (int k = 0; k < 64; k++)
				{
					double num4 = ((double)k + 0.5) / 64.0;
					double num5 = ((double)j + 0.5) / (double)num;
					double num6 = effect switch
					{
						ThemeEffect.Lava => System.Math.Sin(num4 * 10.0 + System.Math.Sin(num5 * 8.0 + num3) * 2.0 - num3) * System.Math.Cos(num5 * 6.0 - num3), 
						ThemeEffect.Water => System.Math.Sin(num5 * 15.0 + System.Math.Sin(num4 * 9.0 + num3) * 1.4 - num3), 
						ThemeEffect.Aurora => System.Math.Sin(num4 * 8.0 + System.Math.Sin(num5 * 5.0 + num3) * 2.0 + num3), 
						ThemeEffect.Prism => System.Math.Sin((num4 + num5) * 15.0 - num3), 
						_ => System.Math.Sin((num4 + num5 * 0.6) * System.Math.PI * 2.0 - num3), 
					};
					float num7 = (float)k + 0.5f;
					float num8 = (float)j + 0.5f;
					float num9 = System.Math.Max(0f, System.Math.Max(num2 - num7, num7 - (64f - num2)));
					float num10 = System.Math.Max(0f, System.Math.Max(num2 - num8, num8 - ((float)num - num2)));
					double num11 = System.Math.Clamp((double)num2 + 0.5 - System.Math.Sqrt(num9 * num9 + num10 * num10), 0.0, 1.0);
					byte a = (byte)((0.15 + (num6 + 1.0) * 0.425) * num11 * 255.0);
					array2[j * 64 + k] = new Color32
					{
						r = byte.MaxValue,
						g = byte.MaxValue,
						b = byte.MaxValue,
						a = a
					};
				}
			}
			Texture2D val = new Texture2D(64, num, (TextureFormat)4, false)
			{
				hideFlags = (HideFlags)61,
				filterMode = (FilterMode)1,
				wrapMode = (TextureWrapMode)1
			};
			val.SetPixels32((Il2CppStructArray<Color32>)(array2));
			val.Apply(false, true);
			array[i] = val;
		}
		return array;
	}

	private (string Title, string Body, TutorialTarget Target)[] TutorialSteps()
	{
		string text = "<b><color=#B7A8FF>" + VkName(config.MenuKey) + "</color></b>";
		return new (string, string, TutorialTarget)[8]
		{
			("Welcome to Hex", "<b>Hex</b> is a mod menu for <i>Among Us 3D</i> that works in <b>3D</b> and <b>VR</b>. This tour walks through the real menu, and you can <b>click whatever is highlighted</b> to try it.", TutorialTarget.Window),
			("Open and close", "Press " + text + " at any time to show or hide the menu. The current key is always shown in the <b>bottom left</b> corner, so you never have to remember it.", TutorialTarget.Window),
			("Move between pages", "The <b>tabs</b> on the left switch pages. <b>Client</b> and <b>Game</b> hold the everyday features, <b>Overpowered</b> is the heavy stuff, and <b>Visuals</b> changes how things look. Click one to try it.", TutorialTarget.Sidebar),
			("Find anything fast", "Type in the <b>search box</b> to filter the page you are on by name. If you know what a feature is called, this is the fastest way to it.", TutorialTarget.Search),
			("Use a feature", "Every card is a <b>toggle</b> or a <b>button</b>. Click a toggle to switch it <i>on</i> and it lights up. Click a button to run it once. The <b>gear</b> opens settings and a keybind. Try one now.", TutorialTarget.Content),
			("Target a player", "Open the <b>Players</b> tab to act on someone in your lobby. Click a player to select them, then pick an action. It stays empty until you are in a game.", TutorialTarget.Players),
			("Works in VR", "In <b>VR</b>, Hex has its own <b>in-game menu</b> that opens in front of you. Every feature works the same as on desktop, and <b>keybinds</b> carry over.", TutorialTarget.Window),
			("You're all set", "That's everything. Replay this any time from the <b>Tutorial</b> card in <b>Settings</b>. <color=#B7A8FF><b>Have fun.</b></color>", TutorialTarget.Window)
		};
	}

	internal void ShowTutorial()
	{
		tutorialPage = 0;
		tutorialOpen = true;
		openedAt = Time.unscaledTime;
		tutorialShownAt = Time.unscaledTime;
		tutorialPageStart = Time.unscaledTime;
		spotlightReady = false;
		if (pages.ContainsKey("Client"))
		{
			CurrentPage = "Client";
		}
	}

	internal void StartOpenAnimation()
	{
		openedAt = Time.unscaledTime;
	}

	private float OpenProgress()
	{
		return Ease(Mathf.Clamp01((Time.unscaledTime - openedAt) / 0.28f));
	}

	private static float Ease(float p)
	{
		return 1f - Mathf.Pow(1f - p, 3f);
	}

	private static Texture2D SolidTexture(Color color)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		Texture2D val = new Texture2D(1, 1);
		val.SetPixel(0, 0, color);
		val.Apply();
		((UnityEngine.Object)val).hideFlags = (HideFlags)61;
		return val;
	}

	private static int VisibleLength(string text)
	{
		int num = 0;
		bool flag = false;
		foreach (char c in text)
		{
			if (c == '<')
			{
				flag = true;
			}
			else if (flag)
			{
				if (c == '>')
				{
					flag = false;
				}
			}
			else
			{
				num++;
			}
		}
		return num;
	}

	private static string RevealRich(string text, int visible)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		bool flag = false;
		foreach (char c in text)
		{
			if (flag)
			{
				stringBuilder.Append(c);
				if (c == '>')
				{
					flag = false;
				}
				continue;
			}
			if (c == '<')
			{
				flag = true;
				stringBuilder.Append(c);
				continue;
			}
			if (num >= visible)
			{
				break;
			}
			stringBuilder.Append(c);
			num++;
		}
		return stringBuilder.ToString();
	}

	private static string HexByte(float channel)
	{
		return Mathf.Clamp(Mathf.RoundToInt(channel * 255f), 0, 255).ToString("X2");
	}

	private static string ShimmerTitle(string text, float time)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < text.Length; i++)
		{
			float num = 0.5f + 0.5f * Mathf.Sin(time * 2.5f - (float)i * 0.3f);
			float channel = Mathf.Lerp(TutorialAccent.r, TutorialAccentLight.r, num);
			float channel2 = Mathf.Lerp(TutorialAccent.g, TutorialAccentLight.g, num);
			float channel3 = Mathf.Lerp(TutorialAccent.b, TutorialAccentLight.b, num);
			stringBuilder.Append("<color=#").Append(HexByte(channel)).Append(HexByte(channel2))
				.Append(HexByte(channel3))
				.Append(">")
				.Append(text[i])
				.Append("</color>");
		}
		return stringBuilder.ToString();
	}

	private Rect TargetRect(TutorialTarget target)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		Rect result = windowRect;
		switch (target)
		{
		case TutorialTarget.Sidebar:
		{
			bool flag = false;
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			foreach (KeyValuePair<string, Rect> navRect in navRects)
			{
				if (!(navRect.Key == "Settings") && !(navRect.Key == "Enabled") && !(navRect.Key == "Favorites"))
				{
					Rect value2 = navRect.Value;
					if (!flag)
					{
						num = value2.y;
						num2 = value2.yMax;
						num3 = value2.x;
						num4 = value2.xMax;
						flag = true;
					}
					else
					{
						num = Mathf.Min(num, value2.y);
						num2 = Mathf.Max(num2, value2.yMax);
						num3 = Mathf.Min(num3, value2.x);
						num4 = Mathf.Max(num4, value2.xMax);
					}
				}
			}
			if (!flag)
			{
				return new Rect(result.x, result.y, 176f, result.height);
			}
			return new Rect(result.x + num3, result.y + num, num4 - num3, num2 - num);
		}
		case TutorialTarget.Players:
		{
			if (!navRects.TryGetValue("Players", out var value))
			{
				return TargetRect(TutorialTarget.Sidebar);
			}
			return new Rect(result.x + value.x, result.y + value.y, value.width, value.height);
		}
		case TutorialTarget.Search:
			if (!(lastSearchRect.width > 0f))
			{
				return new Rect(result.xMax - 262f, result.y + 18f, 240f, 32f);
			}
			return lastSearchRect;
		case TutorialTarget.Content:
			return new Rect(result.x + 196f, result.y + 18f, result.width - 218f, result.height - 36f);
		default:
			return result;
		}
	}

	private Rect CurrentTutorialTarget()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		(string, string, TutorialTarget)[] array = TutorialSteps();
		Rect val = TargetRect(array[Mathf.Clamp(tutorialPage, 0, array.Length - 1)].Item3);
		return new Rect(val.x - 3f, val.y - 3f, val.width + 6f, val.height + 6f);
	}

	private Rect TutorialCardRect()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		int width = Screen.width;
		int height = Screen.height;
		float num = Mathf.Clamp(windowRect.center.x - 230f, 12f, (float)width - 460f - 12f);
		float num2 = windowRect.yMax + 22f;
		if (num2 + 196f > (float)height - 12f)
		{
			num2 = windowRect.y - 196f - 22f;
		}
		num2 = Mathf.Clamp(num2, 12f, (float)height - 196f - 12f);
		return new Rect(num, num2, 460f, 196f);
	}

	private void DrawTutorialOverlay()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected Obj, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected Obj, but got Unknown
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0712: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0842: Unknown result type (might be due to invalid IL or missing references)
		//IL_0794: Unknown result type (might be due to invalid IL or missing references)
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0930: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0953: Unknown result type (might be due to invalid IL or missing references)
		if (tutorialDimTexture == null)
		{
			tutorialDimTexture = SolidTexture(new Color(0.02f, 0.02f, 0.05f, 0.74f));
		}
		if (tutorialGlowTexture == null)
		{
			tutorialGlowTexture = SolidTexture(TutorialAccentLight);
		}
		if (tutorialCardTexture == null)
		{
			tutorialCardTexture = SolidTexture(new Color(0.09f, 0.085f, 0.13f, 1f));
		}
		if (tutorialTitleStyle == null)
		{
			GUIStyle val = new GUIStyle(GUI.skin.label)
			{
				richText = true,
				fontSize = 21,
				fontStyle = (FontStyle)1,
				alignment = (TextAnchor)0
			};
			val.normal.textColor = Color.white;
			tutorialTitleStyle = val;
		}
		if (tutorialBodyStyle == null)
		{
			GUIStyle val2 = new GUIStyle(GUI.skin.label)
			{
				richText = true,
				wordWrap = true,
				alignment = (TextAnchor)0,
				fontSize = 14
			};
			val2.normal.textColor = new Color(0.82f, 0.8f, 0.9f);
			tutorialBodyStyle = val2;
		}
		if (tutorialStepStyle == null)
		{
			GUIStyle val3 = new GUIStyle(GUI.skin.label)
			{
				fontSize = 11,
				fontStyle = (FontStyle)1,
				alignment = (TextAnchor)0
			};
			val3.normal.textColor = TutorialAccentLight;
			tutorialStepStyle = val3;
		}
		if (OpenProgress() < 1f)
		{
			return;
		}
		(string, string, TutorialTarget)[] array = TutorialSteps();
		if (tutorialPage >= array.Length)
		{
			tutorialPage = array.Length - 1;
		}
		(string, string, TutorialTarget) tuple = array[tutorialPage];
		float unscaledTime = Time.unscaledTime;
		float num = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
		float num2 = unscaledTime - tutorialPageStart;
		float num3 = Ease(Mathf.Clamp01((unscaledTime - tutorialShownAt) / 0.35f));
		Rect val4 = TargetRect(tuple.Item3);
		val4 = new Rect(val4.x - 3f, val4.y - 3f, val4.width + 6f, val4.height + 6f);
		if (!spotlightReady)
		{
			spotlightRect = val4;
			spotlightReady = true;
		}
		else
		{
			float num4 = 1f - Mathf.Pow(0.0008f, num);
			spotlightRect = new Rect(Mathf.Lerp(spotlightRect.x, val4.x, num4), Mathf.Lerp(spotlightRect.y, val4.y, num4), Mathf.Lerp(spotlightRect.width, val4.width, num4), Mathf.Lerp(spotlightRect.height, val4.height, num4));
		}
		Color color = GUI.color;
		int width = Screen.width;
		int height = Screen.height;
		Rect val5 = spotlightRect;
		GUI.color = new Color(1f, 1f, 1f, num3);
		GUI.DrawTexture(new Rect(0f, 0f, (float)width, val5.y), (Texture)(UnityEngine.Object)tutorialDimTexture);
		GUI.DrawTexture(new Rect(0f, val5.yMax, (float)width, (float)height - val5.yMax), (Texture)(UnityEngine.Object)tutorialDimTexture);
		GUI.DrawTexture(new Rect(0f, val5.y, val5.x, val5.height), (Texture)(UnityEngine.Object)tutorialDimTexture);
		GUI.DrawTexture(new Rect(val5.xMax, val5.y, (float)width - val5.xMax, val5.height), (Texture)(UnityEngine.Object)tutorialDimTexture);
		float num5 = 0.5f + 0.5f * Mathf.Sin(unscaledTime * 3.5f);
		GUI.color = new Color(TutorialAccentLight.r, TutorialAccentLight.g, TutorialAccentLight.b, (0.55f + 0.35f * num5) * num3);
		float num6 = 2f;
		GUI.DrawTexture(new Rect(val5.x - num6, val5.y - num6, val5.width + 2f * num6, num6), (Texture)(UnityEngine.Object)tutorialGlowTexture);
		GUI.DrawTexture(new Rect(val5.x - num6, val5.yMax, val5.width + 2f * num6, num6), (Texture)(UnityEngine.Object)tutorialGlowTexture);
		GUI.DrawTexture(new Rect(val5.x - num6, val5.y, num6, val5.height + num6), (Texture)(UnityEngine.Object)tutorialGlowTexture);
		GUI.DrawTexture(new Rect(val5.xMax, val5.y - num6, num6, val5.height + 2f * num6), (Texture)(UnityEngine.Object)tutorialGlowTexture);
		Rect val6 = TutorialCardRect();
		float num7 = (1f - Ease(Mathf.Clamp01(num2 / 0.3f))) * 16f;
		Rect val7 = new Rect(val6.x, val6.y + num7, val6.width, val6.height);
		float num8 = num3 * Ease(Mathf.Clamp01(num2 / 0.3f));
		GUI.color = new Color(1f, 1f, 1f, num8);
		GUI.DrawTexture(new Rect(val7.x - 1f, val7.y - 1f, val7.width + 2f, val7.height + 2f), (Texture)(UnityEngine.Object)tutorialGlowTexture);
		GUI.DrawTexture(val7, (Texture)(UnityEngine.Object)tutorialCardTexture);
		GUI.DrawTexture(new Rect(val7.x, val7.y, val7.width, 3f), (Texture)(UnityEngine.Object)tutorialGlowTexture);
		GUI.Label(new Rect(val7.x + 24f, val7.y + 18f, val7.width - 48f, 16f), "STEP " + (tutorialPage + 1) + " OF " + array.Length, tutorialStepStyle);
		int num9 = Mathf.Min(tuple.Item1.Length, Mathf.FloorToInt(num2 * 26f));
		GUI.Label(new Rect(val7.x + 24f, val7.y + 34f, val7.width - 48f, 30f), ShimmerTitle(tuple.Item1.Substring(0, Mathf.Max(0, num9)), unscaledTime), tutorialTitleStyle);
		int num10 = VisibleLength(tuple.Item2);
		int num11 = Mathf.Min(num10, Mathf.FloorToInt(num2 * 42f));
		bool flag = num11 >= num10;
		GUI.Label(new Rect(val7.x + 24f, val7.y + 68f, val7.width - 48f, 86f), RevealRich(tuple.Item2, num11), tutorialBodyStyle);
		float num12 = val7.yMax - 33f;
		float num13 = val7.center.x - (float)(array.Length - 1) * 14f / 2f;
		for (int i = 0; i < array.Length; i++)
		{
			bool flag2 = i == tutorialPage;
			float num14 = (flag2 ? 8f : 6f);
			GUI.color = (flag2 ? new Color(TutorialAccentLight.r, TutorialAccentLight.g, TutorialAccentLight.b, num8) : new Color(1f, 1f, 1f, 0.25f * num8));
			GUI.DrawTexture(new Rect(Mathf.Round(num13 + (float)i * 14f - num14 / 2f), Mathf.Round(num12 - num14 / 2f), num14, num14), (Texture)(UnityEngine.Object)tutorialGlowTexture);
		}
		GUI.color = new Color(1f, 1f, 1f, num8);
		bool flag3 = tutorialPage == array.Length - 1;
		float num15 = 92f;
		MainGUI mainGUI = this;
		Rect rect = new Rect(val7.xMax - 24f - num15, val7.yMax - 50f, num15, 34f);
		string label;
		if (flag3)
		{
			label = "Done";
		}
		else
		{
			label = (flag ? "Next" : "Skip");
		}
		if (mainGUI.DrawTextButton(rect, label, iconBoxTexture, smallMutedStyle))
		{
			if (!flag)
			{
				tutorialPageStart = unscaledTime - (float)num10 / 42f;
			}
			else if (flag3)
			{
				FinishTutorial();
			}
			else
			{
				GoToPage(tutorialPage + 1);
			}
		}
		if (tutorialPage > 0 && DrawTextButton(new Rect(val7.xMax - 24f - num15 * 2f - 10f, val7.yMax - 50f, num15, 34f), "Back", iconBoxTexture, smallMutedStyle))
		{
			GoToPage(tutorialPage - 1);
		}
		if (DrawTextButton(new Rect(val7.x + 24f, val7.yMax - 50f, 80f, 34f), "Exit", iconBoxTexture, smallMutedStyle))
		{
			FinishTutorial();
		}
		GUI.color = color;
	}

	private void GoToPage(int page)
	{
		tutorialPage = Mathf.Clamp(page, 0, TutorialSteps().Length - 1);
		tutorialPageStart = Time.unscaledTime;
	}

	private void FinishTutorial()
	{
		tutorialOpen = false;
		config.TutorialSeen = true;
		config.Save();
	}

	private void DrawTutorialReplayCard()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		GUILayout.Space(18f);
		Rect rect = GUILayoutUtility.GetRect(10f, 48f, new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		DrawCardBackground(rect, cardTexture, alwaysOn: false);
		GUI.Label(new Rect(rect.x + 14f, rect.y + 12f, 240f, 24f), "Tutorial", cardTitleStyle);
		if (DrawTextButton(new Rect(rect.xMax - 130f, rect.y + 10f, 116f, 28f), "Replay", iconBoxTexture, smallMutedStyle))
		{
			ShowTutorial();
		}
	}

	static MainGUI()
	{
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_060e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Unknown result type (might be due to invalid IL or missing references)
		//IL_065c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_068d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06db: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Unknown result type (might be due to invalid IL or missing references)
		//IL_071f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0729: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Unknown result type (might be due to invalid IL or missing references)
		//IL_0750: Unknown result type (might be due to invalid IL or missing references)
		//IL_0768: Unknown result type (might be due to invalid IL or missing references)
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_078a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0794: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0809: Unknown result type (might be due to invalid IL or missing references)
		//IL_0826: Unknown result type (might be due to invalid IL or missing references)
		//IL_0830: Unknown result type (might be due to invalid IL or missing references)
		//IL_084d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0857: Unknown result type (might be due to invalid IL or missing references)
		//IL_086f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0874: Unknown result type (might be due to invalid IL or missing references)
		//IL_0891: Unknown result type (might be due to invalid IL or missing references)
		//IL_089b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0932: Unknown result type (might be due to invalid IL or missing references)
		//IL_0937: Unknown result type (might be due to invalid IL or missing references)
		//IL_0950: Unknown result type (might be due to invalid IL or missing references)
		//IL_0955: Unknown result type (might be due to invalid IL or missing references)
		//IL_096e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0973: Unknown result type (might be due to invalid IL or missing references)
		//IL_098c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0991: Unknown result type (might be due to invalid IL or missing references)
		//IL_09aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_09af: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a09: Unknown result type (might be due to invalid IL or missing references)
	}
}