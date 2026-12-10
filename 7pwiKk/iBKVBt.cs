using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSG.Airlock;
using Il2CppSG.Airlock.Network;
using Il2CppSG.Airlock.XR;
using Il2CppValve.VR;
using MelonLoader;
using MwqbpS;
using ntM78X;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.XR;
using Whr53t;
using Y5RQF1;

namespace _7pwiKk;

internal static class iBKVBt
{
	internal static Color BeamColor = new Color(0.55f, 0.43f, 1f);

	internal static Color HoverColor = new Color(0.25f, 0.85f, 1f);

	internal static Color LockColor = new Color(1f, 0.3f, 0.48f);

	internal static float MaxDistance = 512f;

	internal static float LineWidth = 0.012f;

	internal static float PointerSize = 0.055f;

	internal static float Smoothing = 22f;

	internal static bool NoLock;

	private static GameObject? LOQzT1;

	private static GameObject? Te2cQ3;

	private static LineRenderer? JH1HXM;

	private static LineRenderer? K2rxQa;

	private static Material? FUnMqK;

	private static Material? XQ06xl;

	private static Camera? Iax3vG;

	private static readonly Vector2[] _6ZRMAv = iWF03G(32);

	private static Color _8oQ9o1;

	private static bool aWYeT2;

	private static bool uYILG9;

	private static float _8EUB3u;

	private static readonly Dictionary<int, Renderer[]> C2YdXh = new Dictionary<int, Renderer[]>();

	private static Renderer[] kUcgbd = Array.Empty<Renderer>();

	private static float vPoAvO;

	internal static PlayerState? Target { get; private set; }

	internal static PlayerState? LockedPlayer => Target;

	internal static PlayerState? HoverTarget { get; private set; }

	internal static Vector3 HitPoint { get; private set; }

	internal static bool Fired { get; private set; }

	internal static bool Clicked { get; private set; }

	internal static Vector3 ClickedPoint { get; private set; }

	internal static PlayerState? ClickedPlayer { get; private set; }

	internal static bool TriggerHeld { get; private set; }

	internal static bool IsLocked => (UnityEngine.Object)(UnityEngine.Object)Target != (UnityEngine.Object)null;

	internal static PlayerState? ul3a04()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (!aQSaaC.Valid || !GHRyge.ShowGun || !_7Xh12l.InGame || (UnityEngine.Object)(UnityEngine.Object)_7Xh12l.Rig == (UnityEngine.Object)null)
		{
			return DKJVWh();
		}
		if (!R8lACx(out var ehCSwG, out var HCKXbj, out var JxqP, out var RljjS))
		{
			return DKJVWh();
		}
		return _1Nb5L1(ehCSwG, HCKXbj, JxqP, RljjS);
	}

	internal static PlayerState? _1Nb5L1(Vector3 WKHcJp, Vector3 ARGRAK, bool iAgvob, bool DKucmY)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		if (!iAgvob || ARGRAK.sqrMagnitude < 0.0001f || !wUPEKc())
		{
			return DKJVWh();
		}
		ARGRAK.Normalize();
		Fired = DKucmY && !aWYeT2;
		TriggerHeld = DKucmY;
		aWYeT2 = DKucmY;
		if ((UnityEngine.Object)(UnityEngine.Object)Target != (UnityEngine.Object)null && !gnJK3f(Target))
		{
			lUD6OO();
		}
		HoverTarget = null;
		bool flag = false;
		RaycastHit val = default;
		XRRig rig = _7Xh12l.Rig;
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
		NetworkedLocomotionPlayer val2 = (NetworkedLocomotionPlayer)obj;
		foreach (RaycastHit item in (Il2CppArrayBase<RaycastHit>)(object)Physics.RaycastAll(WKHcJp, ARGRAK, MaxDistance, -5, (QueryTriggerInteraction)2))
		{
			RaycastHit current = item;
			Transform transform = ((Component)current.collider).transform;
			if ((!((UnityEngine.Object)(UnityEngine.Object)rig != (UnityEngine.Object)null) || !transform.IsChildOf(((Component)rig).transform)) && (!((UnityEngine.Object)(UnityEngine.Object)val2 != (UnityEngine.Object)null) || !transform.IsChildOf(((Component)val2).transform)) && (!flag || !(current.distance >= val.distance)) && ozGx7A(current))
			{
				val = current;
				flag = true;
			}
		}
		Vector3 val3 = (flag ? val.point : (WKHcJp + ARGRAK * MaxDistance));
		if (flag)
		{
			HoverTarget = TvDxBy(val.collider);
		}
		Clicked = Fired;
		ClickedPoint = val3;
		ClickedPlayer = HoverTarget;
		if ((UnityEngine.Object)(UnityEngine.Object)Target == (UnityEngine.Object)null)
		{
			HitPoint = val3;
			if (Fired && (UnityEngine.Object)(UnityEngine.Object)HoverTarget != (UnityEngine.Object)null && !NoLock)
			{
				Target = HoverTarget;
			}
		}
		if ((UnityEngine.Object)(UnityEngine.Object)Target != (UnityEngine.Object)null)
		{
			HitPoint = t2oB9A(Target);
		}
		_2DNnVd(WKHcJp, ARGRAK);
		return Target;
	}

	private static float ebYZVL()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return SteamVR_Actions.default_triggerPressed.GetAxis((SteamVR_Input_Sources)2);
		}
		catch
		{
		}
		UnityEngine.XR.InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode((XRNode)5);
		bool flag = default;
		if (!((deviceAtXRNode.isValid && deviceAtXRNode.TryGetFeatureValue(UnityEngine.XR.CommonUsages.triggerButton, out flag)) & flag))
		{
			return 0f;
		}
		return 1f;
	}

	private static float ioSXqW()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return SteamVR_Actions.default_gripPressed.GetAxis((SteamVR_Input_Sources)2);
		}
		catch
		{
		}
		UnityEngine.XR.InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode((XRNode)5);
		bool flag = default;
		if (!((deviceAtXRNode.isValid && deviceAtXRNode.TryGetFeatureValue(UnityEngine.XR.CommonUsages.gripButton, out flag)) & flag))
		{
			return 0f;
		}
		return 1f;
	}

	private static bool R8lACx(out Vector3 ehCSwG, out Vector3 HCKXbj, out bool JxqP46, out bool RljjS3)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		ehCSwG = Vector3.zero;
		HCKXbj = Vector3.forward;
		JxqP46 = (RljjS3 = false);
		UnityEngine.Object obj;
		if (!uTSOvl.IsVR)
		{
			obj = null;
		}
		else
		{
			XRRig? rig = _7Xh12l.Rig;
			if (rig == null)
			{
				obj = null;
			}
			else
			{
				XRHand rightHand = rig.RightHand;
				obj = ((rightHand != null) ? rightHand.RaycastTransform : null);
			}
		}
		Transform val = (Transform)obj;
		if ((UnityEngine.Object)(UnityEngine.Object)val != (UnityEngine.Object)null)
		{
			JxqP46 = ioSXqW() >= 0.2f;
			RljjS3 = ebYZVL() >= 0.2f;
			ehCSwG = val.position;
			HCKXbj = val.forward;
			return true;
		}
		Iax3vG = Camera.main;
		Mouse current = Mouse.current;
		if ((UnityEngine.Object)(UnityEngine.Object)Iax3vG == (UnityEngine.Object)null || current == null)
		{
			return false;
		}
		Ray val2 = Iax3vG.ScreenPointToRay((Vector2)(((InputControl<Vector2>)(object)((Pointer)current).position).ReadValue()));
		ehCSwG = ((Component)Iax3vG).transform.position + ((Component)Iax3vG).transform.right * 0.3f;
		HCKXbj = val2.direction;
		JxqP46 = current.rightButton.isPressed;
		RljjS3 = current.leftButton.isPressed;
		if (current.middleButton.wasPressedThisFrame)
		{
			lUD6OO();
		}
		return true;
	}

	private static bool ozGx7A(RaycastHit jBwncu)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return jmMJEO(jBwncu);
		}
		catch
		{
			return true;
		}
	}

	private static bool jmMJEO(RaycastHit _1RLA57)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		Collider collider = _1RLA57.collider;
		if ((UnityEngine.Object)(UnityEngine.Object)TvDxBy(collider) != (UnityEngine.Object)null)
		{
			return true;
		}
		if (collider.isTrigger)
		{
			return false;
		}
		Renderer[] array = _62uVxh(collider);
		foreach (Renderer val in array)
		{
			if (!((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null) && val.enabled && ((Component)val).gameObject.activeInHierarchy && (int)val.shadowCastingMode != 3 && cI4Mkv(val.bounds, _1RLA57.point, 0.15f))
			{
				return true;
			}
		}
		return false;
	}

	private static bool cI4Mkv(Bounds _5smTHO, Vector3 zTx1lQ, float T4BPkf)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		Vector3 center = _5smTHO.center;
		Vector3 extents = _5smTHO.extents;
		if (Mathf.Abs(zTx1lQ.x - center.x) <= extents.x + T4BPkf && Mathf.Abs(zTx1lQ.y - center.y) <= extents.y + T4BPkf)
		{
			return Mathf.Abs(zTx1lQ.z - center.z) <= extents.z + T4BPkf;
		}
		return false;
	}

	private static bool _2cH9xl(Bounds XdJyG6, Bounds SVQhjH, float dBK1AZ)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		Vector3 center = XdJyG6.center;
		Vector3 extents = XdJyG6.extents;
		Vector3 center2 = SVQhjH.center;
		Vector3 extents2 = SVQhjH.extents;
		if (Mathf.Abs(center.x - center2.x) <= extents.x + extents2.x + dBK1AZ && Mathf.Abs(center.y - center2.y) <= extents.y + extents2.y + dBK1AZ)
		{
			return Mathf.Abs(center.z - center2.z) <= extents.z + extents2.z + dBK1AZ;
		}
		return false;
	}

	private static Renderer[] GHb55O()
	{
		if (Time.unscaledTime < vPoAvO && kUcgbd.Length != 0)
		{
			return kUcgbd;
		}
		vPoAvO = Time.unscaledTime + 15f;
		List<Renderer> list = new List<Renderer>();
		foreach (MeshRenderer item in UnityEngine.Object.FindObjectsOfType<MeshRenderer>())
		{
			list.Add((Renderer)(UnityEngine.Object)item);
		}
		foreach (SkinnedMeshRenderer item2 in UnityEngine.Object.FindObjectsOfType<SkinnedMeshRenderer>())
		{
			list.Add((Renderer)(UnityEngine.Object)item2);
		}
		kUcgbd = list.ToArray();
		return kUcgbd;
	}

	private static Renderer[] _62uVxh(Collider NgzNYF)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		int instanceID = ((UnityEngine.Object)NgzNYF).GetInstanceID();
		if (C2YdXh.TryGetValue(instanceID, out Renderer[] value))
		{
			return value;
		}
		if (C2YdXh.Count > 4096)
		{
			C2YdXh.Clear();
		}
		Bounds bounds = NgzNYF.bounds;
		List<Renderer> list = new List<Renderer>();
		Renderer[] array = GHb55O();
		foreach (Renderer val in array)
		{
			if ((UnityEngine.Object)(UnityEngine.Object)val != (UnityEngine.Object)null && _2cH9xl(val.bounds, bounds, 0.25f))
			{
				list.Add(val);
			}
		}
		Renderer[] array2 = list.ToArray();
		C2YdXh[instanceID] = array2;
		return array2;
	}

	private static PlayerState? TvDxBy(Collider Ews825)
	{
		Transform val = ((Component)Ews825).transform;
		while ((UnityEngine.Object)(UnityEngine.Object)val != (UnityEngine.Object)null)
		{
			PlayerState component = ((Component)val).GetComponent<PlayerState>();
			if ((UnityEngine.Object)(UnityEngine.Object)component != (UnityEngine.Object)null && !ych9d4(component))
			{
				return component;
			}
			NetworkedLocomotionPlayer component2 = ((Component)val).GetComponent<NetworkedLocomotionPlayer>();
			component = (((UnityEngine.Object)(UnityEngine.Object)component2 != (UnityEngine.Object)null) ? component2.PState : null);
			if ((UnityEngine.Object)(UnityEngine.Object)component != (UnityEngine.Object)null && !ych9d4(component))
			{
				return component;
			}
			val = val.parent;
		}
		return null;
	}

	private static bool gnJK3f(PlayerState _3CTbyh)
	{
		if ((UnityEngine.Object)(UnityEngine.Object)_3CTbyh != (UnityEngine.Object)null && ((Component)_3CTbyh).gameObject.activeInHierarchy)
		{
			return !ych9d4(_3CTbyh);
		}
		return false;
	}

	private static bool ych9d4(PlayerState yHkRTg)
	{
		XRRig? rig = _7Xh12l.Rig;
		PlayerState val = ((rig != null) ? rig.PState : null);
		if ((UnityEngine.Object)(UnityEngine.Object)val != (UnityEngine.Object)null)
		{
			return ((Il2CppObjectBase)yHkRTg).Pointer == ((Il2CppObjectBase)val).Pointer;
		}
		return false;
	}

	private static Vector3 t2oB9A(PlayerState _30tu7r)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		NetworkedLocomotionPlayer locomotionPlayer = _30tu7r.LocomotionPlayer;
		return (((UnityEngine.Object)(UnityEngine.Object)locomotionPlayer != (UnityEngine.Object)null) ? locomotionPlayer.RigidbodyPosition : ((Component)_30tu7r).transform.position) + Vector3.up * 0.8f;
	}

	private static bool wUPEKc()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		if ((UnityEngine.Object)(UnityEngine.Object)LOQzT1 != (UnityEngine.Object)null && (UnityEngine.Object)(UnityEngine.Object)JH1HXM != (UnityEngine.Object)null && (UnityEngine.Object)(UnityEngine.Object)K2rxQa != (UnityEngine.Object)null && (UnityEngine.Object)(UnityEngine.Object)Te2cQ3 != (UnityEngine.Object)null)
		{
			return true;
		}
		if (Time.unscaledTime < _8EUB3u)
		{
			return false;
		}
		_8EUB3u = Time.unscaledTime + 2f;
		Shader val = Shader.Find(_003CModule_003E.wmwAxPYhuHm("³\u0088\u008a\u008f\u0092É¥\u0089\u008a\u0089\u0094", 230));
		if ((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null)
		{
			val = Shader.Find(_003CModule_003E.wmwAxPYhuHm("Zy{`}lz&Mloh|e}", 9));
		}
		if ((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null)
		{
			return false;
		}
		li5sMN();
		try
		{
			LOQzT1 = new GameObject(_003CModule_003E.wmwAxPYhuHm("¬\u0093\u0098\u009f\u0082\u009eØ±\u0083\u0098", 246));
			((UnityEngine.Object)LOQzT1).hideFlags = (HideFlags)61;
			UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(UnityEngine.Object)LOQzT1);
			FUnMqK = new Material(val);
			XQ06xl = new Material(val);
			JH1HXM = _8a8CsL(_003CModule_003E.wmwAxPYhuHm("\u0099¾º¶", 219), 2);
			K2rxQa = _8a8CsL(_003CModule_003E.wmwAxPYhuHm(" \u0017\u0006\u001b\u0011\u001e\u0017", 114), _6ZRMAv.Length);
			K2rxQa.loop = true;
			K2rxQa.numCapVertices = 0;
			Te2cQ3 = GameObject.CreatePrimitive((PrimitiveType)0);
			((UnityEngine.Object)Te2cQ3).name = _003CModule_003E.wmwAxPYhuHm("gX^YCRE", 55);
			Te2cQ3.transform.SetParent(LOQzT1.transform, false);
			Te2cQ3.layer = 2;
			Collider component = Te2cQ3.GetComponent<Collider>();
			component.enabled = false;
			UnityEngine.Object.Destroy((UnityEngine.Object)(UnityEngine.Object)component);
			Renderer component2 = Te2cQ3.GetComponent<Renderer>();
			component2.sharedMaterial = XQ06xl;
			component2.shadowCastingMode = (ShadowCastingMode)0;
			component2.receiveShadows = false;
			return true;
		}
		catch (System.Exception ex)
		{
			MelonLogger.Warning(_003CModule_003E.wmwAxPYhuHm("Íÿäªúåãäþïø°ª", 138) + ex.Message);
			li5sMN();
			return false;
		}
	}

	private static LineRenderer _8a8CsL(string VF3w4e, int LHoFfs)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject(VF3w4e)
		{
			layer = 2
		};
		val.transform.SetParent(LOQzT1.transform, false);
		LineRenderer val2 = val.AddComponent<LineRenderer>();
		((Renderer)val2).sharedMaterial = FUnMqK;
		val2.positionCount = LHoFfs;
		val2.useWorldSpace = true;
		val2.numCapVertices = 6;
		val2.alignment = (LineAlignment)0;
		((Renderer)val2).shadowCastingMode = (ShadowCastingMode)0;
		((Renderer)val2).receiveShadows = false;
		return val2;
	}

	private static Vector2[] iWF03G(int DoWJVS)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Vector2[] array = new Vector2[DoWJVS];
		for (int i = 0; i < DoWJVS; i++)
		{
			float num = (float)i * (float)System.Math.PI * 2f / (float)DoWJVS;
			array[i] = new Vector2(Mathf.Cos(num), Mathf.Sin(num));
		}
		return array;
	}

	private static void _2DNnVd(Vector3 AB7X52, Vector3 kgNU4f)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		float num = 1f - Mathf.Exp((0f - Smoothing) * Time.unscaledDeltaTime);
		Color val;
		if (IsLocked)
		{
			val = LockColor;
		}
		else
		{
			val = (((UnityEngine.Object)(UnityEngine.Object)HoverTarget != (UnityEngine.Object)null) ? HoverColor : BeamColor);
		}
		Vector3 hitPoint = HitPoint;
		_8oQ9o1 = (uYILG9 ? Color.Lerp(_8oQ9o1, val, num) : val);
		uYILG9 = true;
		if (!LOQzT1.activeSelf)
		{
			LOQzT1.SetActive(true);
		}
		Vector3 val2 = hitPoint - AB7X52;
		if (val2.sqrMagnitude < 0.001f)
		{
			val2 = kgNU4f;
		}
		Quaternion val3 = Quaternion.LookRotation(val2);
		Vector3 val4 = val3 * Vector3.right;
		Vector3 val5 = val3 * Vector3.up;
		float num2 = Vector3.Distance(AB7X52, hitPoint);
		JH1HXM.SetPosition(0, AB7X52);
		JH1HXM.SetPosition(1, hitPoint);
		JH1HXM.startWidth = LineWidth;
		JH1HXM.endWidth = LineWidth * 0.45f;
		JH1HXM.startColor = new Color(_8oQ9o1.r, _8oQ9o1.g, _8oQ9o1.b, 0.35f);
		JH1HXM.endColor = _8oQ9o1;
		float num3 = PointerSize * Mathf.Clamp(1f + num2 * 0.035f, 1f, 5f);
		Te2cQ3.transform.position = hitPoint;
		Te2cQ3.transform.localScale = Vector3.one * num3;
		XQ06xl.color = _8oQ9o1;
		float num4 = num3 * (IsLocked ? 1.2f : 0.9f);
		for (int i = 0; i < K2rxQa.positionCount; i++)
		{
			K2rxQa.SetPosition(i, hitPoint + (val4 * _6ZRMAv[i].x + val5 * _6ZRMAv[i].y) * num4);
		}
		LineRenderer? k2rxQa = K2rxQa;
		float startWidth = (K2rxQa.endWidth = LineWidth * 0.4f);
		k2rxQa.startWidth = startWidth;
		LineRenderer? k2rxQa2 = K2rxQa;
		Color startColor = (K2rxQa.endColor = _8oQ9o1);
		k2rxQa2.startColor = startColor;
	}

	internal static void lUD6OO()
	{
		Target = null;
	}

	internal static PlayerState? DKJVWh()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(UnityEngine.Object)LOQzT1 != (UnityEngine.Object)null && LOQzT1.activeSelf)
		{
			LOQzT1.SetActive(false);
		}
		Target = (HoverTarget = null);
		Fired = (TriggerHeld = (aWYeT2 = (uYILG9 = (Clicked = false))));
		HitPoint = Vector3.zero;
		return null;
	}

	internal static void li5sMN()
	{
		DKJVWh();
		if ((UnityEngine.Object)(UnityEngine.Object)LOQzT1 != (UnityEngine.Object)null)
		{
			UnityEngine.Object.Destroy((UnityEngine.Object)(UnityEngine.Object)LOQzT1);
		}
		if ((UnityEngine.Object)(UnityEngine.Object)FUnMqK != (UnityEngine.Object)null)
		{
			UnityEngine.Object.Destroy((UnityEngine.Object)(UnityEngine.Object)FUnMqK);
		}
		if ((UnityEngine.Object)(UnityEngine.Object)XQ06xl != (UnityEngine.Object)null)
		{
			UnityEngine.Object.Destroy((UnityEngine.Object)(UnityEngine.Object)XQ06xl);
		}
		LOQzT1 = (Te2cQ3 = null);
		JH1HXM = (K2rxQa = null);
		FUnMqK = (XQ06xl = null);
		Iax3vG = null;
		C2YdXh.Clear();
		kUcgbd = Array.Empty<Renderer>();
	}

	static iBKVBt()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
	}
}