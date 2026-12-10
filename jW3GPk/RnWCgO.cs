using System;
using System.Collections.Generic;
using System.IO;
using ArmHCg;
using Il2CppFusion;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSG.Airlock;
using Il2CppSG.Airlock.Network;
using Il2CppSG.Airlock.Roles;
using Il2CppSG.Airlock.XR;
using MelonLoader;
using MwqbpS;
using ntM78X;
using UnityEngine;
using UnityEngine.Rendering;
using Y5RQF1;
using ZenithClient;

namespace jW3GPk;

internal static class RnWCgO
{
	private sealed class BodyRenderer
	{
		internal Renderer Renderer;

		internal int Submeshes;
	}

	private sealed class PlayerVisual
	{
		internal GameObject Root;

		internal LineRenderer Tracer;

		internal LineRenderer Box;

		internal TextMesh Text;

		internal int Distance = -1;

		internal string Platform = "";

		internal readonly System.Collections.Generic.List<BodyRenderer> Outlines = new System.Collections.Generic.List<BodyRenderer>();

		internal float NextOutlineScan;

		internal Material? BodyMaterial;

		internal bool IsBody;
	}

	internal static ConfigValue<bool> RGBTracers = new ConfigValue<bool>(value: false);

	internal static ConfigValue<bool> RGBInfoTracers = new ConfigValue<bool>(value: false);

	internal static ConfigValue<bool> RoleInfo = new ConfigValue<bool>(value: false);

	internal static ConfigValue<bool> RGBRoleInfo = new ConfigValue<bool>(value: false);

	internal static ConfigValue<bool> InfectedInfo = new ConfigValue<bool>(value: false);

	internal static ConfigValue<bool> RGBInfectedInfo = new ConfigValue<bool>(value: false);

	private static bool _6cWd3A;

	private static bool WIPvEt;

	private static bool h4hUUB;

	private static bool JS3JpI;

	private static bool kuiE8B;

	private static bool b0Uxgt;

	private static bool sicaOK;

	private static bool V0JVru;

	private static Shader? zrrhP5;

	private static Shader? EU5bIG;

	private static Material? i0PH4t;

	private static Material? _0J8LoR;

	private static CommandBuffer? K7fB9i;

	private static bool r0QnqU;

	private static RenderTexture? _5JzCwf;

	private static RenderTexture? T3hO1d;

	private static GameObject? I6e2u5;

	private static Material? hBdOd7;

	private static Font? cb0Vn4;

	private static readonly System.Collections.Generic.Dictionary<System.IntPtr, PlayerVisual> hBJeHz = new System.Collections.Generic.Dictionary<System.IntPtr, PlayerVisual>();

	private static readonly HashSet<System.IntPtr> spA7wN = new HashSet<System.IntPtr>();

	private static readonly System.Collections.Generic.List<System.IntPtr> wnAFtI = new System.Collections.Generic.List<System.IntPtr>();

	private static readonly Color[] XZbSoC = new Color[12]
	{
		Color.red,
		Color.blue,
		Color.green,
		new Color(1f, 0.4f, 0.7f),
		new Color(1f, 0.5f, 0f),
		Color.yellow,
		Color.black,
		Color.white,
		new Color(0.5f, 0f, 0.5f),
		new Color(0.6f, 0.3f, 0f),
		new Color(0.53f, 0.81f, 0.98f),
		new Color(0.56f, 0.93f, 0.56f)
	};

	internal static void GTkPJz(bool V07TBy)
	{
		_6cWd3A = V07TBy;
		YMr845();
	}

	internal static void tSY8YX(bool V3to3j)
	{
		WIPvEt = V3to3j;
		YMr845();
	}

	internal static void JRJp9v(bool mEUlKD)
	{
		h4hUUB = mEUlKD;
		YMr845();
	}

	internal static void YcE2rG(bool Rwi4Sh)
	{
		JS3JpI = Rwi4Sh;
		YMr845();
	}

	internal static void SpE6Rk(bool fxHhkk)
	{
		kuiE8B = fxHhkk;
		YMr845();
	}

	internal static void ruSk1O(bool mj8XlW)
	{
		sicaOK = mj8XlW;
		YMr845();
	}

	internal static void PF5E94(bool wEDTHq)
	{
		V0JVru = wEDTHq;
		if (!wEDTHq)
		{
			foreach (PlayerVisual value in hBJeHz.Values)
			{
				if (value.IsBody)
				{
					OGjkyk(value);
				}
			}
		}
		if (!b0Uxgt && !V0JVru)
		{
			StINGW();
		}
		YMr845();
	}

	internal static void QAQaPF(bool bNR0WT)
	{
		b0Uxgt = bNR0WT;
		if (!bNR0WT)
		{
			if (!V0JVru)
			{
				StINGW();
			}
			foreach (PlayerVisual value in hBJeHz.Values)
			{
				if (!value.IsBody)
				{
					OGjkyk(value);
				}
			}
		}
		YMr845();
	}

	private static void YMr845()
	{
		if (!_6cWd3A && !WIPvEt && !h4hUUB && !JS3JpI && !kuiE8B && !b0Uxgt && !sicaOK && !V0JVru)
		{
			L6Xbsy();
		}
	}

	private static void OGjkyk(PlayerVisual UFoQKy)
	{
		if ((UnityEngine.Object)(UnityEngine.Object)UFoQKy.BodyMaterial != (UnityEngine.Object)null)
		{
			UnityEngine.Object.Destroy((UnityEngine.Object)(UnityEngine.Object)UFoQKy.BodyMaterial);
		}
		UFoQKy.BodyMaterial = null;
		UFoQKy.Outlines.Clear();
		UFoQKy.NextOutlineScan = 0f;
	}

	private static void UEDYqt(PlayerVisual Yb3ypV, NetworkedLocomotionPlayer mlORy4, Color TUHvvE)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		if (!b0Uxgt || (UnityEngine.Object)(UnityEngine.Object)EU5bIG == (UnityEngine.Object)null)
		{
			return;
		}
		if ((UnityEngine.Object)(UnityEngine.Object)Yb3ypV.BodyMaterial == (UnityEngine.Object)null)
		{
			Yb3ypV.BodyMaterial = new Material(EU5bIG);
		}
		Yb3ypV.BodyMaterial.color = TUHvvE;
		if (Time.unscaledTime < Yb3ypV.NextOutlineScan)
		{
			return;
		}
		Yb3ypV.NextOutlineScan = Time.unscaledTime + 1f;
		Yb3ypV.Outlines.Clear();
		var playerRenderers = mlORy4._playerRenderers;
		if (playerRenderers == null)
		{
			return;
		}
		var enumerator = playerRenderers.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Renderer current = enumerator.Current;
			if ((UnityEngine.Object)(UnityEngine.Object)current != (UnityEngine.Object)null && (UnityEngine.Object)(UnityEngine.Object)current.sharedMaterial != (UnityEngine.Object)null)
			{
				Yb3ypV.Outlines.Add(new BodyRenderer
				{
					Renderer = current,
					Submeshes = ((Il2CppArrayBase<Material>)(object)current.sharedMaterials).Length
				});
			}
		}
	}

	private static bool Qc6Aou()
	{
		if ((UnityEngine.Object)(UnityEngine.Object)zrrhP5 != (UnityEngine.Object)null && (UnityEngine.Object)(UnityEngine.Object)EU5bIG != (UnityEngine.Object)null)
		{
			return true;
		}
		if (r0QnqU)
		{
			return false;
		}
		try
		{
			using Stream stream = typeof(RnWCgO).Assembly.GetManifestResourceStream(_003CModule_003E.wmwAxPYhuHm("\u00b4\u008b\u0080\u0087\u009a\u0086\u00ad\u0082\u0087\u008b\u0080\u009aÀ¼\u008b\u009d\u0081\u009b\u009c\u008d\u008b\u009dÀ\u0094\u008b\u0080\u0087\u009a\u0086\u0098\u0087\u009d\u009b\u008f\u0082\u009d", 238)) ?? throw new System.InvalidOperationException(_003CModule_003E.wmwAxPYhuHm("?\0\u001a\u001c\b\u0005I\u001a\u0001\b\r\f\u001bI\u001b\f\u001a\u0006\u001c\u001b\n\fI\0\u001aI\u0004\0\u001a\u001a\0\a\u000eG", 105));
			byte[] array = new byte[checked((int)stream.Length)];
			int num;
			for (int i = 0; i < array.Length; i += num)
			{
				num = stream.Read(array, i, array.Length - i);
				if (num == 0)
				{
					throw new EndOfStreamException();
				}
			}
			AssetBundle val = AssetBundle.LoadFromMemory((Il2CppStructArray<byte>)(array)) ?? throw new System.InvalidOperationException(_003CModule_003E.wmwAxPYhuHm("^a{}id({`ilmz{(kg}dl(fg|(dgil&", 8));
			zrrhP5 = val.LoadAsset<Shader>(_003CModule_003E.wmwAxPYhuHm("Zcpgytl", 21));
			EU5bIG = val.LoadAsset<Shader>(_003CModule_003E.wmwAxPYhuHm("\u0017:1,\u001a !9<;0", 85));
			val.Unload(false);
			if ((UnityEngine.Object)(UnityEngine.Object)zrrhP5 == (UnityEngine.Object)null || (UnityEngine.Object)(UnityEngine.Object)EU5bIG == (UnityEngine.Object)null || !zrrhP5.isSupported || !EU5bIG.isSupported)
			{
				throw new System.InvalidOperationException(_003CModule_003E.wmwAxPYhuHm("\u000f0*,85y*18=<+*y8+<y,7*,))6+-<=y67y-10*y>+8)10:*y=</0:<w", 89));
			}
			return true;
		}
		catch (System.Exception ex)
		{
			r0QnqU = true;
			MelonLogger.Warning(_003CModule_003E.wmwAxPYhuHm("¢\u009d\u0087\u0081\u0095\u0098\u0087ÎÔ", 244) + ex.Message);
			return false;
		}
	}

	private static void StINGW()
	{
		if ((UnityEngine.Object)(UnityEngine.Object)_5JzCwf != (UnityEngine.Object)null)
		{
			_5JzCwf.Release();
			UnityEngine.Object.Destroy((UnityEngine.Object)(UnityEngine.Object)_5JzCwf);
		}
		if ((UnityEngine.Object)(UnityEngine.Object)T3hO1d != (UnityEngine.Object)null)
		{
			T3hO1d.Release();
			UnityEngine.Object.Destroy((UnityEngine.Object)(UnityEngine.Object)T3hO1d);
		}
		_5JzCwf = (T3hO1d = null);
	}

	internal static void jMY7Kn()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected Obj, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected Obj, but got Unknown
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Event.current.type != 7 || (!b0Uxgt && !V0JVru) || (UnityEngine.Object)(UnityEngine.Object)_0J8LoR == (UnityEngine.Object)null || hBJeHz.Count == 0)
		{
			return;
		}
		Camera main = Camera.main;
		if ((UnityEngine.Object)(UnityEngine.Object)main == (UnityEngine.Object)null || main.pixelWidth <= 0 || main.pixelHeight <= 0)
		{
			return;
		}
		if ((UnityEngine.Object)(UnityEngine.Object)_5JzCwf == (UnityEngine.Object)null || ((Texture)_5JzCwf).width != main.pixelWidth || ((Texture)_5JzCwf).height != main.pixelHeight)
		{
		}
		StINGW();
		_5JzCwf = new RenderTexture(main.pixelWidth, main.pixelHeight, 0, (RenderTextureFormat)0)
		{
			name = _003CModule_003E.wmwAxPYhuHm("Fk`}$Iewo", 4),
			filterMode = (FilterMode)0
		};
		T3hO1d = new RenderTexture(main.pixelWidth, main.pixelHeight, 0, (RenderTextureFormat)0)
		{
			name = _003CModule_003E.wmwAxPYhuHm("uXSN\u0017xBC[^YR", 55),
			filterMode = (FilterMode)0
		};
		_5JzCwf.Create();
		T3hO1d.Create();
		if (K7fB9i == null)
		{
			K7fB9i = new CommandBuffer
			{
				name = _003CModule_003E.wmwAxPYhuHm("(\u0017\u001c\u001b\u0006\u001aR0\u001d\u0016\vR=\a\u0006\u001e\u001b\u001c\u0017\u0001", 114)
			};
		}
		K7fB9i.Clear();
		RenderTexture active = RenderTexture.active;
		K7fB9i.SetRenderTarget((RenderTargetIdentifier)((Texture)(UnityEngine.Object)_5JzCwf));
		K7fB9i.ClearRenderTarget(false, true, Color.clear);
		K7fB9i.SetViewProjectionMatrices(main.worldToCameraMatrix, GL.GetGPUProjectionMatrix(main.projectionMatrix, true));
		foreach (PlayerVisual value in hBJeHz.Values)
		{
			foreach (BodyRenderer outline in value.Outlines)
			{
				if ((UnityEngine.Object)(UnityEngine.Object)outline.Renderer != (UnityEngine.Object)null && ((Component)outline.Renderer).gameObject.activeInHierarchy && (UnityEngine.Object)(UnityEngine.Object)value.BodyMaterial != (UnityEngine.Object)null)
				{
					for (int i = 0; i < outline.Submeshes; i++)
					{
						K7fB9i.DrawRenderer(outline.Renderer, value.BodyMaterial, i, 0);
					}
				}
			}
		}
		K7fB9i.SetRenderTarget((RenderTargetIdentifier)((Texture)(UnityEngine.Object)T3hO1d));
		K7fB9i.ClearRenderTarget(false, true, Color.clear);
		K7fB9i.Blit((Texture)(UnityEngine.Object)_5JzCwf, (RenderTargetIdentifier)((Texture)(UnityEngine.Object)T3hO1d), _0J8LoR, 1);
		K7fB9i.SetRenderTarget(((UnityEngine.Object)(UnityEngine.Object)active != (UnityEngine.Object)null) ? new RenderTargetIdentifier((Texture)(UnityEngine.Object)active) : new RenderTargetIdentifier((BuiltinRenderTextureType)2));
		K7fB9i.SetViewProjectionMatrices(main.worldToCameraMatrix, GL.GetGPUProjectionMatrix(main.projectionMatrix, false));
		Graphics.ExecuteCommandBuffer(K7fB9i);
		Rect pixelRect = main.pixelRect;
		pixelRect.y = (float)Screen.height - pixelRect.yMax;
		Color color = GUI.color;
		GUI.color = Color.white;
		Rect val = (SystemInfo.graphicsUVStartsAtTop ? new Rect(0f, 1f, 1f, -1f) : new Rect(0f, 0f, 1f, 1f));
		GUI.DrawTextureWithTexCoords(pixelRect, (Texture)(UnityEngine.Object)T3hO1d, val, true);
		GUI.color = color;
	}

	internal static void L6Xbsy()
	{
		foreach (PlayerVisual value in hBJeHz.Values)
		{
			OGjkyk(value);
		}
		if ((UnityEngine.Object)(UnityEngine.Object)I6e2u5 != (UnityEngine.Object)null)
		{
			I6e2u5.SetActive(false);
			UnityEngine.Object.Destroy((UnityEngine.Object)(UnityEngine.Object)I6e2u5);
		}
		if ((UnityEngine.Object)(UnityEngine.Object)hBdOd7 != (UnityEngine.Object)null)
		{
			UnityEngine.Object.Destroy((UnityEngine.Object)(UnityEngine.Object)hBdOd7);
		}
		if ((UnityEngine.Object)(UnityEngine.Object)i0PH4t != (UnityEngine.Object)null)
		{
			UnityEngine.Object.Destroy((UnityEngine.Object)(UnityEngine.Object)i0PH4t);
		}
		if ((UnityEngine.Object)(UnityEngine.Object)_0J8LoR != (UnityEngine.Object)null)
		{
			UnityEngine.Object.Destroy((UnityEngine.Object)(UnityEngine.Object)_0J8LoR);
		}
		StINGW();
		CommandBuffer? k7fB9i = K7fB9i;
		if (k7fB9i != null)
		{
			k7fB9i.Release();
		}
		K7fB9i = null;
		i0PH4t = null;
		_0J8LoR = null;
		I6e2u5 = null;
		hBdOd7 = null;
		hBJeHz.Clear();
		spA7wN.Clear();
		wnAFtI.Clear();
	}

	private static LineRenderer Nv8w73(Transform qjddnt, string FQmWaY, int OCU7wi, float Lh5397)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		LineRenderer val = new GameObject(FQmWaY).AddComponent<LineRenderer>();
		((Component)val).transform.SetParent(qjddnt, false);
		((Renderer)val).sharedMaterial = hBdOd7;
		val.positionCount = OCU7wi;
		val.useWorldSpace = true;
		float startWidth = (val.endWidth = Lh5397);
		val.startWidth = startWidth;
		((Renderer)val).shadowCastingMode = (ShadowCastingMode)0;
		((Renderer)val).receiveShadows = false;
		((Renderer)val).allowOcclusionWhenDynamic = false;
		return val;
	}

	private static PlayerVisual wDYr86()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		PlayerVisual playerVisual = new PlayerVisual
		{
			Root = new GameObject(_003CModule_003E.wmwAxPYhuHm("\u0091\u00ad\u00a0\u00b8¤³á\u0097\u00a8²\u00b4\u00a0\u00ad²", 193))
		};
		playerVisual.Root.transform.SetParent(I6e2u5.transform, false);
		playerVisual.Tracer = Nv8w73(playerVisual.Root.transform, _003CModule_003E.wmwAxPYhuHm("\u0084¢±³µ¢", 208), 2, 0.025f);
		playerVisual.Box = Nv8w73(playerVisual.Root.transform, _003CModule_003E.wmwAxPYhuHm("Nct", 12), 4, 0.05f);
		playerVisual.Box.loop = true;
		playerVisual.Text = new GameObject(_003CModule_003E.wmwAxPYhuHm("\u0003.43&)$\"", 71)).AddComponent<TextMesh>();
		((Component)playerVisual.Text).transform.SetParent(playerVisual.Root.transform, false);
		playerVisual.Text.font = cb0Vn4;
		playerVisual.Text.fontSize = 32;
		playerVisual.Text.characterSize = 0.045f;
		playerVisual.Text.anchor = (TextAnchor)7;
		playerVisual.Text.alignment = (TextAlignment)1;
		((Component)playerVisual.Text).GetComponent<Renderer>().sharedMaterial = i0PH4t;
		((Component)playerVisual.Text).GetComponent<Renderer>().allowOcclusionWhenDynamic = false;
		return playerVisual;
	}

	internal static void Update()
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Invalid comparison between Unknown and I4
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Expected Obj, but got Unknown
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Expected Obj, but got Unknown
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Expected Obj, but got Unknown
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Expected Obj, but got Unknown
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Invalid comparison between Unknown and I4
		//IL_08c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0904: Unknown result type (might be due to invalid IL or missing references)
		//IL_0905: Unknown result type (might be due to invalid IL or missing references)
		//IL_090c: Unknown result type (might be due to invalid IL or missing references)
		//IL_091b: Unknown result type (might be due to invalid IL or missing references)
		//IL_092a: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_095c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0961: Unknown result type (might be due to invalid IL or missing references)
		//IL_0962: Unknown result type (might be due to invalid IL or missing references)
		//IL_0971: Expected Obj, but got Unknown
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_060b: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0621: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_0647: Unknown result type (might be due to invalid IL or missing references)
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_064b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_065a: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0700: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Unknown result type (might be due to invalid IL or missing references)
		//IL_0709: Unknown result type (might be due to invalid IL or missing references)
		//IL_070b: Unknown result type (might be due to invalid IL or missing references)
		//IL_071d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0722: Unknown result type (might be due to invalid IL or missing references)
		//IL_0730: Unknown result type (might be due to invalid IL or missing references)
		//IL_0738: Unknown result type (might be due to invalid IL or missing references)
		//IL_0742: Unknown result type (might be due to invalid IL or missing references)
		//IL_0747: Unknown result type (might be due to invalid IL or missing references)
		//IL_075d: Unknown result type (might be due to invalid IL or missing references)
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_0784: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
		if (!_6cWd3A && !WIPvEt && !h4hUUB && !JS3JpI && !kuiE8B && !b0Uxgt && !sicaOK && !V0JVru)
		{
			return;
		}
		XRRig rig = _7Xh12l.Rig;
		Il2CppSystem.Collections.Generic.List<PlayerState> val;
		try
		{
			SpawnManager? spawn = _7Xh12l.Spawn;
			val = ((spawn != null) ? spawn.ActivePlayerStates : null);
		}
		catch (System.Exception obj) when (obj?.Message.Contains(_003CModule_003E.wmwAxPYhuHm("¦\u0085\u0094\u0082\u009b\u0090\u0091ÝÜ", 245)) ?? false)
		{
			L6Xbsy();
			return;
		}
		Camera main = Camera.main;
		if ((UnityEngine.Object)(UnityEngine.Object)rig == (UnityEngine.Object)null || val == null || (UnityEngine.Object)(UnityEngine.Object)main == (UnityEngine.Object)null)
		{
			L6Xbsy();
			return;
		}
		bool flag = h4hUUB && GHRyge.IsHost && (UnityEngine.Object)(UnityEngine.Object)_7Xh12l.role != (UnityEngine.Object)null;
		int num;
		if (JS3JpI && (UnityEngine.Object)(UnityEngine.Object)_7Xh12l.gameState != (UnityEngine.Object)null)
		{
			GameModeState gameModeStateValue = _7Xh12l.gameState.GameModeStateValue;
			num = (((int)gameModeStateValue.GameMode == 5) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag2 = (byte)num != 0;
		if (!_6cWd3A && !WIPvEt && !flag && !flag2 && !kuiE8B && !b0Uxgt && !sicaOK && !V0JVru)
		{
			L6Xbsy();
			return;
		}
		if ((UnityEngine.Object)(UnityEngine.Object)I6e2u5 == (UnityEngine.Object)null || (UnityEngine.Object)(UnityEngine.Object)hBdOd7 == (UnityEngine.Object)null)
		{
			L6Xbsy();
			if (!Qc6Aou())
			{
				return;
			}
			if ((UnityEngine.Object)(UnityEngine.Object)cb0Vn4 == (UnityEngine.Object)null)
			{
				cb0Vn4 = Resources.GetBuiltinResource<Font>(_003CModule_003E.wmwAxPYhuHm("çÔÏÇÊ\u0088ÒÒÀ", 166));
			}
			if ((UnityEngine.Object)(UnityEngine.Object)cb0Vn4 == (UnityEngine.Object)null)
			{
				return;
			}
			I6e2u5 = new GameObject(_003CModule_003E.wmwAxPYhuHm("È÷üûæú²Äûáçóþá", 146));
			Shader val2 = (uTSOvl.IsVR ? Shader.Find(_003CModule_003E.wmwAxPYhuHm("úÛÖÖ×Ü\u009dûÜÆ×ÀÜÓÞ\u009fñÝÞÝÀ×Ö", 178)) : null);
			hBdOd7 = new Material((Shader)(((UnityEngine.Object)(UnityEngine.Object)val2 != (UnityEngine.Object)null) ? ((UnityEngine.Object)val2) : ((UnityEngine.Object)zrrhP5)))
			{
				renderQueue = 5000
			};
			if ((UnityEngine.Object)(UnityEngine.Object)val2 != (UnityEngine.Object)null)
			{
				hBdOd7.SetInt(_003CModule_003E.wmwAxPYhuHm("\u0082\u0087\u0089\u00b8®©", 221), 8);
			}
			i0PH4t = (((UnityEngine.Object)(UnityEngine.Object)val2 != (UnityEngine.Object)null) ? new Material(cb0Vn4.material)
			{
				renderQueue = 5000
			} : new Material(cb0Vn4.material)
			{
				shader = zrrhP5,
				renderQueue = 5000
			});
			_0J8LoR = new Material(EU5bIG);
		}
		spA7wN.Clear();
		Color val3 = Color.HSVToRGB(Mathf.Repeat(Time.unscaledTime * 0.15f, 1f), 1f, 1f);
		Vector3 position = ((Component)rig).transform.position;
		Vector3 val4 = ((Component)main).transform.right;
		val4.y = 0f;
		val4 = ((val4.sqrMagnitude > 0.001f) ? (val4.normalized * 0.45f) : (Vector3.right * 0.45f));
		var enumerator = val.GetEnumerator();
		while (enumerator.MoveNext())
		{
			PlayerState current = enumerator.Current;
			if ((UnityEngine.Object)(UnityEngine.Object)current == (UnityEngine.Object)null || (UnityEngine.Object)(UnityEngine.Object)current == (UnityEngine.Object)(UnityEngine.Object)rig.PState || !current.IsSpawned || !(bool)(current.IsConnected) || current.IsSpectating)
			{
				continue;
			}
			bool flag3 = flag2 && (int)current.KnownGameRole == 4;
			bool flag4 = (_6cWd3A || kuiE8B) | flag | flag3;
			bool flag5 = kuiE8B || (flag3 ? InfectedInfo.Value : (flag && RoleInfo.Value));
			if (!flag4 && !WIPvEt && !b0Uxgt)
			{
				continue;
			}
			NetworkedLocomotionPlayer locomotionPlayer = current.LocomotionPlayer;
			if ((UnityEngine.Object)(UnityEngine.Object)locomotionPlayer == (UnityEngine.Object)null)
			{
				continue;
			}
			IntPtr pointer = ((Il2CppObjectBase)current).Pointer;
			spA7wN.Add(pointer);
			if (!hBJeHz.TryGetValue(pointer, out PlayerVisual value))
			{
				value = (hBJeHz[pointer] = wDYr86());
			}
			Vector3 val5 = locomotionPlayer.RigidbodyPosition + Vector3.up * 0.6f;
			Color val6 = XZbSoC[Mathf.Clamp(current.ColorId, 0, XZbSoC.Length - 1)];
			Color tUHvvE;
			if (current.ColorId == 4)
			{
				tUHvvE = new Color(1f, 0.75f, 0f);
			}
			else
			{
				tUHvvE = (Color)((current.ColorId == 0) ? new Color(1f, 0.03f, 0.1f) : val6);
			}
			UEDYqt(value, locomotionPlayer, tUHvvE);
			Color val7;
			if (flag3)
			{
				val7 = Color.green;
			}
			else if (flag)
			{
				val7 = (_7Xh12l.role.CheckPlayerTeam((GameTeam)2, (PlayerRef)(current.PlayerId)) ? Color.red : Color.cyan);
			}
			else
			{
				val7 = ((kuiE8B ? RGBInfoTracers.Value : RGBTracers.Value) ? val3 : val6);
			}
			bool value2;
			if (!flag3)
			{
				if (flag && RoleInfo.Value)
				{
					value2 = RGBRoleInfo.Value;
					goto IL_0532;
				}
			}
			else if (InfectedInfo.Value)
			{
				value2 = RGBInfectedInfo.Value;
				goto IL_0532;
			}
			goto IL_0538;
			IL_0538:
			((Renderer)value.Tracer).enabled = flag4;
			if (flag4)
			{
				LineRenderer tracer = value.Tracer;
				Color startColor = (value.Tracer.endColor = val7);
				tracer.startColor = startColor;
				value.Tracer.SetPosition(0, position);
				value.Tracer.SetPosition(1, val5);
			}
			((Renderer)value.Box).enabled = WIPvEt;
			if (WIPvEt)
			{
				LineRenderer box = value.Box;
				Color startColor = (value.Box.endColor = val6);
				box.startColor = startColor;
				value.Box.SetPosition(0, val5 - val4 + Vector3.up * 0.9f);
				value.Box.SetPosition(1, val5 + val4 + Vector3.up * 0.9f);
				value.Box.SetPosition(2, val5 + val4 - Vector3.up * 0.9f);
				value.Box.SetPosition(3, val5 - val4 - Vector3.up * 0.9f);
			}
			((Component)value.Text).gameObject.SetActive(flag5);
			if (flag5)
			{
				int num2 = Mathf.RoundToInt(Vector3.Distance(position, val5));
				string text = g9dTVN.mGrl1N(current);
				if (num2 != value.Distance || text != value.Platform)
				{
					value.Distance = num2;
					value.Platform = text;
					value.Text.text = num2 + _003CModule_003E.wmwAxPYhuHm("Ð\u009dú", 240) + text;
				}
				value.Text.color = val7;
				Vector3 val10 = Vector3.MoveTowards(position, val5, Mathf.Min(2f, Vector3.Distance(position, val5) * 0.5f));
				((Component)value.Text).transform.position = val10 + ((Component)main).transform.up * 0.08f;
				((Component)value.Text).transform.localScale = Vector3.one * Mathf.Max(0.2f, Vector3.Distance(((Component)main).transform.position, val10) * 0.18f);
				((Component)value.Text).transform.rotation = ((Component)main).transform.rotation;
			}
			continue;
			IL_0532:
			if (value2)
			{
				val7 = val3;
			}
			goto IL_0538;
		}
		SpawnManager? spawn2 = _7Xh12l.Spawn;
		var val11 = ((spawn2 != null) ? spawn2._networkedBodies : null);
		if ((sicaOK || V0JVru) && val11 != null)
		{
			var enumerator2 = val11.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				NetworkedBody current2 = enumerator2.Current;
				if ((UnityEngine.Object)(UnityEngine.Object)current2 == (UnityEngine.Object)null || !((Component)current2).gameObject.activeInHierarchy || (UnityEngine.Object)(UnityEngine.Object)((SimulationBehaviour)current2).Object == (UnityEngine.Object)null || !((SimulationBehaviour)current2).Object.IsValid || !current2.IsActive)
				{
					continue;
				}
				IntPtr pointer2 = ((Il2CppObjectBase)current2).Pointer;
				spA7wN.Add(pointer2);
				if (!hBJeHz.TryGetValue(pointer2, out PlayerVisual value3))
				{
					value3 = (hBJeHz[pointer2] = wDYr86());
					value3.IsBody = true;
					((Renderer)value3.Box).enabled = false;
					((Component)value3.Text).gameObject.SetActive(false);
				}
				Renderer renderer = current2._renderer;
				Vector3 val12;
				if (!((UnityEngine.Object)(UnityEngine.Object)renderer != (UnityEngine.Object)null))
				{
					val12 = ((Component)current2).transform.position;
				}
				else
				{
					Bounds bounds = renderer.bounds;
					val12 = bounds.center;
				}
				Vector3 val13 = val12;
				((Renderer)value3.Tracer).enabled = sicaOK;
				if (sicaOK)
				{
					LineRenderer tracer2 = value3.Tracer;
					Color startColor = (value3.Tracer.endColor = Color.red);
					tracer2.startColor = startColor;
					value3.Tracer.SetPosition(0, position);
					value3.Tracer.SetPosition(1, val13);
				}
				if (V0JVru && !((UnityEngine.Object)(UnityEngine.Object)renderer == (UnityEngine.Object)null))
				{
					PlayerVisual playerVisual3 = value3;
					if (playerVisual3.BodyMaterial == null)
					{
						playerVisual3.BodyMaterial = new Material(EU5bIG)
						{
							color = Color.red
						};
					}
					if (value3.Outlines.Count == 0 || (UnityEngine.Object)(UnityEngine.Object)value3.Outlines[0].Renderer != (UnityEngine.Object)(UnityEngine.Object)renderer)
					{
						value3.Outlines.Clear();
						value3.Outlines.Add(new BodyRenderer
						{
							Renderer = renderer,
							Submeshes = ((Il2CppArrayBase<Material>)(object)renderer.sharedMaterials).Length
						});
					}
				}
			}
		}
		wnAFtI.Clear();
		foreach (KeyValuePair<IntPtr, PlayerVisual> item in hBJeHz)
		{
			if (!spA7wN.Contains(item.Key))
			{
				OGjkyk(item.Value);
				UnityEngine.Object.Destroy((UnityEngine.Object)(UnityEngine.Object)item.Value.Root);
				wnAFtI.Add(item.Key);
			}
		}
		foreach (IntPtr item2 in wnAFtI)
		{
			hBJeHz.Remove(item2);
		}
	}

	static RnWCgO()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
	}
}