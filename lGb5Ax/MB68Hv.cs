using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using x4m17F;
using System.Text.RegularExpressions;
using _7pwiKk;
using ArmHCg;
using bMJtSs;
using gcQNDQ;
using Il2CppFusion;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSG.Airlock;
using Il2CppSG.Airlock.Customization;
using Il2CppSG.Airlock.Minigames;
using Il2CppSG.Airlock.Network;
using Il2CppSG.Airlock.Roles;
using Il2CppSG.Airlock.Util;
using Il2CppSG.Airlock.Venting;
using Il2CppSG.Airlock.XR;
using jW3GPk;
using MelonLoader;
using MwqbpS;
using ntM78X;
using QVspbm;
using rPVTAA;
using UnityEngine;
using Whr53t;
using Y5RQF1;
using ZenithClient;
using ZenithClient.Modules;
using ZenithClient.Patches;

namespace lGb5Ax;

internal static class MB68Hv
{
	private sealed class SnailUnit
	{
		public NetworkedBody Body;

		public PlayerState Target;
	}

	private sealed class SpazUnit
	{
		public NetworkObject Obj;

		public Transform Tr;

		public Vector3 Velocity;

		public Vector3 Spin;

		public Quaternion Rotation;
	}

	private sealed class RainDrop
	{
		public NetworkObject Obj;

		public Transform Tr;

		public float Speed;

		public Quaternion Rotation;

		public Vector3 Spin;
	}

	private sealed class OrbitGroup
	{
		public PlayerState Player;

		public NetworkedBody[] Bodies;
	}

	private static readonly string[] VhveOl = new string[13]
	{
		"",
		_003CModule_003E.wmwAxPYhuHm("\u001all", 92),
		_003CModule_003E.wmwAxPYhuHm("<BJ", 122),
		_003CModule_003E.wmwAxPYhuHm("\u000e\u000ex", 72),
		_003CModule_003E.wmwAxPYhuHm("¶À¶", 134),
		_003CModule_003E.wmwAxPYhuHm("ð\u0086\u0086", 192),
		_003CModule_003E.wmwAxPYhuHm("^V(", 110),
		_003CModule_003E.wmwAxPYhuHm("GO9", 127),
		_003CModule_003E.wmwAxPYhuHm("¦Ð¦", 224),
		_003CModule_003E.wmwAxPYhuHm("\u001dc\u0019", 91),
		_003CModule_003E.wmwAxPYhuHm("\u0002\u0002\u0002", 68),
		_003CModule_003E.wmwAxPYhuHm("ttt", 76),
		_003CModule_003E.wmwAxPYhuHm("\u00ad\u00ad\u00ad", 157)
	};

	private static readonly System.Collections.Generic.Dictionary<System.IntPtr, string> STCywg = new System.Collections.Generic.Dictionary<System.IntPtr, string>();

	private static PlayerState? mmLw9N;

	private static GlobalRPCCaller? gJBTlY;

	private static float MhHEjV;

	private static bool _2AMwrA;

	private static bool _0SsSDu = true;

	private static readonly System.Collections.Generic.Dictionary<PlayerState, string> eHFivK = new System.Collections.Generic.Dictionary<PlayerState, string>();

	private static PlayerState? _7lfjLY;

	private static float l0utOp;

	private static bool PuGPjG;

	internal static PlayerState? spamBodiesTarget;

	private static float IPFIfw;

	private static bool aol14c;

	internal static ConfigValue<bool> AutoUnlockCosmetics = new ConfigValue<bool>(value: false);

	private static bool DkCVQo;

	private static float cVX6gI;

	internal static bool fullbrightEnabled;

	private static Light? LCJXAX;

	internal static readonly System.Collections.Generic.Dictionary<int, (FogHelper Fog, float Density)> fullbrightFogs = new System.Collections.Generic.Dictionary<int, (FogHelper, float)>();

	internal static bool TeleportGunOn;

	internal static bool PowerupGunOn;

	internal static bool SnailGunOn;

	internal static bool VoteGunOn;

	internal static bool DeadlyBodyOn;

	internal static readonly HashSet<int> DeadlyBodyIds = new HashSet<int>();

	internal static ConfigValue<float> SnailSpeed = new ConfigValue<float>(4f);

	private static readonly System.Collections.Generic.List<SnailUnit> EXSFlB = new System.Collections.Generic.List<SnailUnit>();

	private static readonly System.Collections.Generic.List<(NetworkObject Obj, Rigidbody Rb)> e5iJ9E = new System.Collections.Generic.List<(NetworkObject, Rigidbody)>();

	private static NetworkRunner? _6Levye;

	private static PhysicMaterial? PtyYqb;

	private static bool JZuHOR;

	private static float wQw3Up;

	private static float? nQiF2U;

	private const int SpazMaxBodies = 60;

	private const float SpazSpawnInterval = 0.15f;

	private const float SpazMinY = 0f;

	private const float SpazMaxY = 4f;

	private const float SpazRadius = 14f;

	private static readonly System.Collections.Generic.List<SpazUnit> nuP4wr = new System.Collections.Generic.List<SpazUnit>();

	private static NetworkRunner? AU9awk;

	private static NetworkObject? _7J1rJn;

	private static int vZt9Fk;

	private static bool _7pVHC1;

	private static float Z1r4CM;

	private const int RainMaxBodies = 80;

	private const float RainSpawnRate = 6f;

	private const float RainRadius = 60f;

	private const float RainSpawnHeight = 40f;

	private const float RainDespawnY = -20f;

	private const float RainGravity = 9.8f;

	private static readonly System.Collections.Generic.List<RainDrop> _2zNZII = new System.Collections.Generic.List<RainDrop>();

	private static NetworkRunner? wBExLB;

	private static NetworkObject? lkaxHa;

	private static int wcB9YL;

	private static bool HBLpVh;

	private static float g6hWJh;

	private static readonly System.Collections.Generic.List<NetworkedBody> dDerUp = new System.Collections.Generic.List<NetworkedBody>();

	private static readonly HashSet<int> Wyl5oq = new HashSet<int>();

	private static float l2Uhe2;

	internal static bool KickAuraOn;

	private const float KickAuraRadiusSq = 36f;

	private static float tInW0L;

	private const float OrbitRadius = 2f;

	private const float OrbitHeight = 1f;

	internal static ConfigValue<bool> OrbitExcludeSelf = new ConfigValue<bool>(value: true);

	internal static ConfigValue<int> OrbitCount = new ConfigValue<int>(4);

	internal static ConfigValue<float> OrbitSpeed = new ConfigValue<float>(3f);

	private static readonly System.Collections.Generic.Dictionary<int, OrbitGroup> o0d9pV = new System.Collections.Generic.Dictionary<int, OrbitGroup>();

	private static readonly System.Collections.Generic.List<int> _5vunYv = new System.Collections.Generic.List<int>();

	private static string pI5R1H(string _5tZrjO)
	{
		return Regex.Replace(_5tZrjO, _003CModule_003E.wmwAxPYhuHm("ÄÐÇÂÛ£ÈÕÁ\u0099Õ\u009e¥\u0083ËÔÀ\u0085\u0084\u009b\u0097\u0094\u0097\u008aÐÇÂÅ£¦Æ¥ÒÑÇÑÆ\u0084Ä×\u009b\u0097\u0094\u0097\u008aÆ", 248), "", RegexOptions.IgnoreCase);
	}

	private static string CTqfpG(string dpD0cZ)
	{
		int num = System.Math.Min(dpD0cZ.Length, 10);
		if (num > 0 && char.IsHighSurrogate(dpD0cZ[num - 1]))
		{
			num--;
		}
		return dpD0cZ.Substring(0, num);
	}

	internal static void w2nJWR(PlayerState? UfHJ7J, int zeyom6, bool GvmZ5g = false)
	{
		if (!((UnityEngine.Object)(UnityEngine.Object)UfHJ7J == (UnityEngine.Object)null) && UfHJ7J.IsSpawned && zeyom6 > 0 && zeyom6 < VhveOl.Length)
		{
			if (GvmZ5g && !GHRyge.IsHost)
			{
				throw new System.InvalidOperationException(_003CModule_003E.wmwAxPYhuHm("q_@S\u0016uYZYD\u0016xW[S\u0016DSGC_DSE\u0016^YEB\u0018", 54));
			}
			string text = pI5R1H(UfHJ7J.NetworkName.Value);
			if (STCywg.TryGetValue(((Il2CppObjectBase)UfHJ7J).Pointer, out string value) && text == CTqfpG(value))
			{
				text = value;
			}
			if (!string.IsNullOrEmpty(text))
			{
				STCywg[((Il2CppObjectBase)UfHJ7J).Pointer] = text;
				sfDcM0(UfHJ7J, _003CModule_003E.wmwAxPYhuHm("\u008e\u0091", 178) + VhveOl[zeyom6] + _003CModule_003E.wmwAxPYhuHm("\u0006", 56) + CTqfpG(text));
			}
		}
	}

	internal static void ApplyCustomHexColor(PlayerState? player, string hex, bool isHost = false)
	{
		if ((UnityEngine.Object)(UnityEngine.Object)player == (UnityEngine.Object)null || !player.IsSpawned || string.IsNullOrEmpty(hex))
			return;
		if (isHost && !GHRyge.IsHost)
			return;
		string text = pI5R1H(player.NetworkName.Value);
		if (STCywg.TryGetValue(((Il2CppObjectBase)player).Pointer, out string value) && text == CTqfpG(value))
		{
			text = value;
		}
		if (!string.IsNullOrEmpty(text))
		{
			STCywg[((Il2CppObjectBase)player).Pointer] = text;
			sfDcM0(player, "<color=#" + hex + ">" + CTqfpG(text));
		}
	}

	internal static void enyayi(PlayerState? GPPFFS, bool FZqdKK = false)
	{
		if (!((UnityEngine.Object)(UnityEngine.Object)GPPFFS == (UnityEngine.Object)null) && GPPFFS.IsSpawned)
		{
			if (FZqdKK && !GHRyge.IsHost)
			{
				throw new System.InvalidOperationException(_003CModule_003E.wmwAxPYhuHm("\b'6n\0/#+n<+?;'<+=n&!=:`", 78));
			}
			string text = pI5R1H(GPPFFS.NetworkName.Value);
			if (STCywg.Remove(((Il2CppObjectBase)GPPFFS).Pointer, out string value) && text == CTqfpG(value))
			{
				text = value;
			}
			sfDcM0(GPPFFS, text);
		}
	}

	internal static void YLEQoS()
	{
		_2AMwrA = false;
		_0SsSDu = false;
	}

	internal static void RMvEh7(bool SyjlR8)
	{
		GHRyge.RGBName = SyjlR8;
		l0utOp = 0f;
		if (!SyjlR8)
		{
			Uz1jDF(_7lfjLY);
		}
	}

	internal static void jb6fkx(PlayerState _1sZvFR, bool AiPkaZ)
	{
		if (AiPkaZ && !GHRyge.IsHost)
		{
			throw new System.InvalidOperationException(_003CModule_003E.wmwAxPYhuHm("6\u0018\a\u0014Q#63Q?\u0010\u001c\u0014Q\u0003\u0014\0\u0004\u0018\u0003\u0014\u0002Q\u0019\u001e\u0002\u0005_", 113));
		}
		PlayerState? rGBNameTarget = GHRyge.RGBNameTarget;
		GHRyge.RGBNameTarget = (AiPkaZ ? _1sZvFR : null);
		l0utOp = 0f;
		Uz1jDF(rGBNameTarget);
	}

	private static void FKKp3J(PlayerState qw0y6q, string DkjG0u)
	{
		if (GHRyge.IsHost)
		{
			qw0y6q.SetNetworkName(DkjG0u, false);
			return;
		}
		XRRig? rig = _7Xh12l.Rig;
		if ((UnityEngine.Object)(UnityEngine.Object)qw0y6q == (UnityEngine.Object)(UnityEngine.Object)((rig != null) ? rig.PState : null))
		{
			NetworkedLocomotionPlayer locomotionPlayer = qw0y6q.LocomotionPlayer;
			if (locomotionPlayer != null)
			{
				locomotionPlayer.RPC_SetNetworkName(DkjG0u);
			}
		}
	}

	private static void Uz1jDF(PlayerState? pXTNPq)
	{
		if (!((UnityEngine.Object)(UnityEngine.Object)pXTNPq == (UnityEngine.Object)null) && !((UnityEngine.Object)(UnityEngine.Object)pXTNPq == (UnityEngine.Object)(UnityEngine.Object)GHRyge.RGBNameTarget) && (!GHRyge.RGBName || !((UnityEngine.Object)(UnityEngine.Object)pXTNPq == (UnityEngine.Object)(UnityEngine.Object)_7lfjLY)) && eHFivK.Remove(pXTNPq, out string value))
		{
			FKKp3J(pXTNPq, value);
		}
	}

	private static void R8ZGr7(PlayerState SuHfFv, string wfBqFq)
	{
		if (!SuHfFv.NetworkName.Value.Contains(_003CModule_003E.wmwAxPYhuHm("üÐÓÐÍ\u009c", 191), System.StringComparison.Ordinal))
		{
			if (!eHFivK.TryGetValue(SuHfFv, out string value))
			{
				value = (eHFivK[SuHfFv] = SuHfFv.NetworkName.Value);
			}
			while (value.StartsWith(_003CModule_003E.wmwAxPYhuHm("+4", 23)) && value.IndexOf('>') >= 0)
			{
				value = value.Substring(value.IndexOf('>') + 1);
			}
			int num = System.Math.Min(value.Length, 10);
			if (num > 0 && char.IsHighSurrogate(value[num - 1]))
			{
				num--;
			}
			if (num > 0)
			{
				FKKp3J(SuHfFv, _003CModule_003E.wmwAxPYhuHm("MR", 113) + wfBqFq + _003CModule_003E.wmwAxPYhuHm("c", 93) + value.Substring(0, num));
			}
		}
	}

	private static void ASY0qv()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		if (!GHRyge.RGBName && (UnityEngine.Object)(UnityEngine.Object)GHRyge.RGBNameTarget == (UnityEngine.Object)null)
		{
			return;
		}
		XRRig? rig = _7Xh12l.Rig;
		PlayerState val = ((rig != null) ? rig.PState : null);
		if ((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null)
		{
			return;
		}
		if ((UnityEngine.Object)(UnityEngine.Object)_7lfjLY != (UnityEngine.Object)(UnityEngine.Object)val)
		{
			eHFivK.Clear();
			_7lfjLY = val;
		}
		if (!(Time.unscaledTime < l0utOp))
		{
			l0utOp = Time.unscaledTime + 0.1f;
			Color val2 = Color.HSVToRGB(Mathf.Repeat(Time.unscaledTime * 0.15f, 1f), 1f, 1f);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 3);
			defaultInterpolatedStringHandler.AppendFormatted(Mathf.RoundToInt(val2.r * 15f), _003CModule_003E.wmwAxPYhuHm("ÿ\u0096", 167));
			defaultInterpolatedStringHandler.AppendFormatted(Mathf.RoundToInt(val2.g * 15f), _003CModule_003E.wmwAxPYhuHm("ß¶", 135));
			defaultInterpolatedStringHandler.AppendFormatted(Mathf.RoundToInt(val2.b * 15f), _003CModule_003E.wmwAxPYhuHm("\u000eg", 86));
			string wfBqFq = defaultInterpolatedStringHandler.ToStringAndClear();
			if (GHRyge.RGBName)
			{
				R8ZGr7(val, wfBqFq);
			}
			PlayerState rGBNameTarget = GHRyge.RGBNameTarget;
			if (GHRyge.IsHost && (UnityEngine.Object)(UnityEngine.Object)rGBNameTarget != (UnityEngine.Object)null && (!GHRyge.RGBName || (UnityEngine.Object)(UnityEngine.Object)rGBNameTarget != (UnityEngine.Object)(UnityEngine.Object)val))
			{
				R8ZGr7(rGBNameTarget, wfBqFq);
			}
		}
	}

	private static void jqeiWV()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		if (!GHRyge.FlyMod)
		{
			return;
		}
		if (MainGUI.EditingControls)
		{
			_0SsSDu = false;
			return;
		}
		bool flag = uTSOvl.JUvjGC(GHRyge.FlyUpKey.Value);
		bool flag2 = uTSOvl.JUvjGC(GHRyge.FlyDownKey.Value);
		if (!flag && !flag2)
		{
			_0SsSDu = true;
		}
		if (_0SsSDu)
		{
			float num = (flag ? 1f : 0f) - (flag2 ? 1f : 0f);
			Transform transform = ((Component)_7Xh12l.Rig).transform;
			transform.position += Vector3.up * num * GHRyge.FlySpeed.Value * Time.unscaledDeltaTime;
			Camera main = Camera.main;
			if ((UnityEngine.Object)(UnityEngine.Object)main != (UnityEngine.Object)null)
			{
				((Component)main).transform.position = ((Component)_7Xh12l.Rig).transform.position + Vector3.up;
			}
		}
	}

	private static bool ukEtRt()
	{
		bool flag = (uTSOvl.IsVR ? uTSOvl.gvSlvg((Hand)(GHRyge.BodyGunVrInput.Value / 6), (Btn)(GHRyge.BodyGunVrInput.Value % 6)) : uTSOvl.JUvjGC(GHRyge.BodyGunPcKey.Value));
		if (MainGUI.EditingControls)
		{
			_2AMwrA = false;
			return false;
		}
		if (!flag)
		{
			_2AMwrA = true;
		}
		return _2AMwrA & flag;
	}

	internal static void CP518f(bool AYWPND)
	{
		PuGPjG = true;
		GHRyge.LockRoom = AYWPND;
		string iuMYyM = _003CModule_003E.wmwAxPYhuHm("ÊéåíÔééë", 134);
		NetworkRunner? networkRunner = _7Xh12l.networkRunner;
		SHAK1l.sLtlhW(iuMYyM, (networkRunner != null) ? ((Il2CppObjectBase)networkRunner).Pointer : IntPtr.Zero, 0f, AYWPND);
	}

	private static void UygJ34()
	{
		if (PuGPjG)
		{
			string iuMYyM = _003CModule_003E.wmwAxPYhuHm("ÑòþöÏòòð", 157);
			NetworkRunner? networkRunner = _7Xh12l.networkRunner;
			SHAK1l.sLtlhW(iuMYyM, (networkRunner != null) ? ((Il2CppObjectBase)networkRunner).Pointer : IntPtr.Zero, 0f, GHRyge.LockRoom);
		}
	}

	internal static void ydwVmM()
	{
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		if (!aQSaaC.Valid)
		{
			return;
		}
		JPHZ9h();
		RnWCgO.Update();
		iBKVBt.ul3a04();
		UpdateWardrobeSwap();
		cEhqFo();
		zAYwYN();
		hDoyT0.Update();
		gBhp3n();
		Sd4lCK();
		NlkW1Q();
		o4km2T();
		pV6GqX();
		_0kDUkV();
		Uqs7F6();
		UygJ34();
		T5Q8sO();
		cwL6ME();
		Ef97sD();
		TaVq15();
		if (!_7Xh12l.InGame || (UnityEngine.Object)(UnityEngine.Object)_7Xh12l.Rig == (UnityEngine.Object)null)
		{
			return;
		}
		ASY0qv();
		_0eTwkR();
		_7Xh12l.Rig._speed = (GHRyge.Speedhack ? GHRyge.speed.Value : 6.5f);
		_7Xh12l.Rig._collider.enabled = !GHRyge.Noclip;
		if (GHRyge.SpazSabotages && GHRyge.IsHost)
		{
			_7Xh12l.sabotageManager.RPC_SendSabotageToAll(UnityEngine.Random.Range(0, 3), -1);
			_7Xh12l.sabotageManager.RPC_EndSabotage((bool)(false));
		}
		if (GHRyge.NoCooldowns && (float)_7Xh12l.Rig.PState.ActionCooldownRemaining != 0f)
		{
			_7Xh12l.killing.SetMaxCooldown(0);
		}
		if (GHRyge.BodyGun && GHRyge.IsHost && GHRyge.InGame && ukEtRt() && Time.time >= GHRyge.NextShootBody)
		{
			GHRyge.NextShootBody = Time.time + 0.08f;
			try
			{
				Camera main = Camera.main;
				if ((UnityEngine.Object)(UnityEngine.Object)main == (UnityEngine.Object)null)
				{
					return;
				}
				NetworkedBody val = KDEoUC(((Component)main).transform.position + ((Component)main).transform.forward * 0.5f - ((Component)main).transform.up * 0.5f, Quaternion.LookRotation(((Component)main).transform.forward, ((Component)main).transform.up));
				if ((UnityEngine.Object)(UnityEngine.Object)((val != null) ? ((Component)val).gameObject : null) == (UnityEngine.Object)null)
				{
					return;
				}
				Rigidbody val2 = ((Component)val).gameObject.AddComponent<Rigidbody>();
				SphereCollider val3 = ((Component)val).gameObject.AddComponent<SphereCollider>();
				val2.mass = 1f;
				val2.drag = 0f;
				val2.angularDrag = 0.05f;
				val2.interpolation = (RigidbodyInterpolation)1;
				val2.collisionDetectionMode = (CollisionDetectionMode)1;
				Physics.IgnoreCollision((Collider)(UnityEngine.Object)val3, _7Xh12l.Rig._collider);
				val2.AddForce(((Component)main).transform.forward * 2f, (ForceMode)1);
			}
			catch
			{
			}
		}
		jqeiWV();
		if (GHRyge.LagGun && (UnityEngine.Object)(UnityEngine.Object)iBKVBt.LockedPlayer != (UnityEngine.Object)null && Time.frameCount % 2 == 0)
		{
			NetworkObject val4 = B6pUvQ(((Component)_7Xh12l.Spawn.dummyPlayerPrefab).gameObject.GetComponent<NetworkObject>(), Vector3.zero, Quaternion.identity, 9, Tywp5b: true);
			if ((UnityEngine.Object)(UnityEngine.Object)val4 != (UnityEngine.Object)null)
			{
				PlayerRef val5 = (PlayerRef)(iBKVBt.LockedPlayer.PlayerId);
				HZPb7A.qUHoXm(val4, val5.RawEncoded);
				if (iBKVBt.LockedPlayer.PlayerId != _7Xh12l.Rig.PState.PlayerId)
				{
					((Component)val4).gameObject.SetActive(false);
				}
			}
			mmLw9N = (GHRyge.LagGun ? iBKVBt.LockedPlayer : null);
		}
		if (GHRyge.GameBreakGun && (UnityEngine.Object)(UnityEngine.Object)iBKVBt.LockedPlayer != (UnityEngine.Object)null)
		{
			for (int gb = 0; gb < 25; gb++)
			{
				NetworkObject val6 = B6pUvQ(((Component)_7Xh12l.Spawn.dummyPlayerPrefab).gameObject.GetComponent<NetworkObject>(), Vector3.zero, Quaternion.identity, 9, Tywp5b: true);
				if ((UnityEngine.Object)(UnityEngine.Object)val6 != (UnityEngine.Object)null)
				{
					PlayerRef val7 = (PlayerRef)(iBKVBt.LockedPlayer.PlayerId);
					HZPb7A.qUHoXm(val6, val7.RawEncoded);
					if (iBKVBt.LockedPlayer.PlayerId != _7Xh12l.Rig.PState.PlayerId)
					{
						((Component)val6).gameObject.SetActive(false);
					}
				}
			}
			mmLw9N = iBKVBt.LockedPlayer;
		}
		if (GHRyge.BreakTasks && (UnityEngine.Object)(UnityEngine.Object)_7Xh12l.Spawn != (UnityEngine.Object)null)
		{
			var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.LocomotionPlayer.TaskPlayer.RPC_InterruptTask();
			}
		}
		if (GHRyge.SpazCosmetics && Time.time >= GHRyge.NextPlayerCosmeticSpaz)
		{
			if (!GHRyge.CosmeticsCached)
			{
				g9dTVN.mD5Ynf();
			}
			PlayerState selectedPlayer = GHRyge.SelectedPlayer;
			if ((UnityEngine.Object)(UnityEngine.Object)selectedPlayer == (UnityEngine.Object)null || !(bool)(selectedPlayer.IsConnected) || GHRyge.Hats.Count == 0 || GHRyge.Hands.Count == 0 || GHRyge.Skins.Count == 0)
			{
				return;
			}
			GHRyge.NextPlayerCosmeticSpaz = Time.time + 0.12f;
			if (GHRyge.IsHost)
			{
				selectedPlayer.HatId = GHRyge.Hats[UnityEngine.Random.Range(0, GHRyge.Hats.Count)];
				selectedPlayer.HandsId = GHRyge.Hands[UnityEngine.Random.Range(0, GHRyge.Hands.Count)];
				selectedPlayer.SkinId = GHRyge.Skins[UnityEngine.Random.Range(0, GHRyge.Skins.Count)];
			}
			else
			{
				_7Xh12l.Rig.PState.LocomotionPlayer.RPC_ApplyElement(GHRyge.Hats[UnityEngine.Random.Range(0, GHRyge.Hats.Count)], selectedPlayer.PlayerId);
				_7Xh12l.Rig.PState.LocomotionPlayer.RPC_ApplyElement(GHRyge.Hands[UnityEngine.Random.Range(0, GHRyge.Hands.Count)], selectedPlayer.PlayerId);
				_7Xh12l.Rig.PState.LocomotionPlayer.RPC_ApplyElement(GHRyge.Skins[UnityEngine.Random.Range(0, GHRyge.Skins.Count)], selectedPlayer.PlayerId);
			}
		}
		if (GHRyge.SpazCosmeticsGun && (UnityEngine.Object)(UnityEngine.Object)iBKVBt.LockedPlayer != (UnityEngine.Object)null && Time.time >= GHRyge.NextPlayerCosmeticSpaz)
		{
			if (!GHRyge.CosmeticsCached)
			{
				g9dTVN.mD5Ynf();
			}
			if ((UnityEngine.Object)(UnityEngine.Object)iBKVBt.LockedPlayer == (UnityEngine.Object)null || !(bool)(iBKVBt.LockedPlayer.IsConnected) || GHRyge.Hats.Count == 0 || GHRyge.Hands.Count == 0 || GHRyge.Skins.Count == 0)
			{
				return;
			}
			GHRyge.NextPlayerCosmeticSpaz = Time.time + 0.12f;
			if (GHRyge.IsHost)
			{
				iBKVBt.LockedPlayer.HatId = GHRyge.Hats[UnityEngine.Random.Range(0, GHRyge.Hats.Count)];
				iBKVBt.LockedPlayer.HandsId = GHRyge.Hands[UnityEngine.Random.Range(0, GHRyge.Hands.Count)];
				iBKVBt.LockedPlayer.SkinId = GHRyge.Skins[UnityEngine.Random.Range(0, GHRyge.Skins.Count)];
			}
			else
			{
				_7Xh12l.Rig.PState.LocomotionPlayer.RPC_ApplyElement(GHRyge.Hats[UnityEngine.Random.Range(0, GHRyge.Hats.Count)], iBKVBt.LockedPlayer.PlayerId);
				_7Xh12l.Rig.PState.LocomotionPlayer.RPC_ApplyElement(GHRyge.Hands[UnityEngine.Random.Range(0, GHRyge.Hands.Count)], iBKVBt.LockedPlayer.PlayerId);
				_7Xh12l.Rig.PState.LocomotionPlayer.RPC_ApplyElement(GHRyge.Skins[UnityEngine.Random.Range(0, GHRyge.Skins.Count)], iBKVBt.LockedPlayer.PlayerId);
			}
		}
		if (GHRyge.SpazMyCosmetics && Time.time >= GHRyge.NextCosmeticSpaz)
		{
			if (!GHRyge.CosmeticsCached)
			{
				g9dTVN.mD5Ynf();
			}
			if (GHRyge.Hats.Count == 0 || GHRyge.Hands.Count == 0 || GHRyge.Skins.Count == 0)
			{
				return;
			}
			GHRyge.NextCosmeticSpaz = Time.time + 0.12f;
			PlayerState pState = _7Xh12l.Rig.PState;
			pState.LocomotionPlayer.RPC_ApplyElement(GHRyge.Hats[UnityEngine.Random.Range(0, GHRyge.Hats.Count)], pState.PlayerId);
			pState.LocomotionPlayer.RPC_ApplyElement(GHRyge.Hands[UnityEngine.Random.Range(0, GHRyge.Hands.Count)], pState.PlayerId);
			pState.LocomotionPlayer.RPC_ApplyElement(GHRyge.Skins[UnityEngine.Random.Range(0, GHRyge.Skins.Count)], pState.PlayerId);
		}
		if (GHRyge.LagAll)
		{
			if (!GHRyge.CosmeticsCached)
			{
				g9dTVN.mD5Ynf();
			}
			if (GHRyge.Hats.Count == 0 || GHRyge.Hands.Count == 0 || GHRyge.Skins.Count == 0)
			{
				return;
			}
			PlayerState pState2 = _7Xh12l.Rig.PState;
			for (int i = 0; i < 3; i++)
			{
				pState2.LocomotionPlayer.RPC_ApplyElement(GHRyge.Hats[UnityEngine.Random.Range(0, GHRyge.Hats.Count)], pState2.PlayerId);
				pState2.LocomotionPlayer.RPC_ApplyElement(GHRyge.Hands[UnityEngine.Random.Range(0, GHRyge.Hands.Count)], pState2.PlayerId);
				pState2.LocomotionPlayer.RPC_ApplyElement(GHRyge.Skins[UnityEngine.Random.Range(0, GHRyge.Skins.Count)], pState2.PlayerId);
			}
		}
		if (GHRyge.GameBreakAll)
		{
			if (!GHRyge.CosmeticsCached)
			{
				g9dTVN.mD5Ynf();
			}
			if (GHRyge.Hats.Count > 0 && GHRyge.Hands.Count > 0 && GHRyge.Skins.Count > 0)
			{
				PlayerState pStateGB = _7Xh12l.Rig.PState;
				for (int gb2 = 0; gb2 < 75; gb2++)
				{
					pStateGB.LocomotionPlayer.RPC_ApplyElement(GHRyge.Hats[UnityEngine.Random.Range(0, GHRyge.Hats.Count)], pStateGB.PlayerId);
					pStateGB.LocomotionPlayer.RPC_ApplyElement(GHRyge.Hands[UnityEngine.Random.Range(0, GHRyge.Hands.Count)], pStateGB.PlayerId);
					pStateGB.LocomotionPlayer.RPC_ApplyElement(GHRyge.Skins[UnityEngine.Random.Range(0, GHRyge.Skins.Count)], pStateGB.PlayerId);
				}
			}
		}
		if (GHRyge.SpazAllCosmetics && Time.time >= GHRyge.NextAllCosmeticSpaz)
		{
			if (!GHRyge.CosmeticsCached)
			{
				g9dTVN.mD5Ynf();
			}
			if (GHRyge.Hats.Count == 0 || GHRyge.Hands.Count == 0 || GHRyge.Skins.Count == 0)
			{
				return;
			}
			GHRyge.NextAllCosmeticSpaz = Time.time + 0.12f;
			var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
			while (enumerator.MoveNext())
			{
				PlayerState current = enumerator.Current;
				if (!((UnityEngine.Object)(UnityEngine.Object)current == (UnityEngine.Object)null))
				{
					if (GHRyge.IsHost)
					{
						current.HatId = GHRyge.Hats[UnityEngine.Random.Range(0, GHRyge.Hats.Count)];
						current.HandsId = GHRyge.Hands[UnityEngine.Random.Range(0, GHRyge.Hands.Count)];
						current.SkinId = GHRyge.Skins[UnityEngine.Random.Range(0, GHRyge.Skins.Count)];
					}
					else
					{
						_7Xh12l.Rig.PState.LocomotionPlayer.RPC_ApplyElement(GHRyge.Hats[UnityEngine.Random.Range(0, GHRyge.Hats.Count)], current.PlayerId);
						_7Xh12l.Rig.PState.LocomotionPlayer.RPC_ApplyElement(GHRyge.Hands[UnityEngine.Random.Range(0, GHRyge.Hands.Count)], current.PlayerId);
						_7Xh12l.Rig.PState.LocomotionPlayer.RPC_ApplyElement(GHRyge.Skins[UnityEngine.Random.Range(0, GHRyge.Skins.Count)], current.PlayerId);
					}
				}
			}
		}
		if (GHRyge.PlayerSpamChat && (UnityEngine.Object)(UnityEngine.Object)GHRyge.SelectedPlayer != (UnityEngine.Object)null && Time.time >= GHRyge.chatTimer1)
		{
			GHRyge.chatTimer1 = Time.time + 0.1f;
			gatV96(GHRyge.SelectedPlayer);
		}
		if (GHRyge.SpamChat && Time.time >= GHRyge.chatTimer2)
		{
			GHRyge.chatTimer2 = Time.time + 0.1f;
			gatV96(_7Xh12l.Rig.PState);
		}
		if (GHRyge.SpamSystemChat && Time.time >= GHRyge.chatTimer3)
		{
			GHRyge.chatTimer3 = Time.time + 0.1f;
			gatV96(_7Xh12l.Rig.PState, ig8Sm4: true);
		}
		if (GHRyge.SpamErrorChat && Time.time >= GHRyge.chatTimer4)
		{
			GHRyge.chatTimer4 = Time.time + 0.1f;
			gatV96(_7Xh12l.Rig.PState, ig8Sm4: false, BpGlfw: true);
		}
		if (GHRyge.AllSpamChat && Time.time >= GHRyge.chatTimer5)
		{
			GHRyge.chatTimer5 = Time.time + 0.25f;
			var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
			while (enumerator.MoveNext())
			{
				gatV96(enumerator.Current);
			}
		}
		if (GHRyge.BreakPlayerTasks && (UnityEngine.Object)(UnityEngine.Object)GHRyge.SelectedPlayer != (UnityEngine.Object)null)
		{
			GHRyge.SelectedPlayer.LocomotionPlayer.TaskPlayer.RPC_InterruptTask();
		}
		if ((!GHRyge.TwerkPlayer && !GHRyge.TwerkGun && !GHRyge.TwerkSelf && !GHRyge.TwerkAll) || !(Time.time >= GHRyge.twerkTimer))
		{
			return;
		}
		GHRyge.twerkTimer = Time.time + 0.2f;
		new HashSet<IntPtr>();
		if (GHRyge.TwerkAll)
		{
			SpawnManager? spawn = _7Xh12l.Spawn;
			if (((spawn != null) ? spawn.ActivePlayerStates : null) != null)
			{
				var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
				while (enumerator.MoveNext())
				{
					NetworkedLocomotionPlayer locomotionPlayer = enumerator.Current.LocomotionPlayer;
					if (locomotionPlayer != null)
					{
						locomotionPlayer.PlayAnim(_003CModule_003E.wmwAxPYhuHm("aF@LNFjMEF@WFG", 35));
					}
				}
			}
		}
		if (GHRyge.TwerkSelf)
		{
			XRRig? rig = _7Xh12l.Rig;
			if (rig != null)
			{
				NetworkedLocomotionPlayer locomotionPlayer2 = rig.PState.LocomotionPlayer;
				if (locomotionPlayer2 != null)
				{
					locomotionPlayer2.PlayAnim(_003CModule_003E.wmwAxPYhuHm("¶\u0091\u0097\u009b\u0099\u0091½\u009a\u0092\u0091\u0097\u0080\u0091\u0090", 244));
				}
			}
		}
		if (GHRyge.TwerkPlayer && (UnityEngine.Object)(UnityEngine.Object)GHRyge.SelectedPlayer != (UnityEngine.Object)null)
		{
			GHRyge.SelectedPlayer.LocomotionPlayer.PlayAnim(_003CModule_003E.wmwAxPYhuHm("NiocaiEbjioxih", 12));
		}
		if (GHRyge.TwerkGun && (UnityEngine.Object)(UnityEngine.Object)iBKVBt.LockedPlayer != (UnityEngine.Object)null)
		{
			iBKVBt.LockedPlayer.LocomotionPlayer.PlayAnim(_003CModule_003E.wmwAxPYhuHm("¡\u0086\u0080\u008c\u008e\u0086ª\u008d\u0085\u0086\u0080\u0097\u0086\u0087", 227));
		}
	}

	public static NetworkedBody? KDEoUC(Vector3 _6yOaAW, Quaternion bZz3GV)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		NetworkRunner? networkRunner = _7Xh12l.networkRunner;
		if (networkRunner != null && networkRunner.IsServer)
		{
			XRRig? rig = _7Xh12l.Rig;
			if (!((UnityEngine.Object)(UnityEngine.Object)((rig != null) ? rig.PState : null) == (UnityEngine.Object)null))
			{
				NetworkedBody bodyPrefab = _7Xh12l.Rig.PState.LocomotionPlayer._bodyPrefab;
				NetworkObject val = ((bodyPrefab != null) ? ((Component)bodyPrefab).GetComponent<NetworkObject>() : null);
				if ((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null)
				{
					return null;
				}
				NetworkObject val2 = B6pUvQ(val, _6yOaAW, bZz3GV, _7Xh12l.Rig.PState.PlayerId, Tywp5b: true);
				if (!((UnityEngine.Object)(UnityEngine.Object)val2 == (UnityEngine.Object)null))
				{
					return ((Component)val2).GetComponent<NetworkedBody>();
				}
				return null;
			}
		}
		return null;
	}

	public static NetworkObject? B6pUvQ(NetworkObject ILkCfY, Vector3 tJqSEb, Quaternion S0Qbh9, int gyRs2N, bool Tywp5b)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(UnityEngine.Object)ILkCfY == (UnityEngine.Object)null || (UnityEngine.Object)(UnityEngine.Object)_7Xh12l.networkRunner == (UnityEngine.Object)null)
		{
			return null;
		}
		try
		{
			NetworkObject val = _7Xh12l.networkRunner.Spawn(ILkCfY, new Il2CppSystem.Nullable<Vector3>(tJqSEb), new Il2CppSystem.Nullable<Quaternion>(S0Qbh9), new Il2CppSystem.Nullable<PlayerRef>((PlayerRef)(gyRs2N)), (Il2CppFusion.NetworkRunner.OnBeforeSpawned)null, new Il2CppSystem.Nullable<NetworkObjectPredictionKey>(ILkCfY.PredictedSpawn.Key), Tywp5b);
			GHRyge.CustomObjects.Add(val);
			return val;
		}
		catch
		{
			return null;
		}
	}

	private static void T5Q8sO()
	{
		PlayerState lockedPlayer = iBKVBt.LockedPlayer;
		if (GHRyge.KickGun && (UnityEngine.Object)(UnityEngine.Object)lockedPlayer != (UnityEngine.Object)null && (iBKVBt.Fired || (UnityEngine.Object)(UnityEngine.Object)lockedPlayer != (UnityEngine.Object)(UnityEngine.Object)mmLw9N))
		{
			tsmof4(lockedPlayer);
		}
		mmLw9N = (GHRyge.KickGun ? lockedPlayer : null);
	}

	private static void cwL6ME()
	{
		PlayerState lockedPlayer = iBKVBt.LockedPlayer;
		if (GHRyge.KickGunV2 && (UnityEngine.Object)(UnityEngine.Object)lockedPlayer != (UnityEngine.Object)null && (iBKVBt.Fired || (UnityEngine.Object)(UnityEngine.Object)lockedPlayer != (UnityEngine.Object)(UnityEngine.Object)mmLw9N))
		{
			o0A4GK(lockedPlayer);
		}
		mmLw9N = (GHRyge.KickGunV2 ? lockedPlayer : null);
	}

	private static void Ef97sD()
	{
		PlayerState lockedPlayer = iBKVBt.LockedPlayer;
		if (GHRyge.InvisGun && (UnityEngine.Object)(UnityEngine.Object)lockedPlayer != (UnityEngine.Object)null && (iBKVBt.Fired || (UnityEngine.Object)(UnityEngine.Object)lockedPlayer != (UnityEngine.Object)(UnityEngine.Object)mmLw9N) && !GHRyge.SettingPlayerInvis)
		{
			MelonCoroutines.Start(_0pL5D5.dP4ksm(lockedPlayer));
			iBKVBt.DKJVWh();
			iBKVBt.lUD6OO();
		}
		mmLw9N = (GHRyge.InvisGun ? lockedPlayer : null);
	}

	private static void TaVq15()
	{
		PlayerState lockedPlayer = iBKVBt.LockedPlayer;
		if (GHRyge.KillGun && (UnityEngine.Object)(UnityEngine.Object)lockedPlayer != (UnityEngine.Object)null && (iBKVBt.Fired || (UnityEngine.Object)(UnityEngine.Object)lockedPlayer != (UnityEngine.Object)(UnityEngine.Object)mmLw9N))
		{
			Ec6kxn(lockedPlayer, lockedPlayer);
		}
		mmLw9N = (GHRyge.KickGun ? lockedPlayer : null);
	}

	internal static void gW27rO()
	{
		var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
		while (enumerator.MoveNext())
		{
			PlayerState current = enumerator.Current;
			Ec6kxn(current, current);
		}
	}

	internal static void _4fLsZY()
	{
		var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
		while (enumerator.MoveNext())
		{
			PlayerState current = enumerator.Current;
			hwStPp(current, current);
		}
	}

	internal static void AavAZ3(PlayerState? _75y071, GameRole YLx9No, bool XoV0me = false, bool lwpvPq = false)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(UnityEngine.Object)_75y071 != (UnityEngine.Object)null && !XoV0me)
		{
			_7Xh12l.role.AlterPlayerRole(YLx9No, (PlayerRef)(_75y071.PlayerId));
		}
		else
		{
			if (!XoV0me)
			{
				return;
			}
			var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
			while (enumerator.MoveNext())
			{
				PlayerState current = enumerator.Current;
				if (lwpvPq && (int)gNaXUR(current) != 2)
				{
					_7Xh12l.role.AlterPlayerRole(YLx9No, (PlayerRef)(current.PlayerId));
				}
			}
		}
	}

	internal static void uhbDnZ(PlayerState xvHA9A)
	{
		if (GHRyge.PlayerRole.Value != 0)
		{
			if (!GHRyge.IsHost)
			{
				throw new System.InvalidOperationException(_003CModule_003E.wmwAxPYhuHm("\u001e0/<y\v65<y+<(,0+<*y16*-w", 89));
			}
			if (xvHA9A.IsSpawned && !((UnityEngine.Object)(UnityEngine.Object)_7Xh12l.role == (UnityEngine.Object)null))
			{
				AavAZ3(xvHA9A, (GameRole)GHRyge.PlayerRole.Value);
			}
		}
	}

	internal static GameRole gNaXUR(PlayerState qDqxL3)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		var enumerator = _7Xh12l.role.gameRoleToPlayerIds.GetEnumerator();
		while (enumerator.MoveNext())
		{
			var current = enumerator.Current;
			var enumerator2 = current.Value.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				int current2 = enumerator2.Current;
				if ((bool)(qDqxL3.IsConnected) && current2 == qDqxL3.PlayerId)
				{
					return current.Key;
				}
			}
		}
		return (GameRole)0;
	}

	internal static void LB0Yo7()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
		while (enumerator.MoveNext())
		{
			PlayerState current = enumerator.Current;
			current.IsAlive = (bool)(true);
			current._IsAlive = (bool)(true);
		}
	}

	internal static void LbPkW5()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
		while (enumerator.MoveNext())
		{
			PlayerState current = enumerator.Current;
			_7Xh12l.vote.RPC_Vote((PlayerRef)(current.PlayerId), default(RpcInfo));
		}
	}

	internal static void oeQJDb(PlayerState LSH9rJ)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
		while (enumerator.MoveNext())
		{
			PlayerState current = enumerator.Current;
			_7Xh12l.vote.RPC_Vote((PlayerRef)(LSH9rJ.PlayerId), (PlayerRef)(current.PlayerId), default(RpcInfo));
		}
	}

	internal static void SUn2J0()
	{
		var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.LocomotionPlayer.SpawnBody();
		}
	}

	internal static void Y1akx8()
	{
		var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
		while (enumerator.MoveNext())
		{
			PlayerState current = enumerator.Current;
			current.HatId = 98;
			current._HatId = 98;
		}
	}

	internal static void WxNyck(PlayerState ePmZea)
	{
		ePmZea.LocomotionPlayer.SpawnBody();
	}

	internal static void _99WqmG(PlayerState SEC85S, bool bPnweT)
	{
		spamBodiesTarget = (bPnweT ? SEC85S : null);
		IPFIfw = 0f;
		aol14c = false;
	}

	private static void Uqs7F6()
	{
		if ((UnityEngine.Object)(UnityEngine.Object)spamBodiesTarget == (UnityEngine.Object)null || !GHRyge.IsHost || Time.time < IPFIfw)
		{
			return;
		}
		IPFIfw = Time.time + 5f;
		if (!aol14c)
		{
			WxNyck(spamBodiesTarget);
			aol14c = true;
			return;
		}
		aol14c = false;
		NetworkedBody val = null;
		SpawnManager? spawn = _7Xh12l.Spawn;
		if (((spawn != null) ? spawn._networkedBodies : null) != null)
		{
			var enumerator = _7Xh12l.Spawn._networkedBodies.GetEnumerator();
			while (enumerator.MoveNext())
			{
				NetworkedBody current = enumerator.Current;
				if ((UnityEngine.Object)(UnityEngine.Object)current != (UnityEngine.Object)null)
				{
					val = current;
				}
			}
		}
		if (val != null)
		{
			val.RPC_ToggleBody(false);
		}
	}

	internal static void xoUYZL()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		Camera main = Camera.main;
		if (!((UnityEngine.Object)(UnityEngine.Object)main == (UnityEngine.Object)null))
		{
			NetworkedBody val = KDEoUC(((Component)main).transform.position + ((Component)main).transform.forward * 0.5f - ((Component)main).transform.up * 0.5f, Quaternion.LookRotation(((Component)main).transform.forward, ((Component)main).transform.up));
			if (!((UnityEngine.Object)(UnityEngine.Object)((val != null) ? ((Component)val).gameObject : null) == (UnityEngine.Object)null))
			{
				Rigidbody val2 = ((Component)val).gameObject.AddComponent<Rigidbody>();
				SphereCollider val3 = ((Component)val).gameObject.AddComponent<SphereCollider>();
				val2.mass = 1f;
				val2.drag = 0f;
				val2.angularDrag = 0.05f;
				val2.interpolation = (RigidbodyInterpolation)1;
				val2.collisionDetectionMode = (CollisionDetectionMode)1;
				Physics.IgnoreCollision((Collider)(UnityEngine.Object)val3, _7Xh12l.Rig._collider);
				val2.AddForce(((Component)main).transform.forward * 2f, (ForceMode)1);
			}
		}
	}

	internal static void PFz4b6(PlayerState l7RWu2)
	{
		if (!((UnityEngine.Object)(UnityEngine.Object)_7Xh12l.Rig == (UnityEngine.Object)null))
		{
			_7Xh12l.Rig.PState.HatId = l7RWu2.HatId;
			_7Xh12l.Rig.PState._HatId = l7RWu2.HatId;
			_7Xh12l.Rig.PState.HandsId = l7RWu2.HandsId;
			_7Xh12l.Rig.PState._HandsId = l7RWu2._HandsId;
			_7Xh12l.Rig.PState.SkinId = l7RWu2.SkinId;
			_7Xh12l.Rig.PState._SkinId = l7RWu2._SkinId;
			_7Xh12l.Rig.PState.LocomotionPlayer.RPC_ApplyElement(l7RWu2.HatId, _7Xh12l.Rig.PState.PlayerId);
			_7Xh12l.Rig.PState.LocomotionPlayer.RPC_ApplyElement(l7RWu2.HandsId, _7Xh12l.Rig.PState.PlayerId);
			_7Xh12l.Rig.PState.LocomotionPlayer.RPC_ApplyElement(l7RWu2.SkinId, _7Xh12l.Rig.PState.PlayerId);
			_7Xh12l.Rig.PState.LocomotionPlayer.RPC_ApplyElement(l7RWu2.HatId, _7Xh12l.Rig.PState.PlayerId);
			_7Xh12l.Rig.PState.LocomotionPlayer.RPC_ApplyElement(l7RWu2.HandsId, _7Xh12l.Rig.PState.PlayerId);
			_7Xh12l.Rig.PState.LocomotionPlayer.RPC_ApplyElement(l7RWu2.SkinId, _7Xh12l.Rig.PState.PlayerId);
			sfDcM0(_7Xh12l.Rig.PState, l7RWu2.NetworkName.Value);
		}
	}

	internal static void h9tGxB(GameTeam AYLJVi)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if ((int)AYLJVi == 0)
		{
			for (int i = 0; i < 50; i++)
			{
				_7Xh12l.Rig.PState.LocomotionPlayer.TaskPlayer._minigameManager.RPC_IncrementCompletedTasks();
				if (!_7Xh12l.gameState.InTaskState() && !_7Xh12l.gameState.InVotingState())
				{
					break;
				}
			}
		}
		else if (GHRyge.IsHost)
		{
			_7Xh12l.gameState.EndGame(AYLJVi);
		}
	}

	private static PlayerState? wardrobeSwapTarget;
	private static int savedHat, savedHands, savedSkin, savedColor;
	private static bool wardrobeSwapPending;
	private static bool wardrobeRestorePending;
	private static float wardrobeRestoreTime;

	internal static void StartWardrobeSwap(PlayerState target)
	{
		if ((UnityEngine.Object)(UnityEngine.Object)_7Xh12l.Rig == (UnityEngine.Object)null ||
		    (UnityEngine.Object)(UnityEngine.Object)_7Xh12l.customizationManager == (UnityEngine.Object)null)
			return;
		PlayerState me = _7Xh12l.Rig.PState;
		savedHat = me.HatId;
		savedHands = me.HandsId;
		savedSkin = me.SkinId;
		savedColor = me.ColorId;
		wardrobeSwapTarget = target;
		wardrobeSwapPending = true;
		_7Xh12l.customizationManager.FadeToWardrobe();
		XhuKLn.cG434o("[<color=cyan>WARDROBE</color>] Pick a cosmetic to swap onto " + target.NetworkName.Value);
	}

	internal static void UpdateWardrobeSwap()
	{
		if (wardrobeRestorePending && UnityEngine.Time.unscaledTime >= wardrobeRestoreTime)
		{
			wardrobeRestorePending = false;
			if ((UnityEngine.Object)(UnityEngine.Object)_7Xh12l.Rig != (UnityEngine.Object)null)
			{
				var loco = _7Xh12l.Rig.PState.LocomotionPlayer;
				var pid = _7Xh12l.Rig.PState.PlayerId;
				loco?.RPC_ApplyElement(savedHat, pid);
				loco?.RPC_ApplyElement(savedHands, pid);
				loco?.RPC_ApplyElement(savedSkin, pid);
			}
		}
		if (!wardrobeSwapPending || (UnityEngine.Object)(UnityEngine.Object)_7Xh12l.Rig == (UnityEngine.Object)null)
			return;
		PlayerState me = _7Xh12l.Rig.PState;
		bool changed = me.HatId != savedHat || me.HandsId != savedHands || me.SkinId != savedSkin || me.ColorId != savedColor;
		if (!changed)
			return;
		PlayerState target = wardrobeSwapTarget;
		if ((UnityEngine.Object)(UnityEngine.Object)target != (UnityEngine.Object)null)
		{
			var myLoco = me.LocomotionPlayer;
			if (me.HatId != savedHat && myLoco != null)
				myLoco.RPC_ApplyElement(me.HatId, target.PlayerId);
			if (me.HandsId != savedHands && myLoco != null)
				myLoco.RPC_ApplyElement(me.HandsId, target.PlayerId);
			if (me.SkinId != savedSkin && myLoco != null)
				myLoco.RPC_ApplyElement(me.SkinId, target.PlayerId);
			XhuKLn.cG434o("[<color=cyan>WARDROBE</color>] Swapped cosmetic onto " + target.NetworkName.Value);
		}
		me.LocomotionPlayer?.RPC_ApplyElement(savedHat, me.PlayerId);
		me.LocomotionPlayer?.RPC_ApplyElement(savedHands, me.PlayerId);
		me.LocomotionPlayer?.RPC_ApplyElement(savedSkin, me.PlayerId);
		wardrobeSwapPending = false;
		wardrobeSwapTarget = null;
		wardrobeRestorePending = true;
		wardrobeRestoreTime = UnityEngine.Time.unscaledTime + 0.8f;
	}

	internal static void _1cSp6V(PlayerState _9xBRAb)
	{
		if (!((UnityEngine.Object)(UnityEngine.Object)_7Xh12l.Rig == (UnityEngine.Object)null) && GHRyge.Hats.Count != 0 && GHRyge.Hands.Count != 0 && GHRyge.Skins.Count != 0)
		{
			_7Xh12l.Rig.PState.LocomotionPlayer.RPC_ApplyElement(_7Xh12l.Rig.PState.HatId, _9xBRAb.PlayerId);
			_7Xh12l.Rig.PState.LocomotionPlayer.RPC_ApplyElement(_7Xh12l.Rig.PState.HandsId, _9xBRAb.PlayerId);
			_7Xh12l.Rig.PState.LocomotionPlayer.RPC_ApplyElement(_7Xh12l.Rig.PState.SkinId, _9xBRAb.PlayerId);
		}
	}

	internal static void ZyRQYx()
	{
		if (!((UnityEngine.Object)(UnityEngine.Object)_7Xh12l.Spawn == (UnityEngine.Object)null))
		{
			var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
			while (enumerator.MoveNext())
			{
				_1cSp6V(enumerator.Current);
			}
		}
	}

	internal static void A1nPk7()
	{
		if (!DkCVQo && AutoUnlockCosmetics.Value && !GHRyge.Loading && !(Time.unscaledTime < cVX6gI))
		{
			cVX6gI = Time.unscaledTime + 2f;
			if (HlqfG1())
			{
				DkCVQo = true;
			}
		}
	}

	internal static bool HlqfG1()
	{
		CustomizationManager val = UnityEngine.Object.FindObjectOfType<CustomizationManager>(true);
		if ((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null)
		{
			return false;
		}
		var enumerator = val._elementCollection.AllCustomizationElements.GetEnumerator();
		while (enumerator.MoveNext())
		{
			CustomizationElement current = enumerator.Current;
			try
			{
				if (!(current.GetIl2CppType().Name != _003CModule_003E.wmwAxPYhuHm("ëÝÛÜÇÅÁÒÉÜÁÇÆéÌÌçÆáÜÍÅ", 168)))
				{
					CustomizationAddOnItem val2 = ((Il2CppObjectBase)current).Cast<CustomizationAddOnItem>();
					if (val2._CheckEntitlement)
					{
						val2._CheckEntitlement = false;
						((CustomizationElement)val2).IsLocked = false;
					}
				}
			}
			catch
			{
			}
		}
		return true;
	}

	internal static void tsmof4(PlayerState VGganO)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (GHRyge.IsHost)
		{
			_7Xh12l.moderation.RPC_KickPlayer((PlayerRef)(VGganO.PlayerId));
			return;
		}
		var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
		while (enumerator.MoveNext())
		{
			PlayerState current = enumerator.Current;
			_7Xh12l.moderation.RPC_KickVote(current.PlayerId, VGganO.PlayerId);
		}
	}

	internal static void TELQc0()
	{
		var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
		while (enumerator.MoveNext())
		{
			PlayerState current = enumerator.Current;
			if (!((UnityEngine.Object)(UnityEngine.Object)current == (UnityEngine.Object)(UnityEngine.Object)_7Xh12l.Rig.PState) && current.PlayerId != 9)
			{
				tsmof4(current);
			}
		}
	}

	internal static void Ec6kxn(PlayerState CsaacB, PlayerState VAMMIf)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (GHRyge.IsHost)
		{
			_7Xh12l.killing.KillPlayer(_7Xh12l.peer, CsaacB, (PlayerRef)(VAMMIf.PlayerId), false);
			return;
		}
		var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
		while (enumerator.MoveNext())
		{
			PlayerState current = enumerator.Current;
			_7Xh12l.killing.RPC_TargetedAction((PlayerRef)(CsaacB.PlayerId), (PlayerRef)(current.PlayerId), 0);
		}
	}

	internal static void hwStPp(PlayerState iRhiGp, PlayerState TAeFoE)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (GHRyge.IsHost)
		{
			_7Xh12l.killing.InfectPlayer(iRhiGp, (PlayerRef)(TAeFoE.PlayerId), (GameRole)4, _7Xh12l.peer);
			return;
		}
		var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
		while (enumerator.MoveNext())
		{
			PlayerState current = enumerator.Current;
			_7Xh12l.killing.RPC_TargetedAction((PlayerRef)(iRhiGp.PlayerId), (PlayerRef)(current.PlayerId), 1);
		}
	}

	private static void gatV96(PlayerState OI4i7o, bool ig8Sm4 = false, bool BpGlfw = false)
	{
		xFR2yC(OI4i7o, g9dTVN.tTdqDH(ig8Sm4, ig8Sm4, BpGlfw));
	}

	internal static void xFR2yC(PlayerState C7fYVe, int[] koX1aL)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(UnityEngine.Object)C7fYVe != (UnityEngine.Object)null && (UnityEngine.Object)(UnityEngine.Object)_7Xh12l.chatManager != (UnityEngine.Object)null)
		{
			_7Xh12l.chatManager.RPC_Chat((PlayerRef)(C7fYVe.PlayerId), (Il2CppStructArray<int>)(koX1aL));
		}
	}

	internal static void _5XyM1X()
	{
		foreach (Vent item in UnityEngine.Object.FindObjectsOfType<Vent>())
		{
			item.RPC_StartVentAnimation();
		}
	}

	internal static void EPUkI2(PlayerState bACfxH, PlayerState? _0kOiLC = null)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(UnityEngine.Object)_0kOiLC == (UnityEngine.Object)null)
		{
			_7Xh12l.vote.RPC_CallVote((PlayerRef)(bACfxH.PlayerId), (bool)(false), default(RpcInfo));
		}
		else
		{
			_7Xh12l.vote.RPC_CallVote(bACfxH.PlayerId, (PlayerRef)(_0kOiLC.PlayerId), (bool)(false), default(RpcInfo));
		}
	}

	internal static void if05rC()
	{
		if (!((UnityEngine.Object)(UnityEngine.Object)_7Xh12l.Rig == (UnityEngine.Object)null) && !GHRyge.IsJumping)
		{
			GHRyge.IsJumping = true;
			MelonCoroutines.Start(Run());
		}
		static IEnumerator Run()
		{
			float StartY = Mathf.Max(0f, ((Component)_7Xh12l.Rig).transform.position.y);
			float Elapsed = 0f;
			Camera Camera = Camera.main ?? _7Xh12l.Rig.Camera;
			while (Elapsed < 0.8f && (UnityEngine.Object)(UnityEngine.Object)_7Xh12l.Rig != (UnityEngine.Object)null)
			{
				Elapsed += Time.unscaledDeltaTime;
				float num = Mathf.Clamp01(Elapsed / 0.8f);
				Vector3 position = ((Component)_7Xh12l.Rig).transform.position;
				position.y = StartY + 6f * num * (1f - num);
				((Component)_7Xh12l.Rig).transform.position = position;
				if ((UnityEngine.Object)(UnityEngine.Object)Camera != (UnityEngine.Object)null)
				{
					((Component)Camera).transform.position = position + Vector3.up;
				}
				yield return null;
			}
			if ((UnityEngine.Object)(UnityEngine.Object)_7Xh12l.Rig != (UnityEngine.Object)null)
			{
				Vector3 position2 = ((Component)_7Xh12l.Rig).transform.position;
				position2.y = StartY;
				((Component)_7Xh12l.Rig).transform.position = position2;
				if ((UnityEngine.Object)(UnityEngine.Object)Camera != (UnityEngine.Object)null)
				{
					((Component)Camera).transform.position = position2 + Vector3.up;
				}
			}
			GHRyge.IsJumping = false;
		}
	}

	internal static void fjzYCI()
	{
		foreach (NetworkObject customObject in GHRyge.CustomObjects)
		{
			_7Xh12l.networkRunner.Despawn(customObject, false);
		}
		var enumerator2 = _7Xh12l.Spawn._networkedBodies.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			enumerator2.Current.RPC_ToggleBody(false);
		}
	}

	internal static void sfDcM0(PlayerState? I2pEHz, string? HG1nnW)
	{
		if ((UnityEngine.Object)(UnityEngine.Object)I2pEHz == (UnityEngine.Object)null || string.IsNullOrEmpty(HG1nnW))
		{
			return;
		}
		if (GHRyge.IsHost)
		{
			I2pEHz.SetNetworkName(HG1nnW, false);
			return;
		}
		NetworkedLocomotionPlayer locomotionPlayer = I2pEHz.LocomotionPlayer;
		if (locomotionPlayer != null)
		{
			locomotionPlayer.RPC_SetNetworkName(HG1nnW);
		}
	}

	internal static void J4tp66()
	{
		string value = GHRyge.SSAllNames.Value;
		if (!string.IsNullOrEmpty(value) && !((UnityEngine.Object)(UnityEngine.Object)_7Xh12l.Spawn == (UnityEngine.Object)null))
		{
			var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
			while (enumerator.MoveNext())
			{
				sfDcM0(enumerator.Current, value);
			}
		}
	}

	internal static void jndc2S(bool xhBpO3)
	{
		GHRyge.CrashAll = xhBpO3;
		gJBTlY = null;
		MhHEjV = 0f;
		if (!xhBpO3)
		{
			SHAK1l.sLtlhW(_003CModule_003E.wmwAxPYhuHm("o^M_Dm@@", 44), (IntPtr)0, 0f, _1bsOIC: false);
		}
	}

	private static void _0eTwkR()
	{
		if (GHRyge.CrashAll)
		{
			if ((UnityEngine.Object)(UnityEngine.Object)gJBTlY == (UnityEngine.Object)null && Time.unscaledTime >= MhHEjV)
			{
				MhHEjV = Time.unscaledTime + 1f;
				GameObject val = GameObject.Find(_003CModule_003E.wmwAxPYhuHm("½\u009a\u0080\u0091\u0086\u0095\u0097\u0080\u009d\u009b\u009a·\u009b\u0099\u0084\u009b\u009a\u0091\u009a\u0080\u0087", 244));
				gJBTlY = ((val != null) ? val.GetComponent<GlobalRPCCaller>() : null);
			}
			if (!((UnityEngine.Object)(UnityEngine.Object)gJBTlY == (UnityEngine.Object)null) && !SHAK1l.sLtlhW(_003CModule_003E.wmwAxPYhuHm("Çöå÷ìÅèè", 132), ((Il2CppObjectBase)gJBTlY).Pointer))
			{
				jndc2S(xhBpO3: false);
			}
		}
	}

	internal static void o0A4GK(PlayerState EhxPvH)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		SimulationPatch.SendTo((PlayerRef)(EhxPvH.PlayerId), () =>
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			_7Xh12l.chatManager.RPC_Chat((PlayerRef)(EhxPvH.PlayerId), new Il2CppStructArray<int>(new int[1] { 1 }));
		});
	}

	internal static void ODOxAh()
	{
		if (!fullbrightEnabled)
		{
			return;
		}
		foreach (FogHelper item in UnityEngine.Object.FindObjectsOfType<FogHelper>())
		{
			if (!fullbrightFogs.ContainsKey(((UnityEngine.Object)item).GetInstanceID()))
			{
				item.SetFogDensity(item.MostRecentDensity);
			}
		}
	}

	internal static void EOePcT(bool pF1mGG)
	{
		fullbrightEnabled = pF1mGG;
		if (pF1mGG)
		{
			ODOxAh();
			return;
		}
		if ((UnityEngine.Object)(UnityEngine.Object)LCJXAX != (UnityEngine.Object)null)
		{
			((UnityEngine.Behaviour)LCJXAX).enabled = false;
			UnityEngine.Object.Destroy((UnityEngine.Object)(UnityEngine.Object)((Component)LCJXAX).gameObject);
		}
		LCJXAX = null;
		foreach (var value in fullbrightFogs.Values)
		{
			if ((UnityEngine.Object)(UnityEngine.Object)value.Fog != (UnityEngine.Object)null)
			{
				value.Fog.SetFogDensity(value.Density);
			}
		}
		fullbrightFogs.Clear();
	}

	internal static void JPHZ9h()
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (!fullbrightEnabled)
		{
			return;
		}
		Camera main = Camera.main;
		if (!((UnityEngine.Object)(UnityEngine.Object)main == (UnityEngine.Object)null))
		{
			if ((UnityEngine.Object)(UnityEngine.Object)LCJXAX == (UnityEngine.Object)null)
			{
				LCJXAX = new GameObject(_003CModule_003E.wmwAxPYhuHm("qNEB_C\vm^GGIYBLC_", 43)).AddComponent<Light>();
				LCJXAX.type = (LightType)2;
				LCJXAX.range = 1000f;
				LCJXAX.intensity = 2f;
				LCJXAX.color = Color.white;
				LCJXAX.shadows = (LightShadows)0;
				LCJXAX.renderMode = (LightRenderMode)1;
			}
			((Component)LCJXAX).transform.position = ((Component)main).transform.position;
			LCJXAX.cullingMask = main.cullingMask;
		}
	}

	internal static void j62YIy(PlayerState? qr4PRz, bool nB7xA5 = false, string _2ZrF8L = "")
	{
		if ((UnityEngine.Object)(UnityEngine.Object)_7Xh12l.minigameManager == (UnityEngine.Object)null)
		{
			return;
		}
		if (nB7xA5)
		{
			if ((UnityEngine.Object)(UnityEngine.Object)_7Xh12l.Spawn != (UnityEngine.Object)null)
			{
				var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
				while (enumerator.MoveNext())
				{
					j62YIy(enumerator.Current, nB7xA5: false, _2ZrF8L);
				}
			}
		}
		else if (!((UnityEngine.Object)(UnityEngine.Object)qr4PRz == (UnityEngine.Object)null))
		{
			if (string.IsNullOrEmpty(_2ZrF8L))
			{
				_7Xh12l.minigameManager.RPC_RequestPowerUp(qr4PRz.PlayerId);
			}
			else
			{
				_7Xh12l.minigameManager.RPC_RequestSpecificPowerUp(qr4PRz.PlayerId, _2ZrF8L);
			}
		}
	}

	internal static void QurWlp()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		if (!((UnityEngine.Object)(UnityEngine.Object)_7Xh12l.Rig == (UnityEngine.Object)null))
		{
			MinigamePlayer taskPlayer = _7Xh12l.Rig.PState.LocomotionPlayer.TaskPlayer;
			if ((int)taskPlayer._roleManager._availableRoles.GetRoleData(_7Xh12l.Rig.PState.KnownGameRole).Team != 2)
			{
				taskPlayer.AutoCompleteRemainingTasks(true, true);
				taskPlayer.UpdateTaskList();
			}
		}
	}

	internal static void cEhqFo()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		iBKVBt.NoLock = TeleportGunOn;
		if (!iBKVBt.Fired)
		{
			return;
		}
		PlayerState lockedPlayer = iBKVBt.LockedPlayer;
		if (PowerupGunOn && (UnityEngine.Object)(UnityEngine.Object)lockedPlayer != (UnityEngine.Object)null)
		{
			j62YIy(lockedPlayer);
		}
		if (TeleportGunOn)
		{
			XRRig? rig = _7Xh12l.Rig;
			if (rig != null)
			{
				rig.Teleport(iBKVBt.HitPoint + Vector3.up, ((Component)rig).transform.rotation, false, true, false);
			}
		}
		if (SnailGunOn && (UnityEngine.Object)(UnityEngine.Object)lockedPlayer != (UnityEngine.Object)null)
		{
			lJ4h8S(lockedPlayer);
		}
		if (VoteGunOn && (UnityEngine.Object)(UnityEngine.Object)lockedPlayer != (UnityEngine.Object)null)
		{
			_1k8wCa(lockedPlayer);
		}
	}

	internal static void _9mjC3A(PlayerState? XeiE9e)
	{
		MinigameManager minigameManager = _7Xh12l.minigameManager;
		UnityEngine.Object obj;
		if (XeiE9e == null)
		{
			obj = null;
		}
		else
		{
			NetworkedLocomotionPlayer locomotionPlayer = XeiE9e.LocomotionPlayer;
			obj = ((locomotionPlayer != null) ? locomotionPlayer.TaskPlayer : null);
		}
		MinigamePlayer val = (MinigamePlayer)obj;
		if (!((UnityEngine.Object)(UnityEngine.Object)minigameManager == (UnityEngine.Object)null) && !((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null))
		{
			Il2CppArrayBase<MinigameConsole> val2 = UnityEngine.Object.FindObjectsOfType<MinigameConsole>(true);
			for (int i = 0; i < val2.Length; i++)
			{
				minigameManager.AssignTask(val, i, false);
			}
		}
	}

	internal static void T18g83()
	{
		SpawnManager? spawn = _7Xh12l.Spawn;
		var val = ((spawn != null) ? spawn.ActivePlayerStates : null);
		if (val != null)
		{
			var enumerator = val.GetEnumerator();
			while (enumerator.MoveNext())
			{
				_9mjC3A(enumerator.Current);
			}
		}
	}

	internal static void mfhUNx(PlayerState? dkgwlv)
	{
		XRRig? rig = _7Xh12l.Rig;
		PlayerState val = ((rig != null) ? rig.PState : null);
		if ((UnityEngine.Object)(UnityEngine.Object)dkgwlv == (UnityEngine.Object)null || (UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null)
		{
			return;
		}
		g9dTVN.mD5Ynf();
		if (GHRyge.Hats.Count != 0 && GHRyge.Skins.Count != 0 && GHRyge.Hands.Count != 0)
		{
			int num = GHRyge.Hats[UnityEngine.Random.Range(0, GHRyge.Hats.Count)];
			int num2 = GHRyge.Skins[UnityEngine.Random.Range(0, GHRyge.Skins.Count)];
			int num3 = GHRyge.Hands[UnityEngine.Random.Range(0, GHRyge.Hands.Count)];
			if (GHRyge.IsHost)
			{
				dkgwlv.HatId = num;
				dkgwlv.SkinId = num2;
				dkgwlv.HandsId = num3;
			}
			NetworkedLocomotionPlayer locomotionPlayer = val.LocomotionPlayer;
			locomotionPlayer.RPC_ApplyElement(num, dkgwlv.PlayerId);
			locomotionPlayer.RPC_ApplyElement(num2, dkgwlv.PlayerId);
			locomotionPlayer.RPC_ApplyElement(num3, dkgwlv.PlayerId);
		}
	}

	internal static void Bs8Erl()
	{
		SpawnManager? spawn = _7Xh12l.Spawn;
		var val = ((spawn != null) ? spawn.ActivePlayerStates : null);
		if (val != null)
		{
			var enumerator = val.GetEnumerator();
			while (enumerator.MoveNext())
			{
				mfhUNx(enumerator.Current);
			}
		}
	}

	private static void stjmdd(GameObject _5tYzIw)
	{
		foreach (Animator componentsInChild in _5tYzIw.GetComponentsInChildren<Animator>())
		{
			((UnityEngine.Behaviour)componentsInChild).enabled = false;
		}
		foreach (Collider componentsInChild2 in _5tYzIw.GetComponentsInChildren<Collider>())
		{
			componentsInChild2.enabled = false;
		}
		foreach (Rigidbody componentsInChild3 in _5tYzIw.GetComponentsInChildren<Rigidbody>())
		{
			componentsInChild3.useGravity = false;
			componentsInChild3.isKinematic = true;
			componentsInChild3.detectCollisions = false;
		}
	}

	private static NetworkedBody? w3JeVF(Vector3 b5WsRc)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		NetworkedBody val = KDEoUC(b5WsRc, Quaternion.identity);
		if ((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null)
		{
			return null;
		}
		NetworkObject component = ((Component)val).GetComponent<NetworkObject>();
		if ((UnityEngine.Object)(UnityEngine.Object)component != (UnityEngine.Object)null)
		{
			GHRyge.CustomObjects.Add(component);
		}
		val.RPC_ToggleBody(true);
		stjmdd(((Component)val).gameObject);
		return val;
	}

	internal static NetworkObject? nZqqb4(NetworkRunner Fnff4z, NetworkObject fvEKRH, Vector3 Az6jgq, Quaternion f7hupi, int _3QpwJn)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		PlayerRef val = (PlayerRef)(_3QpwJn);
		NetworkObject val2 = B6pUvQ(fvEKRH, Az6jgq, f7hupi, val.RawEncoded, Tywp5b: true);
		NetworkedBody val3 = ((val2 != null) ? ((Component)val2).GetComponent<NetworkedBody>() : null);
		if ((UnityEngine.Object)(UnityEngine.Object)val2 == (UnityEngine.Object)null || (UnityEngine.Object)(UnityEngine.Object)val3 == (UnityEngine.Object)null)
		{
			if ((UnityEngine.Object)(UnityEngine.Object)val2 != (UnityEngine.Object)null)
			{
				Fnff4z.Despawn(val2, false);
			}
			return null;
		}
		GHRyge.CustomObjects.Add(val2);
		val3.Init((PlayerRef)(_3QpwJn), false);
		val3.RPC_ToggleBody(true);
		((Component)val3).gameObject.layer = 0;
		stjmdd(((Component)val3).gameObject);
		return val2;
	}

	internal static void uFijIq(NetworkRunner? wWevAI, NetworkObject yT1vt5)
	{
		GHRyge.CustomObjects.Remove(yT1vt5);
		if ((UnityEngine.Object)(UnityEngine.Object)yT1vt5 != (UnityEngine.Object)null && (UnityEngine.Object)(UnityEngine.Object)wWevAI != (UnityEngine.Object)null && wWevAI.IsRunning && yT1vt5.HasStateAuthority)
		{
			wWevAI.Despawn(yT1vt5, false);
		}
	}

	internal static void lJ4h8S(PlayerState? pOWSJq)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		XRRig rig = _7Xh12l.Rig;
		if (!((UnityEngine.Object)(UnityEngine.Object)((pOWSJq != null) ? pOWSJq.LocomotionPlayer : null) == (UnityEngine.Object)null) && !((UnityEngine.Object)(UnityEngine.Object)rig == (UnityEngine.Object)null) && !((UnityEngine.Object)(UnityEngine.Object)pOWSJq == (UnityEngine.Object)(UnityEngine.Object)rig.PState))
		{
			NetworkedBody val = w3JeVF(((Component)rig).transform.position + ((Component)rig).transform.forward * 3f);
			if (!((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null))
			{
				EXSFlB.Add(new SnailUnit
				{
					Body = val,
					Target = pOWSJq
				});
			}
		}
	}

	internal static void mJOB6M()
	{
		SpawnManager? spawn = _7Xh12l.Spawn;
		var val = ((spawn != null) ? spawn.ActivePlayerStates : null);
		if (val != null)
		{
			var enumerator = val.GetEnumerator();
			while (enumerator.MoveNext())
			{
				lJ4h8S(enumerator.Current);
			}
		}
	}

	internal static void BMf76e()
	{
		foreach (SnailUnit item in EXSFlB)
		{
			oonnRj(item.Body);
		}
		EXSFlB.Clear();
	}

	internal static void NlkW1Q()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		float deltaTime = Time.deltaTime;
		for (int num = EXSFlB.Count - 1; num >= 0; num--)
		{
			SnailUnit snailUnit = EXSFlB[num];
			Transform val = (((UnityEngine.Object)(UnityEngine.Object)snailUnit.Body == (UnityEngine.Object)null) ? null : ((Component)snailUnit.Body).transform);
			if ((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null || (UnityEngine.Object)(UnityEngine.Object)snailUnit.Target.LocomotionPlayer == (UnityEngine.Object)null)
			{
				oonnRj(snailUnit.Body);
				EXSFlB.RemoveAt(num);
			}
			else
			{
				Vector3 rigidbodyPosition = snailUnit.Target.LocomotionPlayer.RigidbodyPosition;
				Vector3 val2 = rigidbodyPosition - val.position;
				if (val2.sqrMagnitude > 0.0001f)
				{
					val.rotation = Quaternion.LookRotation(val2);
				}
				val.position = Vector3.MoveTowards(val.position, rigidbodyPosition, SnailSpeed.Value * deltaTime);
				Vector3 val3 = val.position - rigidbodyPosition;
				if (!(val3.sqrMagnitude > 1f))
				{
					Ec6kxn(snailUnit.Target, snailUnit.Target);
					oonnRj(snailUnit.Body);
					EXSFlB.RemoveAt(num);
				}
			}
		}
	}

	internal static void _1k8wCa(PlayerState ZqOvIj)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		GameStateManager gameState = _7Xh12l.gameState;
		VoteManager vote = _7Xh12l.vote;
		SpawnManager? spawn = _7Xh12l.Spawn;
		var val = ((spawn != null) ? spawn.ActivePlayerStates : null);
		if (!((UnityEngine.Object)(UnityEngine.Object)gameState == (UnityEngine.Object)null) && !((UnityEngine.Object)(UnityEngine.Object)vote == (UnityEngine.Object)null) && val != null && gameState.InVotingState())
		{
			var enumerator = val.GetEnumerator();
			while (enumerator.MoveNext())
			{
				PlayerState current = enumerator.Current;
				vote.RPC_Vote((PlayerRef)(ZqOvIj.PlayerId), (PlayerRef)(current.PlayerId), default(RpcInfo));
			}
		}
	}

	internal static void kPcuUY(bool dwOlr7)
	{
		if (dwOlr7)
		{
			NetworkRunner? networkRunner = _7Xh12l.networkRunner;
			if (networkRunner == null || !networkRunner.IsServer)
			{
				return;
			}
			XRRig? rig = _7Xh12l.Rig;
			if ((UnityEngine.Object)(UnityEngine.Object)((rig != null) ? rig.PState : null) == (UnityEngine.Object)null)
			{
				return;
			}
		}
		VniKjv();
		JZuHOR = dwOlr7;
		wQw3Up = 0f;
	}

	internal static void VniKjv()
	{
		foreach (var item2 in e5iJ9E)
		{
			NetworkObject item = item2.Obj;
			uFijIq(_6Levye, item);
		}
		e5iJ9E.Clear();
		nQiF2U = null;
	}

	internal static void zAYwYN()
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Expected Obj, but got Unknown
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_0669: Unknown result type (might be due to invalid IL or missing references)
		//IL_0675: Unknown result type (might be due to invalid IL or missing references)
		NetworkRunner networkRunner = _7Xh12l.networkRunner;
		XRRig rig = _7Xh12l.Rig;
		if ((UnityEngine.Object)(UnityEngine.Object)networkRunner != (UnityEngine.Object)(UnityEngine.Object)_6Levye || (UnityEngine.Object)(UnityEngine.Object)networkRunner == (UnityEngine.Object)null || !networkRunner.IsRunning || !networkRunner.IsServer || !_7Xh12l.InGame)
		{
			if (e5iJ9E.Count > 0)
			{
				VniKjv();
			}
			_6Levye = networkRunner;
		}
		if (!JZuHOR || (UnityEngine.Object)(UnityEngine.Object)networkRunner == (UnityEngine.Object)null || !networkRunner.IsServer || !_7Xh12l.InGame || (UnityEngine.Object)(UnityEngine.Object)((rig != null) ? rig.PState : null) == (UnityEngine.Object)null)
		{
			return;
		}
		float valueOrDefault = nQiF2U.GetValueOrDefault();
		if (!nQiF2U.HasValue)
		{
			valueOrDefault = ((Component)rig).transform.position.y + 3.5f;
			nQiF2U = valueOrDefault;
		}
		(NetworkObject, Rigidbody)[] array = e5iJ9E.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			(NetworkObject, Rigidbody) item = array[i];
			if ((UnityEngine.Object)(UnityEngine.Object)item.Item1 == (UnityEngine.Object)null)
			{
				e5iJ9E.Remove(item);
				continue;
			}
			Vector3 position = item.Item2.position;
			if (!(position.y + 0.25f <= nQiF2U))
			{
				position.y = nQiF2U.Value - 0.25f;
				item.Item2.position = position;
				Vector3 velocity = item.Item2.velocity;
				if (velocity.y > 0f)
				{
					velocity.y = 0f - velocity.y;
				}
				item.Item2.velocity = velocity;
			}
		}
		if (Time.time < wQw3Up)
		{
			return;
		}
		wQw3Up = Time.time + 0.15f;
		Camera main = Camera.main;
		UnityEngine.Object obj;
		if (rig.PState.Is3DPlayer)
		{
			obj = null;
		}
		else
		{
			XRHand rightHand = rig.RightHand;
			obj = ((rightHand != null) ? ((Component)rightHand).transform : null);
		}
		Transform val = (Transform)obj;
		Transform val2;
		if ((UnityEngine.Object)(UnityEngine.Object)val != (UnityEngine.Object)null)
		{
			val2 = val;
		}
		else
		{
			val2 = ((main != null) ? ((Component)main).transform : null);
		}
		NetworkedLocomotionPlayer locomotionPlayer = rig.PState.LocomotionPlayer;
		UnityEngine.Object obj2;
		if (locomotionPlayer == null)
		{
			obj2 = null;
		}
		else
		{
			NetworkedBody bodyPrefab = locomotionPlayer._bodyPrefab;
			obj2 = ((bodyPrefab != null) ? ((Component)bodyPrefab).GetComponent<NetworkObject>() : null);
		}
		NetworkObject val3 = (NetworkObject)obj2;
		if ((UnityEngine.Object)(UnityEngine.Object)val2 == (UnityEngine.Object)null || (UnityEngine.Object)(UnityEngine.Object)val3 == (UnityEngine.Object)null)
		{
			return;
		}
		Quaternion val4 = Quaternion.AngleAxis(UnityEngine.Random.Range(0f, 360f), Vector3.up);
		Vector3 val5 = Vector3.ProjectOnPlane(val2.forward, Vector3.up);
		Vector3 val6 = val4 * val5.normalized;
		if (val6.sqrMagnitude < 0.001f)
		{
			val6 = Vector3.forward;
		}
		Quaternion val7 = Quaternion.LookRotation(val6, Vector3.up) * Quaternion.Euler(90f, 0f, 0f);
		Vector3 val8 = val2.position + val6 * 0.65f;
		val8.y = Mathf.Min(val8.y, nQiF2U.Value - 0.5f);
		foreach (Collider hit in (Il2CppArrayBase<Collider>)(object)Physics.OverlapSphere(val8, 0.25f, -5, (QueryTriggerInteraction)1))
		{
			if ((UnityEngine.Object)(UnityEngine.Object)hit != (UnityEngine.Object)null && !((Component)hit).transform.IsChildOf(((Component)rig).transform) && !((Component)hit).transform.IsChildOf(((Component)locomotionPlayer).transform) && !e5iJ9E.Any(((NetworkObject Obj, Rigidbody Rb) tuple) => (UnityEngine.Object)(UnityEngine.Object)hit.attachedRigidbody == (UnityEngine.Object)(UnityEngine.Object)tuple.Rb))
			{
				return;
			}
		}
		if (e5iJ9E.Count >= 50)
		{
			uFijIq(networkRunner, e5iJ9E[0].Obj);
			e5iJ9E.RemoveAt(0);
		}
		Vector3 tJqSEb = val8;
		PlayerRef val9 = (PlayerRef)(rig.PState.PlayerId);
		NetworkObject val10 = B6pUvQ(val3, tJqSEb, val7, val9.RawEncoded, Tywp5b: true);
		NetworkedBody val11 = ((val10 != null) ? ((Component)val10).GetComponent<NetworkedBody>() : null);
		if ((UnityEngine.Object)(UnityEngine.Object)val11 == (UnityEngine.Object)null)
		{
			if ((UnityEngine.Object)(UnityEngine.Object)val10 != (UnityEngine.Object)null)
			{
				networkRunner.Despawn(val10, false);
			}
			return;
		}
		PlayerState val12 = (GHRyge.SchizoBodiesV1 ? GHRyge.SchizoBodyTarget : null);
		if ((UnityEngine.Object)(UnityEngine.Object)val12 != (UnityEngine.Object)null)
		{
			int[] array2 = new int[1];
			val9 = (PlayerRef)(val12.PlayerId);
			array2[0] = val9.RawEncoded;
			HZPb7A.qUHoXm(val10, array2);
		}
		GHRyge.CustomObjects.Add(val10);
		val11.Init((PlayerRef)(rig.PState.PlayerId), false);
		val11.RPC_ToggleBody(true);
		GameObject gameObject = ((Component)val11).gameObject;
		gameObject.layer = 0;
		foreach (Animator componentsInChild in gameObject.GetComponentsInChildren<Animator>())
		{
			((UnityEngine.Behaviour)componentsInChild).enabled = false;
		}
		gameObject.transform.SetPositionAndRotation(val8, val7);
		Rigidbody val13 = gameObject.GetComponent<Rigidbody>() ?? gameObject.AddComponent<Rigidbody>();
		val13.isKinematic = false;
		val13.useGravity = false;
		val13.constraints = (RigidbodyConstraints)0;
		val13.mass = 1f;
		valueOrDefault = (val13.angularDrag = 0f);
		val13.drag = valueOrDefault;
		val13.interpolation = (RigidbodyInterpolation)1;
		val13.collisionDetectionMode = (CollisionDetectionMode)2;
		if ((UnityEngine.Object)(UnityEngine.Object)PtyYqb == (UnityEngine.Object)null)
		{
			PtyYqb = new PhysicMaterial(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PhysicMaterial>.NativeClassPtr));
			PhysicMaterial.Internal_CreateDynamicsMaterial(PtyYqb, _003CModule_003E.wmwAxPYhuHm("*\a\u001d\u0006\v\u0001\u0006\u000fH*\a\f\u0001\r\u001b", 104));
			PtyYqb.bounciness = 1f;
			PhysicMaterial? ptyYqb = PtyYqb;
			valueOrDefault = (PtyYqb.staticFriction = 0f);
			ptyYqb.dynamicFriction = valueOrDefault;
			PtyYqb.bounceCombine = (PhysicMaterialCombine)3;
			PtyYqb.frictionCombine = (PhysicMaterialCombine)2;
		}
		SphereCollider val14 = gameObject.AddComponent<SphereCollider>();
		val14.radius = 0.25f;
		((Collider)val14).sharedMaterial = PtyYqb;
		Collider[] array3 = ((IEnumerable<Collider>)((Component)rig).GetComponentsInChildren<Collider>()).Concat((IEnumerable<Collider>)((Component)locomotionPlayer).GetComponentsInChildren<Collider>()).ToArray();
		foreach (Collider componentsInChild2 in gameObject.GetComponentsInChildren<Collider>())
		{
			if (!componentsInChild2.isTrigger)
			{
				componentsInChild2.sharedMaterial = PtyYqb;
				Collider[] array4 = array3;
				foreach (Collider val15 in array4)
				{
					Physics.IgnoreCollision(componentsInChild2, val15);
				}
			}
		}
		val13.velocity = val6 * 9f;
		val13.angularVelocity = Vector3.zero;
		e5iJ9E.Add((val10, val13));
	}

	internal static void rlJfmk(bool UBRIQd)
	{
		if (UBRIQd)
		{
			NetworkRunner? networkRunner = _7Xh12l.networkRunner;
			if (networkRunner == null || !networkRunner.IsServer)
			{
				return;
			}
			XRRig? rig = _7Xh12l.Rig;
			if ((UnityEngine.Object)(UnityEngine.Object)((rig != null) ? rig.PState : null) == (UnityEngine.Object)null)
			{
				return;
			}
		}
		WyUUs6();
		_7pVHC1 = UBRIQd;
	}

	internal static void WyUUs6()
	{
		foreach (SpazUnit item in nuP4wr)
		{
			uFijIq(AU9awk, item.Obj);
		}
		nuP4wr.Clear();
		_7J1rJn = null;
		_7pVHC1 = false;
		Z1r4CM = 0f;
	}

	internal static void gBhp3n()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		NetworkRunner networkRunner = _7Xh12l.networkRunner;
		XRRig rig = _7Xh12l.Rig;
		bool flag = (UnityEngine.Object)(UnityEngine.Object)networkRunner != (UnityEngine.Object)null && networkRunner.IsRunning && networkRunner.IsServer && _7Xh12l.InGame && (UnityEngine.Object)(UnityEngine.Object)((rig != null) ? rig.PState : null) != (UnityEngine.Object)null;
		if ((UnityEngine.Object)(UnityEngine.Object)networkRunner != (UnityEngine.Object)(UnityEngine.Object)AU9awk || !flag)
		{
			if (nuP4wr.Count > 0 || _7pVHC1)
			{
				WyUUs6();
			}
			AU9awk = networkRunner;
			if (!flag)
			{
				return;
			}
		}
		if (!_7pVHC1 || (UnityEngine.Object)(UnityEngine.Object)networkRunner == (UnityEngine.Object)null || (UnityEngine.Object)(UnityEngine.Object)rig == (UnityEngine.Object)null)
		{
			return;
		}
		float num = Mathf.Min(Time.deltaTime, 0.05f);
		Vector3 val = ((Component)rig).transform.position + Vector3.up * 2f;
		if ((UnityEngine.Object)(UnityEngine.Object)_7J1rJn == (UnityEngine.Object)null)
		{
			NetworkedLocomotionPlayer locomotionPlayer = rig.PState.LocomotionPlayer;
			UnityEngine.Object obj;
			if (locomotionPlayer == null)
			{
				obj = null;
			}
			else
			{
				NetworkedBody bodyPrefab = locomotionPlayer._bodyPrefab;
				obj = ((bodyPrefab != null) ? ((Component)bodyPrefab).GetComponent<NetworkObject>() : null);
			}
			_7J1rJn = (NetworkObject?)obj;
			if ((UnityEngine.Object)(UnityEngine.Object)_7J1rJn == (UnityEngine.Object)null)
			{
				_7pVHC1 = false;
				return;
			}
			vZt9Fk = rig.PState.PlayerId;
			SpawnManager? spawn = _7Xh12l.Spawn;
			if (spawn != null)
			{
				spawn.RPC_HideBodyEmergencyButton((PlayerRef)(vZt9Fk));
			}
		}
		if (Time.time >= Z1r4CM && nuP4wr.Count < 60)
		{
			Z1r4CM = Time.time + 0.15f;
			d8Qu8w(networkRunner, val);
		}
		for (int num2 = nuP4wr.Count - 1; num2 >= 0; num2--)
		{
			SpazUnit spazUnit = nuP4wr[num2];
			if ((UnityEngine.Object)(UnityEngine.Object)spazUnit.Obj == (UnityEngine.Object)null || (UnityEngine.Object)(UnityEngine.Object)spazUnit.Tr == (UnityEngine.Object)null)
			{
				nuP4wr.RemoveAt(num2);
			}
			else
			{
				spazUnit.Velocity += UnityEngine.Random.insideUnitSphere * 6f * num;
				Vector3 val2 = spazUnit.Tr.position + spazUnit.Velocity * num;
				if (val2.y < 0f)
				{
					val2.y = 0f;
					spazUnit.Velocity.y = Mathf.Abs(spazUnit.Velocity.y);
				}
				if (val2.y > 4f)
				{
					val2.y = 4f;
					spazUnit.Velocity.y = 0f - Mathf.Abs(spazUnit.Velocity.y);
				}
				Vector3 val3 = new Vector3(val2.x - val.x, 0f, val2.z - val.z);
				if (val3.magnitude > 14f)
				{
					Vector3 val4 = -val3.normalized;
					spazUnit.Velocity = Vector3.Reflect(spazUnit.Velocity, val4) * 0.9f;
					val2 -= val3.normalized * (val3.magnitude - 14f);
				}
				spazUnit.Rotation *= Quaternion.Euler(spazUnit.Spin * num);
				spazUnit.Tr.SetPositionAndRotation(val2, spazUnit.Rotation);
			}
		}
	}

	private static void d8Qu8w(NetworkRunner _1PGSwQ, Vector3 J47THf)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		Vector3 az6jgq = J47THf + UnityEngine.Random.insideUnitSphere * 1.5f;
		NetworkObject val = nZqqb4(_1PGSwQ, _7J1rJn, az6jgq, UnityEngine.Random.rotation, vZt9Fk);
		if (!((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null))
		{
			nuP4wr.Add(new SpazUnit
			{
				Obj = val,
				Tr = ((Component)val).transform,
				Velocity = UnityEngine.Random.onUnitSphere * UnityEngine.Random.Range(10f, 18f),
				Spin = UnityEngine.Random.onUnitSphere * UnityEngine.Random.Range(360f, 900f),
				Rotation = UnityEngine.Random.rotation
			});
		}
	}

	internal static void VxaCmv(bool wfe35v)
	{
		if (wfe35v)
		{
			NetworkRunner? networkRunner = _7Xh12l.networkRunner;
			if (networkRunner == null || !networkRunner.IsServer)
			{
				return;
			}
			XRRig? rig = _7Xh12l.Rig;
			if ((UnityEngine.Object)(UnityEngine.Object)((rig != null) ? rig.PState : null) == (UnityEngine.Object)null)
			{
				return;
			}
		}
		P6TOF4();
		HBLpVh = wfe35v;
	}

	internal static void P6TOF4()
	{
		foreach (RainDrop item in _2zNZII)
		{
			uFijIq(wBExLB, item.Obj);
		}
		_2zNZII.Clear();
		lkaxHa = null;
		HBLpVh = false;
		g6hWJh = 0f;
	}

	internal static void Sd4lCK()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		NetworkRunner networkRunner = _7Xh12l.networkRunner;
		XRRig rig = _7Xh12l.Rig;
		bool flag = (UnityEngine.Object)(UnityEngine.Object)networkRunner != (UnityEngine.Object)null && networkRunner.IsRunning && networkRunner.IsServer && _7Xh12l.InGame && (UnityEngine.Object)(UnityEngine.Object)((rig != null) ? rig.PState : null) != (UnityEngine.Object)null;
		if ((UnityEngine.Object)(UnityEngine.Object)networkRunner != (UnityEngine.Object)(UnityEngine.Object)wBExLB || !flag)
		{
			if (_2zNZII.Count > 0 || HBLpVh)
			{
				P6TOF4();
			}
			wBExLB = networkRunner;
			if (!flag)
			{
				return;
			}
		}
		if (!HBLpVh || (UnityEngine.Object)(UnityEngine.Object)networkRunner == (UnityEngine.Object)null || (UnityEngine.Object)(UnityEngine.Object)rig == (UnityEngine.Object)null)
		{
			return;
		}
		float num = Mathf.Min(Time.deltaTime, 0.05f);
		Vector3 position = ((Component)rig).transform.position;
		if ((UnityEngine.Object)(UnityEngine.Object)lkaxHa == (UnityEngine.Object)null)
		{
			NetworkedLocomotionPlayer locomotionPlayer = rig.PState.LocomotionPlayer;
			UnityEngine.Object obj;
			if (locomotionPlayer == null)
			{
				obj = null;
			}
			else
			{
				NetworkedBody bodyPrefab = locomotionPlayer._bodyPrefab;
				obj = ((bodyPrefab != null) ? ((Component)bodyPrefab).GetComponent<NetworkObject>() : null);
			}
			lkaxHa = (NetworkObject?)obj;
			if ((UnityEngine.Object)(UnityEngine.Object)lkaxHa == (UnityEngine.Object)null)
			{
				HBLpVh = false;
				return;
			}
			wcB9YL = rig.PState.PlayerId;
		}
		g6hWJh += 6f * num;
		while (g6hWJh >= 1f && _2zNZII.Count < 80)
		{
			_5FKGyU(networkRunner, position);
			g6hWJh--;
		}
		for (int num2 = _2zNZII.Count - 1; num2 >= 0; num2--)
		{
			RainDrop rainDrop = _2zNZII[num2];
			if ((UnityEngine.Object)(UnityEngine.Object)rainDrop.Obj == (UnityEngine.Object)null || (UnityEngine.Object)(UnityEngine.Object)rainDrop.Tr == (UnityEngine.Object)null)
			{
				_2zNZII.RemoveAt(num2);
			}
			else
			{
				rainDrop.Speed = Mathf.Min(rainDrop.Speed + 9.8f * num, 30f);
				Vector3 val = rainDrop.Tr.position + Vector3.down * rainDrop.Speed * num;
				if (val.y < -20f)
				{
					uFijIq(networkRunner, rainDrop.Obj);
					_2zNZII.RemoveAt(num2);
				}
				else
				{
					rainDrop.Rotation *= Quaternion.Euler(rainDrop.Spin * num);
					rainDrop.Tr.SetPositionAndRotation(val, rainDrop.Rotation);
				}
			}
		}
	}

	private static void _5FKGyU(NetworkRunner eWpwzr, Vector3 nsvXWx)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = UnityEngine.Random.insideUnitCircle * 60f;
		Vector3 az6jgq = nsvXWx + new Vector3(val.x, 40f + UnityEngine.Random.Range(0f, 10f), val.y);
		NetworkObject val2 = nZqqb4(eWpwzr, lkaxHa, az6jgq, Quaternion.identity, wcB9YL);
		if (!((UnityEngine.Object)(UnityEngine.Object)val2 == (UnityEngine.Object)null))
		{
			_2zNZII.Add(new RainDrop
			{
				Obj = val2,
				Tr = ((Component)val2).transform,
				Rotation = Quaternion.Euler(UnityEngine.Random.Range(0f, 360f), 0f, 0f),
				Spin = UnityEngine.Random.onUnitSphere * UnityEngine.Random.Range(90f, 360f)
			});
		}
	}

	internal static void fyu3XD(bool hb0a8w)
	{
		P3C8q3();
		DeadlyBodyOn = hb0a8w;
		if (!hb0a8w)
		{
			return;
		}
		XRRig rig = _7Xh12l.Rig;
		SpawnManager? spawn = _7Xh12l.Spawn;
		var val = ((spawn != null) ? spawn._networkedBodies : null);
		UnityEngine.Object obj;
		if (rig == null)
		{
			obj = null;
		}
		else
		{
			PlayerState pState = rig.PState;
			obj = ((pState != null) ? pState.LocomotionPlayer : null);
		}
		if ((UnityEngine.Object)obj == (UnityEngine.Object)null || val == null)
		{
			DeadlyBodyOn = false;
			return;
		}
		var enumerator = val.GetEnumerator();
		while (enumerator.MoveNext())
		{
			NetworkedBody current = enumerator.Current;
			if ((UnityEngine.Object)(UnityEngine.Object)current != (UnityEngine.Object)null)
			{
				Wyl5oq.Add(((UnityEngine.Object)current).GetInstanceID());
			}
		}
		rig.PState.LocomotionPlayer.SpawnBody();
		l2Uhe2 = Time.time + 0.5f;
	}

	internal static void o4km2T()
	{
		if (l2Uhe2 <= 0f || Time.time < l2Uhe2)
		{
			return;
		}
		l2Uhe2 = 0f;
		SpawnManager? spawn = _7Xh12l.Spawn;
		var val = ((spawn != null) ? spawn._networkedBodies : null);
		if (val == null)
		{
			return;
		}
		var enumerator = val.GetEnumerator();
		while (enumerator.MoveNext())
		{
			NetworkedBody current = enumerator.Current;
			if (!((UnityEngine.Object)(UnityEngine.Object)current == (UnityEngine.Object)null) && !Wyl5oq.Contains(((UnityEngine.Object)current).GetInstanceID()))
			{
				DeadlyBodyIds.Add(((UnityEngine.Object)current).GetInstanceID());
				dDerUp.Add(current);
			}
		}
		Wyl5oq.Clear();
	}

	internal static void P3C8q3()
	{
		foreach (NetworkedBody item in dDerUp)
		{
			oonnRj(item);
		}
		dDerUp.Clear();
		DeadlyBodyIds.Clear();
		Wyl5oq.Clear();
		l2Uhe2 = 0f;
		DeadlyBodyOn = false;
	}

	internal static void pV6GqX()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (!KickAuraOn || Time.time < tInW0L)
		{
			return;
		}
		XRRig rig = _7Xh12l.Rig;
		SpawnManager? spawn = _7Xh12l.Spawn;
		var val = ((spawn != null) ? spawn.ActivePlayerStates : null);
		if ((UnityEngine.Object)(UnityEngine.Object)((rig != null) ? rig.PState : null) == (UnityEngine.Object)null || val == null)
		{
			return;
		}
		tInW0L = Time.time + 0.5f;
		Vector3 position = ((Component)rig).transform.position;
		var enumerator = val.GetEnumerator();
		while (enumerator.MoveNext())
		{
			PlayerState current = enumerator.Current;
			if (!((UnityEngine.Object)(UnityEngine.Object)((current != null) ? current.LocomotionPlayer : null) == (UnityEngine.Object)null) && current.PlayerId != rig.PState.PlayerId)
			{
				Vector3 val2 = current.LocomotionPlayer.RigidbodyPosition - position;
				if (val2.sqrMagnitude <= 36f)
				{
					tsmof4(current);
				}
			}
		}
	}

	internal static bool vHXUev(PlayerState _48jwL1)
	{
		return o0d9pV.ContainsKey(_48jwL1.PlayerId);
	}

	internal static void kYcVpt(PlayerState? Bn547J, bool Qz0qOn)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(UnityEngine.Object)((Bn547J != null) ? Bn547J.LocomotionPlayer : null) == (UnityEngine.Object)null)
		{
			return;
		}
		if (!Qz0qOn)
		{
			BmYYdo(Bn547J.PlayerId);
		}
		else
		{
			if (o0d9pV.ContainsKey(Bn547J.PlayerId))
			{
				return;
			}
			OrbitGroup orbitGroup = new OrbitGroup
			{
				Player = Bn547J,
				Bodies = new NetworkedBody[Mathf.Clamp(OrbitCount.Value, 4, 8)]
			};
			Vector3 rigidbodyPosition = Bn547J.LocomotionPlayer.RigidbodyPosition;
			for (int i = 0; i < orbitGroup.Bodies.Length; i++)
			{
				NetworkedBody val = w3JeVF(rigidbodyPosition);
				if (!((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null))
				{
					orbitGroup.Bodies[i] = val;
				}
			}
			o0d9pV[Bn547J.PlayerId] = orbitGroup;
		}
	}

	internal static void GImylq(bool _9rMtUt)
	{
		XRRig rig = _7Xh12l.Rig;
		SpawnManager? spawn = _7Xh12l.Spawn;
		var val = ((spawn != null) ? spawn.ActivePlayerStates : null);
		if ((UnityEngine.Object)(UnityEngine.Object)((rig != null) ? rig.PState : null) == (UnityEngine.Object)null || val == null)
		{
			return;
		}
		var enumerator = val.GetEnumerator();
		while (enumerator.MoveNext())
		{
			PlayerState current = enumerator.Current;
			if ((UnityEngine.Object)(UnityEngine.Object)current != (UnityEngine.Object)null && (!OrbitExcludeSelf.Value || current.PlayerId != rig.PState.PlayerId))
			{
				kYcVpt(current, _9rMtUt);
			}
		}
	}

	private static void BmYYdo(int DbLabg)
	{
		if (o0d9pV.Remove(DbLabg, out OrbitGroup value))
		{
			NetworkedBody[] bodies = value.Bodies;
			for (int i = 0; i < bodies.Length; i++)
			{
				oonnRj(bodies[i]);
			}
		}
	}

	internal static void abVbZF()
	{
		foreach (int item in o0d9pV.Keys.ToList())
		{
			BmYYdo(item);
		}
	}

	internal static void _0kDUkV()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		if (o0d9pV.Count == 0)
		{
			return;
		}
		float num = Time.time * OrbitSpeed.Value;
		_5vunYv.Clear();
		foreach (KeyValuePair<int, OrbitGroup> item in o0d9pV)
		{
			NetworkedLocomotionPlayer locomotionPlayer = item.Value.Player.LocomotionPlayer;
			if ((UnityEngine.Object)(UnityEngine.Object)locomotionPlayer == (UnityEngine.Object)null)
			{
				_5vunYv.Add(item.Key);
				continue;
			}
			Vector3 rigidbodyPosition = locomotionPlayer.RigidbodyPosition;
			NetworkedBody[] bodies = item.Value.Bodies;
			float num2 = (float)System.Math.PI * 2f / (float)bodies.Length;
			for (int i = 0; i < bodies.Length; i++)
			{
				NetworkedBody val = bodies[i];
				if (!((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null))
				{
					float num3 = num + (float)i * num2;
					((Component)val).transform.position = rigidbodyPosition + new Vector3(Mathf.Cos(num3) * 2f, 1f, Mathf.Sin(num3) * 2f);
				}
			}
		}
		foreach (int item2 in _5vunYv)
		{
			BmYYdo(item2);
		}
	}

	private static void oonnRj(NetworkedBody _1rKsoA)
	{
		if (!((UnityEngine.Object)(UnityEngine.Object)_1rKsoA == (UnityEngine.Object)null))
		{
			NetworkObject component = ((Component)_1rKsoA).GetComponent<NetworkObject>();
			_1rKsoA.RPC_ToggleBody(false);
			GHRyge.CustomObjects.Remove(component);
			NetworkRunner networkRunner = _7Xh12l.networkRunner;
			if ((UnityEngine.Object)(UnityEngine.Object)component != (UnityEngine.Object)null && (UnityEngine.Object)(UnityEngine.Object)networkRunner != (UnityEngine.Object)null && networkRunner.IsRunning && component.HasStateAuthority)
			{
				networkRunner.Despawn(component, false);
			}
		}
	}
}