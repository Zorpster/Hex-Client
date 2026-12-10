using System;
using System.Collections.Generic;
using Il2CppFusion;
using Il2CppSG.Airlock;
using Il2CppSG.Airlock.Network;
using Il2CppSG.Airlock.XR;
using lGb5Ax;
using ntM78X;
using UnityEngine;

namespace bMJtSs;

internal static class hDoyT0
{
	private const float Scale = 0.9f;

	private const float BodyHeight = 3f;

	private const float Speed = 6.5f;

	private const float Follow = 2.5f;

	private const float FrontOffset = 9f;

	private const float ArriveDistance = 1.5f;

	private const float SpawnStart = 12f;

	private const float SpawnSeconds = 3f;

	private const float StepThreshold = 2.6f;

	private const float StepTime = 0.22f;

	private const float StepLift = 1.6f;

	private const float StepLead = 2f;

	private const int MaxStepping = 3;

	private const float Reach = 1.9f;

	private const float KneeLift = 2.2f;

	private const float KneeOut = 1.4f;

	private const int ColorId = 6;

	private const float ColorHold = 3.5f;

	private const int PartCount = 58;

	private static readonly float[] zYuyYS = new float[4] { 1.2f, 0.4f, -0.4f, -1.2f };

	private static readonly float[] _5c5tRZ = new float[4] { 78f, 38f, -38f, -78f };

	private static readonly System.Collections.Generic.List<NetworkObject> _0Z3sXO = new System.Collections.Generic.List<NetworkObject>();

	private static readonly System.Collections.Generic.List<Transform> e3LEwB = new System.Collections.Generic.List<Transform>();

	private static readonly System.Collections.Generic.List<Vector3> GPZCAb = new System.Collections.Generic.List<Vector3>(58);

	private static readonly Vector3[] Lubljl = new Vector3[8];

	private static readonly Vector3[] BsTkNj = new Vector3[8];

	private static readonly Vector3[] LWHk1z = new Vector3[8];

	private static readonly float[] SuHAfa = new float[8];

	private static readonly bool[] z1IVE3 = new bool[8];

	private static NetworkRunner? NWaPqJ;

	private static NetworkObject? s8DeD3;

	private static int dgHtCx;

	private static bool VuhAKO;

	private static bool _6YuAYh;

	private static float _2YcZIA;

	private static PlayerState? BVhflT;

	private static Vector3 wWqmEn;

	private static float AIQxgG;

	private static Quaternion _7KjdGb = Quaternion.identity;

	private static NetworkedLocomotionPlayer? ZLuT9y;

	private static int LksHyg;

	private static float R9c3N7;

	internal static void KpZxLA()
	{
		if (VuhAKO)
		{
			return;
		}
		NetworkRunner networkRunner = _7Xh12l.networkRunner;
		if (networkRunner != null && networkRunner.IsServer)
		{
			XRRig? rig = _7Xh12l.Rig;
			if (!((UnityEngine.Object)(UnityEngine.Object)((rig != null) ? rig.PState : null) == (UnityEngine.Object)null))
			{
				QFNyud();
				NWaPqJ = networkRunner;
				BVhflT = null;
				VuhAKO = true;
			}
		}
	}

	internal static void Mc0oWk(PlayerState _7Ebpmg)
	{
		KpZxLA();
		BVhflT = _7Ebpmg;
	}

	internal static void QFNyud()
	{
		UPZKRO();
		foreach (NetworkObject item in _0Z3sXO)
		{
			MB68Hv.uFijIq(NWaPqJ, item);
		}
		_0Z3sXO.Clear();
		e3LEwB.Clear();
		s8DeD3 = null;
		VuhAKO = false;
		_6YuAYh = false;
		_2YcZIA = 0f;
		BVhflT = null;
		for (int i = 0; i < 8; i++)
		{
			z1IVE3[i] = false;
		}
	}

	internal static void Update()
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		NetworkRunner networkRunner = _7Xh12l.networkRunner;
		XRRig rig = _7Xh12l.Rig;
		if (!((UnityEngine.Object)(UnityEngine.Object)networkRunner != (UnityEngine.Object)null) || !networkRunner.IsRunning || !networkRunner.IsServer || !_7Xh12l.InGame || !((UnityEngine.Object)(UnityEngine.Object)((rig != null) ? rig.PState : null) != (UnityEngine.Object)null))
		{
			if (VuhAKO || _0Z3sXO.Count > 0)
			{
				QFNyud();
			}
			return;
		}
		if ((UnityEngine.Object)(UnityEngine.Object)networkRunner != (UnityEngine.Object)(UnityEngine.Object)NWaPqJ && VuhAKO)
		{
			QFNyud();
		}
		NWaPqJ = networkRunner;
		if (R9c3N7 > 0f && Time.time >= R9c3N7)
		{
			UPZKRO();
		}
		if (!VuhAKO)
		{
			return;
		}
		PlayerState val = suaFi8();
		if ((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null)
		{
			return;
		}
		float num = Mathf.Min(Time.deltaTime, 0.05f);
		Vector3 rigidbodyPosition = val.LocomotionPlayer.RigidbodyPosition;
		Vector3 val2 = Vector3.ProjectOnPlane(val.LocomotionPlayer.RigidbodyRotation * Vector3.forward, Vector3.up);
		if (val2.sqrMagnitude < 0.001f)
		{
			val2 = Vector3.forward;
		}
		if (!_6YuAYh)
		{
			Vector3 val3 = -val2.normalized;
			wWqmEn = rigidbodyPosition + val3 * 12f;
			AIQxgG = rigidbodyPosition.y;
			_7KjdGb = Quaternion.LookRotation(-val3, Vector3.up);
			for (int i = 0; i < 8; i++)
			{
				Lubljl[i] = i6v7yY(i, wWqmEn, _7KjdGb);
			}
			_6YuAYh = true;
		}
		AIQxgG = Mathf.Lerp(AIQxgG, rigidbodyPosition.y, 1f - Mathf.Exp((0f - num) * 2.5f));
		Vector3 val4 = Vector3.zero;
		Vector3 val5 = rigidbodyPosition + val2.normalized * 9f - wWqmEn;
		val5.y = 0f;
		if (val5.magnitude > 1.5f)
		{
			val4 = val5.normalized;
			wWqmEn += val4 * 6.5f * num;
		}
		wWqmEn.y = AIQxgG + 3f;
		Vector3 val6 = rigidbodyPosition - wWqmEn;
		val6.y = 0f;
		if (val6.sqrMagnitude > 0.01f)
		{
			_7KjdGb = Quaternion.Slerp(_7KjdGb, Quaternion.LookRotation(val6.normalized, Vector3.up), 1f - Mathf.Exp((0f - num) * 4f));
		}
		_2jiEKG(num, val4 * 2f);
		if (_0Z3sXO.Count < 58)
		{
			if ((UnityEngine.Object)(UnityEngine.Object)s8DeD3 == (UnityEngine.Object)null)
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
				s8DeD3 = (NetworkObject?)obj;
				if ((UnityEngine.Object)(UnityEngine.Object)s8DeD3 == (UnityEngine.Object)null)
				{
					QFNyud();
					return;
				}
				dgHtCx = rig.PState.PlayerId;
				SpawnManager? spawn = _7Xh12l.Spawn;
				if (spawn != null)
				{
					spawn.RPC_HideBodyEmergencyButton((PlayerRef)(dgHtCx));
				}
				_9sF115(locomotionPlayer);
			}
			_2YcZIA += 19.333334f * num;
			while (_2YcZIA >= 1f && _0Z3sXO.Count < 58)
			{
				if (!fWzFpH(networkRunner))
				{
					QFNyud();
					return;
				}
				_2YcZIA--;
			}
		}
		List<Vector3> list = flnWUn();
		for (int j = 0; j < e3LEwB.Count; j++)
		{
			if ((UnityEngine.Object)(UnityEngine.Object)e3LEwB[j] != (UnityEngine.Object)null)
			{
				e3LEwB[j].SetPositionAndRotation(list[j], _7KjdGb);
			}
		}
	}

	private static bool fWzFpH(NetworkRunner rQG441)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		NetworkObject val = MB68Hv.nZqqb4(rQG441, s8DeD3, wWqmEn, _7KjdGb, dgHtCx);
		if ((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null)
		{
			return false;
		}
		_0Z3sXO.Add(val);
		e3LEwB.Add(((Component)val).transform);
		return true;
	}

	private static PlayerState? suaFi8()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(UnityEngine.Object)BVhflT != (UnityEngine.Object)null && (UnityEngine.Object)(UnityEngine.Object)BVhflT.LocomotionPlayer != (UnityEngine.Object)null)
		{
			return BVhflT;
		}
		SpawnManager? spawn = _7Xh12l.Spawn;
		var val = ((spawn != null) ? spawn.ActivePlayerStates : null);
		if (val == null)
		{
			return null;
		}
		PlayerState result = null;
		float num = float.MaxValue;
		var enumerator = val.GetEnumerator();
		while (enumerator.MoveNext())
		{
			PlayerState current = enumerator.Current;
			if (!((UnityEngine.Object)(UnityEngine.Object)current == (UnityEngine.Object)null) && !((UnityEngine.Object)(UnityEngine.Object)current.LocomotionPlayer == (UnityEngine.Object)null))
			{
				float num2 = Vector3.Distance(wWqmEn, current.LocomotionPlayer.RigidbodyPosition);
				if (num2 < num)
				{
					num = num2;
					result = current;
				}
			}
		}
		return result;
	}

	private static float _6pMXji(int NnIB8R)
	{
		if (NnIB8R % 2 != 0)
		{
			return 1f;
		}
		return -1f;
	}

	private static Vector3 V4fE7F(int Bd1f2V)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector3(_6pMXji(Bd1f2V) * 0.9f, 0.6f, zYuyYS[Bd1f2V / 2]);
	}

	private static Vector3 _0uTbBM(int Qgjykr)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		float num = _5c5tRZ[Qgjykr / 2] * ((float)System.Math.PI / 180f);
		Vector3 val = new Vector3(_6pMXji(Qgjykr) * Mathf.Cos(num), 0f, Mathf.Sin(num));
		Vector3 result = V4fE7F(Qgjykr) + val * 1.9f;
		result.y = -3.3333335f;
		return result;
	}

	private static Vector3 i6v7yY(int cfp8v8, Vector3 oMAzTl, Quaternion ZzKY8z)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		return oMAzTl + ZzKY8z * (_0uTbBM(cfp8v8) * 0.9f);
	}

	private static void _2jiEKG(float NiiDDv, Vector3 fFujfG)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 8; i++)
		{
			if (z1IVE3[i])
			{
				SuHAfa[i] += NiiDDv / 0.22f;
				if (SuHAfa[i] >= 1f)
				{
					z1IVE3[i] = false;
					Lubljl[i] = LWHk1z[i];
				}
				else
				{
					float num = SuHAfa[i] * SuHAfa[i] * (3f - 2f * SuHAfa[i]);
					Lubljl[i] = Vector3.Lerp(BsTkNj[i], LWHk1z[i], num) + Vector3.up * Mathf.Sin((float)System.Math.PI * num) * 1.6f;
				}
			}
		}
		int num2 = 0;
		for (int j = 0; j < 8; j++)
		{
			if (z1IVE3[j])
			{
				num2++;
			}
		}
		for (int k = 0; k < 8; k++)
		{
			if (!z1IVE3[k] && num2 < 3)
			{
				Vector3 val = i6v7yY(k, wWqmEn, _7KjdGb);
				if (!(Vector3.Distance(Lubljl[k], val) <= 2.6f))
				{
					BsTkNj[k] = Lubljl[k];
					LWHk1z[k] = val + fFujfG;
					LWHk1z[k].y = AIQxgG;
					SuHAfa[k] = 0f;
					z1IVE3[k] = true;
					num2++;
				}
			}
		}
	}

	private static Vector3 git6vV(Vector3 hNXuFU)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return wWqmEn + _7KjdGb * (hNXuFU * 0.9f);
	}

	private static System.Collections.Generic.List<Vector3> flnWUn()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		List<Vector3> gPZCAb = GPZCAb;
		gPZCAb.Clear();
		for (float num = -1f; num <= 1f; num += 2f)
		{
			for (float num2 = -1f; num2 <= 1f; num2 += 2f)
			{
				for (float num3 = -1f; num3 <= 1f; num3 += 2f)
				{
					gPZCAb.Add(git6vV(new Vector3(0.4f * num, 0.6f + 0.4f * num2, -2.2f + 0.4f * num3)));
				}
			}
		}
		for (float num4 = -1f; num4 <= 1f; num4 += 2f)
		{
			for (float num5 = -1f; num5 <= 1f; num5 += 2f)
			{
				gPZCAb.Add(git6vV(new Vector3(0.35f * num4, 0.5f + 0.35f * num5, -3.4f)));
			}
		}
		for (float num6 = -1f; num6 <= 1f; num6 += 2f)
		{
			for (float num7 = -1f; num7 <= 1f; num7 += 2f)
			{
				gPZCAb.Add(git6vV(new Vector3(0.35f * num6, 0.5f + 0.35f * num7, 1.4f)));
			}
		}
		for (float num8 = -1f; num8 <= 1f; num8 += 2f)
		{
			gPZCAb.Add(git6vV(new Vector3(0.25f * num8, -0.3f, 2.1f)));
		}
		for (int i = 0; i < 8; i++)
		{
			Vector3 val = wWqmEn + _7KjdGb * (V4fE7F(i) * 0.9f);
			Vector3 val2 = Lubljl[i];
			Vector3 val3 = (val + val2) * 0.5f + Vector3.up * 2.2f + _7KjdGb * Vector3.right * (_6pMXji(i) * 1.4f);
			gPZCAb.Add(Vector3.Lerp(val, val3, 0.5f));
			gPZCAb.Add(val3);
			gPZCAb.Add(Vector3.Lerp(val3, val2, 0.5f));
			gPZCAb.Add(val2);
			gPZCAb.Add(Vector3.Lerp(val3, val2, 0.85f));
		}
		return gPZCAb;
	}

	private static void _9sF115(NetworkedLocomotionPlayer UAdGQT)
	{
		ZLuT9y = UAdGQT;
		LksHyg = UAdGQT._lastValidColorID;
		UAdGQT._lastValidColorID = 6;
		UAdGQT.OnColorChange(6);
		UAdGQT.RPC_ApplyElement(6, dgHtCx);
		R9c3N7 = Time.time + 3.5f;
	}

	private static void UPZKRO()
	{
		if ((UnityEngine.Object)(UnityEngine.Object)ZLuT9y != (UnityEngine.Object)null)
		{
			ZLuT9y._lastValidColorID = LksHyg;
			ZLuT9y.OnColorChange(LksHyg);
			ZLuT9y.RPC_ApplyElement(LksHyg, dgHtCx);
		}
		ZLuT9y = null;
		R9c3N7 = 0f;
	}

	static hDoyT0()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
	}
}