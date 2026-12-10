using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Il2CppExitGames.Client.Photon;
using Il2CppFusion;
using Il2CppFusion.Photon.Realtime;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppPhoton.Realtime;
using Il2CppPhoton.Voice.Unity;
using Il2CppSG.Airlock;
using Il2CppSG.Airlock.Network;
using Il2CppSG.Airlock.XR;
using Il2CppSteamworks;
using MelonLoader;
using MelonLoader.Utils;
using ntM78X;
using UnityEngine;
using x4m17F;
using ZenithClient;

namespace _4UkLzx;

internal static class _2neYFX
{
	private const byte EventCode = 117;

	private const byte KeyType = 0;

	private const byte KeyFrom = 254;

	private const byte KeyTargets = byte.MaxValue;

	private const byte KeyAdmin = 253;

	private const string MenuName = "Hex";

	private const string ConfigUrl = "";

	private const string AssetUrl = "";

	internal static readonly System.Collections.Generic.Dictionary<string, string> Admins = new System.Collections.Generic.Dictionary<string, string>();

	internal static bool Enabled;

	internal static string AdminName = "";

	internal static bool ShowMyTag = true;

	internal static bool ShowUserTags = true;

	internal static bool ShowAdminTag = true;

	private static ModuleManager? _77vYNb;

	private static bool a8g6vU;

	private static bool vD2Gdm;

	private static bool _5YCNs6;

	private static long CvuTch = -60000L;

	private static float _2SjpHA = -1f;

	private static float E2hrj6;

	private static float _5btk8b;

	private static readonly HttpClient noX5kC = new HttpClient
	{
		Timeout = System.TimeSpan.FromSeconds(15.0)
	};

	private static readonly System.Collections.Generic.Dictionary<string, AssetBundle> _9CAPM4 = new System.Collections.Generic.Dictionary<string, AssetBundle>(System.StringComparer.OrdinalIgnoreCase);

	private static readonly System.Collections.Generic.List<GameObject> JSfG63 = new System.Collections.Generic.List<GameObject>();

	private static readonly System.Collections.Generic.Dictionary<int, TextMesh> xAytIL = new System.Collections.Generic.Dictionary<int, TextMesh>();

	private static readonly System.Collections.Generic.List<PlayerActionInfo> yZNxVg = new System.Collections.Generic.List<PlayerActionInfo>();

	internal static void ulDE2F(ModuleManager mVxikV)
	{
		_77vYNb = mVxikV;
	}

	private static void _removed_admin_mods()
	{
		var _77vYNb_unused = _77vYNb;
		if (_77vYNb_unused == null) return;
		_77vYNb.AddButton(_003CModule_003E.wmwAxPYhuHm("vSZ^Y\u0017dGV@Y\u0017u[XT\\", 55), () => Send(_003CModule_003E.wmwAxPYhuHm("åæ÷áø÷ååóâ", 150), _003CModule_003E.wmwAxPYhuHm("\u0003", 41), _003CModule_003E.wmwAxPYhuHm("àîíáé", 130)), "", _003CModule_003E.wmwAxPYhuHm("\u0006#*.)", 71));
		_77vYNb.AddButton(_003CModule_003E.wmwAxPYhuHm("½\u0098\u0091\u0095\u0092Ü\u00af\u008c\u009d\u008b\u0092Ü\u00a8\u008e\u009d\u008a\u0095\u008fÜ¹\u008a\u0099\u0092\u0088", 252), () => Send(_003CModule_003E.wmwAxPYhuHm("º¹\u00a8¾§\u00a8ºº¬½", 201), _003CModule_003E.wmwAxPYhuHm("î", 196), _003CModule_003E.wmwAxPYhuHm("¥£°§\u00b8¢", 209)), "", _003CModule_003E.wmwAxPYhuHm("Þûòöñ", 159));
		_77vYNb.AddButton(_003CModule_003E.wmwAxPYhuHm("gBKOH\u0006uVGQH\u0006lGOJ", 38), () => Send(_003CModule_003E.wmwAxPYhuHm("\u000f\f\u001d\v\u0012\u001d\u000f\u000f\u0019\b", 124), _003CModule_003E.wmwAxPYhuHm("\t", 35), _003CModule_003E.wmwAxPYhuHm("7<41>811", 93)), "", _003CModule_003E.wmwAxPYhuHm("\u009a¿¶²µ", 219));
		_77vYNb.AddButton(_003CModule_003E.wmwAxPYhuHm("\u00af\u008a\u0083\u0087\u0080Î½\u008d\u008f\u0082\u008b", 238), () => Send(_003CModule_003E.wmwAxPYhuHm("CFOKLQACNG", 34), _003CModule_003E.wmwAxPYhuHm("K", 97), iCUOly()), "", _003CModule_003E.wmwAxPYhuHm("hMD@G", 41));
		_77vYNb.AddButton(_003CModule_003E.wmwAxPYhuHm("\u009c¹°\u00b4³ý\u009f\u00af\u00b4³ºý\u009c±±", 221), () => Send(_003CModule_003E.wmwAxPYhuHm("ÖÒ", 162), null, iCUOly()), "", _003CModule_003E.wmwAxPYhuHm("aDMIN", 32));
		_77vYNb.AddButton(_003CModule_003E.wmwAxPYhuHm("Þûòöñ¿Ûúìïþèñ¿Þóó", 159), () => Send(_003CModule_003E.wmwAxPYhuHm("\t\b\u001e\u001d\f\u001a\u0003\f\u001e\u001e\b\u0019\u001e", 109), _003CModule_003E.wmwAxPYhuHm("\u000e", 36)), "", _003CModule_003E.wmwAxPYhuHm("\u0080¥¬\u00a8\u00af", 193));
		_77vYNb.AddButton(_003CModule_003E.wmwAxPYhuHm("Vsz~y7Tevd\u007f7V{{", 23), () => Send(_003CModule_003E.wmwAxPYhuHm("\u0092\u0096\u008a\u0097", 227), null), "", _003CModule_003E.wmwAxPYhuHm("åÀÉÍÊ", 164));
		_77vYNb.AddToggle(_003CModule_003E.wmwAxPYhuHm("§\u009c\u009b\u0083Ôµ\u0090\u0099\u009d\u009aÔ\u00a0\u0095\u0093", 244), (bool HgTVKE) =>
		{
			ShowAdminTag = HgTVKE;
		}, _003CModule_003E.wmwAxPYhuHm("rW^Z]", 51)).Enabled = true;
		_77vYNb.AddToggle(_003CModule_003E.wmwAxPYhuHm("hSTL\u001ba^UROS\u001boZ\\", 59), H8TzEP, _003CModule_003E.wmwAxPYhuHm("\f3)/;6)", 90)).Enabled = true;
		_77vYNb.AddToggle(_003CModule_003E.wmwAxPYhuHm("\u0010+,4c\u0019&-*7+c\u00160&10", 67), (bool N3NV7a) =>
		{
			ShowUserTags = N3NV7a;
			if (!N3NV7a)
			{
				li51P5();
			}
		}, _003CModule_003E.wmwAxPYhuHm("qNTRFKT", 39)).Enabled = true;
		yZNxVg.Add(new PlayerActionInfo
		{
			Label = _003CModule_003E.wmwAxPYhuHm("x]TPW\u0019zKXJQ\u0019iUX@\\K", 57),
			Run = (PlayerState gTS49A) =>
			{
				Send(_003CModule_003E.wmwAxPYhuHm("wsor", 6), gTS49A.PlayerId.ToString());
			}
		});
		yZNxVg.Add(new PlayerActionInfo
		{
			Label = _003CModule_003E.wmwAxPYhuHm("nKBFA\u000fm]FAH\u000f\u007fCNVJ]", 47),
			Run = (PlayerState e8TiGe) =>
			{
				Send(_003CModule_003E.wmwAxPYhuHm("ÞÚ", 170), e8TiGe.PlayerId.ToString(), iCUOly());
			}
		});
		yZNxVg.Add(new PlayerActionInfo
		{
			Label = _003CModule_003E.wmwAxPYhuHm("Ûþ÷óôºÉùûöÿºÊöûãÿè", 154),
			Run = (PlayerState x89eZ6) =>
			{
				Send(_003CModule_003E.wmwAxPYhuHm("\u0094\u0091\u0098\u009c\u009b\u0086\u0096\u0094\u0099\u0090", 245), _003CModule_003E.wmwAxPYhuHm("\u0005", 47), x89eZ6.PlayerId.ToString());
			}
		});
		yZNxVg.Add(new PlayerActionInfo
		{
			Label = _003CModule_003E.wmwAxPYhuHm("iLEAF\bbIAD\bxDIQMZ", 40),
			Run = (PlayerState iH4TyK) =>
			{
				Send(_003CModule_003E.wmwAxPYhuHm("}~oy`o}}kz", 14), _003CModule_003E.wmwAxPYhuHm("è", 194), _003CModule_003E.wmwAxPYhuHm("CH@EJLEE", 41), iH4TyK.PlayerId.ToString());
			}
		});
		yZNxVg.Add(new PlayerActionInfo
		{
			Label = _003CModule_003E.wmwAxPYhuHm("Nkbfa/\\\u007fnxa/Mc`ld/@a/_cnvj}", 15),
			Run = (PlayerState val) =>
			{
				Send(_003CModule_003E.wmwAxPYhuHm("@CRD]R@@VG", 51), _003CModule_003E.wmwAxPYhuHm("z", 80), _003CModule_003E.wmwAxPYhuHm("$*)%-", 70), val.PlayerId.ToString());
			}
		});
	}

	internal static void MXExnU()
	{
		if (_2SjpHA < 0f)
		{
			_2SjpHA = Time.realtimeSinceStartup;
		}
	}

	internal static void k9YFRx()
	{
	}

	private static void fBTIOf()
	{
		if (vD2Gdm)
		{
			return;
		}
		vD2Gdm = true;
		CvuTch = Environment.TickCount64;
		Task.Run(async () =>
		{
			try
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(await noX5kC.GetStringAsync(_003CModule_003E.wmwAxPYhuHm("QMMIJ\u0003\u0016\u0016C\\WPMQ\u0017\\ZUPIJ\\IXP]\u0017A@C\u0016ZVW_P^", 57)));
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				foreach (JsonElement item in jsonDocument.RootElement.GetProperty(_003CModule_003E.wmwAxPYhuHm("E@IMJW", 36)).EnumerateArray())
				{
					string text = (item.TryGetProperty(_003CModule_003E.wmwAxPYhuHm("ÖÐÆÑÊÇ", 163), out var value) ? value.GetString() : null);
					if (!string.IsNullOrEmpty(text))
					{
						dictionary[text] = (item.TryGetProperty(_003CModule_003E.wmwAxPYhuHm("|s\u007fw", 18), out var value2) ? (value2.GetString() ?? "") : "");
					}
				}
				lock (Admins)
				{
					Admins.Clear();
					foreach (KeyValuePair<string, string> item2 in dictionary)
					{
						Admins[item2.Key] = item2.Value;
					}
				}
				a8g6vU = true;
			}
			catch
			{
			}
			finally
			{
				vD2Gdm = false;
			}
		});
	}

	internal static void Update()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (_2SjpHA < 0f || realtimeSinceStartup - _2SjpHA < 5f)
		{
			return;
		}
		if (realtimeSinceStartup >= E2hrj6)
		{
			E2hrj6 = realtimeSinceStartup + 1f;
			Dsihw1();
		}
		if (realtimeSinceStartup >= _5btk8b)
		{
		}
		XRRig? rig = _7Xh12l.Rig;
		if ((UnityEngine.Object)(UnityEngine.Object)((rig != null) ? rig.PState : null) != (UnityEngine.Object)null)
		{
			_5btk8b = realtimeSinceStartup + 2.5f;
			if (Enabled && ShowAdminTag)
			{
				Send(_003CModule_003E.wmwAxPYhuHm("\u00afª£§\u00a0§\u00a0ª§\u00ad\u00afº¡¼", 206), null);
			}
			else if (ShowMyTag)
			{
				_7FJFdR(_003CModule_003E.wmwAxPYhuHm("_XR_UWBYD", 54), null, _003CModule_003E.wmwAxPYhuHm("þÁÊÍÐÌ\u0084çÈÍÁÊÐ", 164));
			}
		}
		if (xAytIL.Count > 0)
		{
			IphdpA();
		}
	}

	private static void Dsihw1()
	{
		if (!a8g6vU || _5YCNs6)
		{
			return;
		}
		string text = acNIcn();
		XRRig? rig = _7Xh12l.Rig;
		PlayerState val = ((rig != null) ? rig.PState : null);
		if (text == null && (UnityEngine.Object)(UnityEngine.Object)val != (UnityEngine.Object)null)
		{
			text = d6q5qH(val);
		}
		if (text == null)
		{
			return;
		}
		_5YCNs6 = true;
		if (!_8TmJO5(text, out string CwADRX) || _77vYNb == null)
		{
			return;
		}
		Enabled = true;
		AdminName = ((!string.IsNullOrEmpty(CwADRX)) ? CwADRX : (((val != null) ? val.NetworkName.Value : null) ?? _003CModule_003E.wmwAxPYhuHm("\v.'#$", 74)));
		foreach (PlayerActionInfo item in yZNxVg)
		{
			if (!_77vYNb.PlayerActions.Contains(item))
			{
				_77vYNb.PlayerActions.Add(item);
			}
		}
		XhuKLn.cG434o(_003CModule_003E.wmwAxPYhuHm("h\u000fP\\_\\A\u000e\u0010\u0004p\u0006puu\rp|}`|\u007fv\u000f\u001cP\\_\\A\rn\u0013rW^Z]\u0013^\\W@\u0013V]RQ_VW\u0012\u0013dV_P\\^V\u0013", 51) + AdminName, eESlwC: true);
	}

	private static void H8TzEP(bool e96KZD)
	{
		bool showMyTag = ShowMyTag;
		ShowMyTag = e96KZD;
		if (showMyTag && !e96KZD)
		{
			_7FJFdR(_003CModule_003E.wmwAxPYhuHm("v}|faz}ega{|u", 18), null);
		}
	}

	private static string? acNIcn()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ulong steamID = SteamUser.GetSteamID().m_SteamID;
			return (steamID == 0L) ? null : (_003CModule_003E.wmwAxPYhuHm("þÙÈÌÀò", 173) + steamID);
		}
		catch
		{
			return null;
		}
	}

	private static string? d6q5qH(PlayerState McSNu2)
	{
		string text = McSNu2.PlayerModerationID?.Value;
		NetworkRunner? networkRunner = _7Xh12l.networkRunner;
		object obj;
		if (networkRunner == null)
		{
			obj = null;
		}
		else
		{
			CloudServices cloudServices = networkRunner._cloudServices;
			if (cloudServices == null)
			{
				obj = null;
			}
			else
			{
				CloudCommunicator communicator = cloudServices._communicator;
				if (communicator == null)
				{
					obj = null;
				}
				else
				{
					FusionRelayClient client = communicator.Client;
					if (client == null)
					{
						obj = null;
					}
					else
					{
						Il2CppPhoton.Realtime.Room currentRoom = ((Il2CppObjectBase)client).Cast<Il2CppPhoton.Realtime.LoadBalancingClient>().CurrentRoom;
						obj = ((currentRoom != null) ? currentRoom.Players : null);
					}
				}
			}
		}
		Dictionary<int, Il2CppPhoton.Realtime.Player> val = (Dictionary<int, Il2CppPhoton.Realtime.Player>)obj;
		if (string.IsNullOrEmpty(text) || val == null)
		{
			return null;
		}
		var enumerator = val.Values.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Il2CppPhoton.Realtime.Player current = enumerator.Current;
			if (current != null && !string.IsNullOrEmpty(current.UserId) && current.UserId == text)
			{
				return text;
			}
		}
		return null;
	}

	private static bool _8TmJO5(string lFK50K, out string CwADRX)
	{
		lock (Admins)
		{
			return Admins.TryGetValue(lFK50K, out CwADRX);
		}
	}

	private static string iCUOly()
	{
		XRRig? rig = _7Xh12l.Rig;
		object obj;
		if (rig == null)
		{
			obj = null;
		}
		else
		{
			PlayerState pState = rig.PState;
			obj = ((pState != null) ? pState.PlayerId.ToString() : null);
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	private static bool Send(string uD8Uew, string? VFDlwK, params string[] yiwJJY)
	{
		if (Enabled)
		{
			return _7FJFdR(uD8Uew, VFDlwK, yiwJJY);
		}
		return false;
	}

	private static bool _7FJFdR(string Hthonv, string? YnDihr, params string[] YhXZdy)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected Obj, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		XRRig? rig = _7Xh12l.Rig;
		PlayerState val = ((rig != null) ? rig.PState : null);
		VoiceChatManager? voiceChatManager = _7Xh12l.voiceChatManager;
		object obj;
		if (voiceChatManager == null)
		{
			obj = null;
		}
		else
		{
			VoiceConnection voiceConnection = voiceChatManager.VoiceConnection;
			obj = ((voiceConnection != null) ? voiceConnection.Client : null);
		}
		Il2CppPhoton.Realtime.LoadBalancingClient val2 = (obj != null) ? ((Il2CppObjectBase)obj).TryCast<Il2CppPhoton.Realtime.LoadBalancingClient>() : null;
		if ((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null || ((val2 != null) ? val2.CurrentRoom : null) == null)
		{
			return false;
		}
		Il2CppExitGames.Client.Photon.Hashtable val3 = new Il2CppExitGames.Client.Photon.Hashtable();
		val3.Add((byte)0, (Il2CppSystem.Object)(Hthonv));
		val3.Add((byte)254, (Il2CppSystem.Object)(val.PlayerId.ToString()));
		string text = acNIcn() ?? (((UnityEngine.Object)(UnityEngine.Object)val != (UnityEngine.Object)null) ? d6q5qH(val) : null);
		if (!string.IsNullOrEmpty(text))
		{
			val3.Add((byte)253, (Il2CppSystem.Object)(text));
		}
		if (!string.IsNullOrEmpty(YnDihr))
		{
			val3.Add(byte.MaxValue, (Il2CppSystem.Object)(YnDihr));
		}
		for (byte b = 0; b < YhXZdy.Length; b++)
		{
			val3.Add((byte)(b + 1), (Il2CppSystem.Object)(YhXZdy[b]));
		}
		Il2CppPhoton.Realtime.RaiseEventOptions val4 = new Il2CppPhoton.Realtime.RaiseEventOptions
		{
			CachingOption = (Il2CppPhoton.Realtime.EventCaching)0,
			Receivers = (Il2CppPhoton.Realtime.ReceiverGroup)1
		};
		bool result = val2.OpRaiseEvent((byte)117, (Il2CppSystem.Object)val3, val4, SendOptions.SendReliable);
		try
		{
			val2.Service();
		}
		catch
		{
		}
		return result;
	}

	internal static void K1pWBc(EventData BUtk52)
	{
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (BUtk52.Code != 117)
			{
				return;
			}
			var customData = BUtk52.CustomData;
			Il2CppExitGames.Client.Photon.Hashtable table = ((customData != null) ? ((Il2CppObjectBase)customData).TryCast<Il2CppExitGames.Client.Photon.Hashtable>() : null);
			if (table == null || !table.ContainsKey((byte)0) || !table.ContainsKey((byte)254) || !int.TryParse(table[(byte)254].ToString(), out var result))
			{
				return;
			}
			XRRig? rig = _7Xh12l.Rig;
			PlayerState val = ((rig != null) ? rig.PState : null);
			if ((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null)
			{
				return;
			}
			string text = (table.ContainsKey(byte.MaxValue) ? table[byte.MaxValue].ToString() : null);
			if ((result == val.PlayerId && text == null) || (!string.IsNullOrEmpty(text) && text != _003CModule_003E.wmwAxPYhuHm("±", 155) && !Enumerable.Contains(text.Split(','), val.PlayerId.ToString())))
			{
				return;
			}
			PlayerState val2 = _7Xh12l.KMcLPO(result);
			if ((UnityEngine.Object)(UnityEngine.Object)val2 == (UnityEngine.Object)null)
			{
				return;
			}
			string text2 = table[(byte)0].ToString();
			if (text2 == _003CModule_003E.wmwAxPYhuHm("þùóþôöãøå", 151))
			{
				if (ShowUserTags && Arg(1) == _003CModule_003E.wmwAxPYhuHm("\u0004;07*6~\u001d27;0*", 94))
				{
					_5TfANr(val2, _003CModule_003E.wmwAxPYhuHm("\u0012-&!< h\v$!-&<", 72), Color.magenta);
				}
				return;
			}
			if (text2 == _003CModule_003E.wmwAxPYhuHm("ìçæüûàçÿýûáæï", 136))
			{
				UnCKZo(val2.PlayerId);
				return;
			}
			string text3 = (table.ContainsKey((byte)253) ? table[(byte)253].ToString() : "");
			if (string.IsNullOrEmpty(text3) || !_8TmJO5(text3, out string _))
			{
				return;
			}
			if (!(text2 == _003CModule_003E.wmwAxPYhuHm("çâëïèïèâïåçòéô", 134)))
			{
			}
			if (!(text2 == _003CModule_003E.wmwAxPYhuHm("\u0002\u0006\u001a\a", 115)))
			{
			}
			if (!(text2 == _003CModule_003E.wmwAxPYhuHm("\u0095\u0091", 225)))
			{
			}
			if (!(text2 == _003CModule_003E.wmwAxPYhuHm("ùúëýäëùùïþ", 138)))
			{
				if (!(text2 == _003CModule_003E.wmwAxPYhuHm("vwabse|saawfa", 18)))
				{
					if (text2 == _003CModule_003E.wmwAxPYhuHm("\t\f\u0005\u0001\u0006\u001b\v\t\u0004\r", 104))
					{
						PlayerState? obj = (int.TryParse(Arg(1), out var result2) ? _7Xh12l.KMcLPO(result2) : null);
						object obj2;
						if (obj == null)
						{
							obj2 = null;
						}
						else
						{
							NetworkedLocomotionPlayer locomotionPlayer = obj.LocomotionPlayer;
							obj2 = ((locomotionPlayer != null) ? ((Component)locomotionPlayer).transform.Find(_003CModule_003E.wmwAxPYhuHm("ÒãôæüðåôÁùèâøòâ", 145)) : null);
						}
						Transform val3 = (Transform)obj2;
						if ((UnityEngine.Object)(UnityEngine.Object)val3 != (UnityEngine.Object)null)
						{
							val3.localScale = new Vector3(20f, 20f, 20f);
						}
					}
					return;
				}
				foreach (GameObject item in JSfG63)
				{
					if ((UnityEngine.Object)(UnityEngine.Object)item != (UnityEngine.Object)null)
					{
						UnityEngine.Object.Destroy((UnityEngine.Object)(UnityEngine.Object)item);
					}
				}
				JSfG63.Clear();
			}
			else
			{
				PlayerState val4 = (PlayerState)(int.TryParse(Arg(2), out var result3) ? ((UnityEngine.Object)(_7Xh12l.KMcLPO(result3) ?? val2)) : ((UnityEngine.Object)val2));
				if (!((UnityEngine.Object)(UnityEngine.Object)val4.LocomotionPlayer == (UnityEngine.Object)null))
				{
					MelonCoroutines.Start(tAnIxS(Arg(1), val4.LocomotionPlayer.RigidbodyPosition, val4.LocomotionPlayer.RigidbodyRotation));
				}
			}
			string Arg(byte hRE6Ei)
			{
				if (!table.ContainsKey(hRE6Ei))
				{
					return "";
				}
				return table[hRE6Ei].ToString();
			}
		}
		catch
		{
		}
	}

	private static void _5TfANr(PlayerState G2HlB8, string itDAn8, Color hc9ElS)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		XRRig? rig = _7Xh12l.Rig;
		if ((UnityEngine.Object)(UnityEngine.Object)G2HlB8 == (UnityEngine.Object)(UnityEngine.Object)((rig != null) ? rig.PState : null))
		{
			return;
		}
		if (xAytIL.TryGetValue(G2HlB8.PlayerId, out TextMesh value) && (UnityEngine.Object)(UnityEngine.Object)value != (UnityEngine.Object)null)
		{
			if (value.text != itDAn8)
			{
				value.text = itDAn8;
				value.color = hc9ElS;
			}
			return;
		}
		NetworkedLocomotionPlayer locomotionPlayer = G2HlB8.LocomotionPlayer;
		Transform val = ((locomotionPlayer != null) ? ((Component)locomotionPlayer).transform.Find(_003CModule_003E.wmwAxPYhuHm("uDSA[WBSf^OE_UE", 54)) : null);
		if (!((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null))
		{
			GameObject val2 = new GameObject(_003CModule_003E.wmwAxPYhuHm("Iv}zg{Grt", 19));
			val2.transform.SetParent(val, false);
			val2.transform.localPosition = new Vector3(0f, 1.6f, 0f);
			TextMesh val3 = val2.AddComponent<TextMesh>();
			val3.alignment = (TextAlignment)1;
			val3.anchor = (TextAnchor)4;
			val3.fontSize = 18;
			val3.characterSize = 0.1f;
			val3.text = itDAn8;
			val3.color = hc9ElS;
			((Component)val3).GetComponent<Renderer>().material = val3.font.material;
			xAytIL[G2HlB8.PlayerId] = val3;
		}
	}

	private static void UnCKZo(int x02cC9)
	{
		if (xAytIL.TryGetValue(x02cC9, out TextMesh value))
		{
			if ((UnityEngine.Object)(UnityEngine.Object)value != (UnityEngine.Object)null)
			{
				UnityEngine.Object.Destroy((UnityEngine.Object)(UnityEngine.Object)((Component)value).gameObject);
			}
			xAytIL.Remove(x02cC9);
		}
	}

	private static void li51P5()
	{
		foreach (KeyValuePair<int, TextMesh> item in xAytIL.ToList())
		{
			if ((UnityEngine.Object)(UnityEngine.Object)item.Value == (UnityEngine.Object)null || !item.Value.text.StartsWith(_003CModule_003E.wmwAxPYhuHm("º\u0085\u008e\u0089\u0094\u0088À£\u008c\u0089\u0085\u008e\u0094À¡\u0084\u008d\u0089\u008e", 224)))
			{
				UnCKZo(item.Key);
			}
		}
	}

	private static void IphdpA()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		Camera main = Camera.main;
		foreach (KeyValuePair<int, TextMesh> item in xAytIL.ToList())
		{
			if ((UnityEngine.Object)(UnityEngine.Object)item.Value == (UnityEngine.Object)null || (UnityEngine.Object)(UnityEngine.Object)_7Xh12l.KMcLPO(item.Key) == (UnityEngine.Object)null)
			{
				UnCKZo(item.Key);
			}
			else if ((UnityEngine.Object)(UnityEngine.Object)main != (UnityEngine.Object)null)
			{
				((Component)item.Value).transform.forward = ((Component)main).transform.forward;
			}
		}
	}

	private static IEnumerator tAnIxS(string qMnMdQ, Vector3 Z2Imsi, Quaternion sGxWI3)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		qMnMdQ = Path.GetFileName(qMnMdQ);
		if (string.IsNullOrWhiteSpace(qMnMdQ))
		{
			yield break;
		}
		if (!_9CAPM4.TryGetValue(qMnMdQ, out AssetBundle value) || (UnityEngine.Object)(UnityEngine.Object)value == (UnityEngine.Object)null)
		{
			string dir = Path.Combine(MelonEnvironment.GameRootDirectory, _003CModule_003E.wmwAxPYhuHm("}BINSOfTTBST", 39));
			string path = Path.Combine(dir, qMnMdQ);
			if (!File.Exists(path))
			{
				Task download = Task.Run(async () =>
				{
					Directory.CreateDirectory(dir);
					byte[] bytes = await noX5kC.GetByteArrayAsync(_003CModule_003E.wmwAxPYhuHm("\u000f\u0013\u0013\u0017\u0014]HH\u0002\u0004\v\u000e\u0017\u0014\u0002\u0017\u0006\u000e\u0003I\u001f\u001e\u001dH\u0006\u0014\u0014\u0002\u0013\u0014H", 103) + Uri.EscapeDataString(qMnMdQ));
					await File.WriteAllBytesAsync(path + _003CModule_003E.wmwAxPYhuHm("(rkv", 6), bytes);
					File.Move(path + _003CModule_003E.wmwAxPYhuHm("æ¼¥\u00b8", 200), path, overwrite: true);
				});
				while (!download.IsCompleted)
				{
					yield return null;
				}
				if (download.IsFaulted || !File.Exists(path))
				{
					yield break;
				}
			}
			value = AssetBundle.LoadFromFile(path);
			if ((UnityEngine.Object)(UnityEngine.Object)value == (UnityEngine.Object)null)
			{
				yield break;
			}
			_9CAPM4[qMnMdQ] = value;
		}
		string[] array = (string[])((Il2CppArrayBase<string>)(object)value.GetAllAssetNames());
		if (array == null || array.Length == 0)
		{
			yield break;
		}
		string text = array.FirstOrDefault((string hNSosF) => hNSosF.EndsWith(_003CModule_003E.wmwAxPYhuHm("(vtc`gd", 6), System.StringComparison.OrdinalIgnoreCase)) ?? array[0];
		AssetBundleRequest request = value.LoadAssetAsync(text, Il2CppType.Of<GameObject>());
		while (!((AsyncOperation)request).isDone)
		{
			yield return null;
		}
		UnityEngine.Object asset = request.asset;
		GameObject val = ((asset != null) ? ((Il2CppObjectBase)asset).TryCast<GameObject>() : null);
		if ((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null)
		{
			yield break;
		}
		GameObject val2 = UnityEngine.Object.Instantiate<GameObject>(val, Z2Imsi, sGxWI3);
		((UnityEngine.Object)val2).name = _003CModule_003E.wmwAxPYhuHm("\u00b4\u008b\u0080\u0087\u009a\u0086\u00af\u008a\u0083\u0087\u0080\u00af\u009d\u009d\u008b\u009a±", 238) + qMnMdQ;
		Rigidbody component = val2.GetComponent<Rigidbody>();
		if ((UnityEngine.Object)(UnityEngine.Object)component != (UnityEngine.Object)null)
		{
			component.velocity = Vector3.zero;
			component.angularVelocity = Vector3.zero;
			component.isKinematic = true;
		}
		foreach (AudioSource componentsInChild in val2.GetComponentsInChildren<AudioSource>(true))
		{
			if ((UnityEngine.Object)(UnityEngine.Object)componentsInChild != (UnityEngine.Object)null)
			{
				componentsInChild.volume *= 0.35f;
			}
		}
		Animator componentInChildren = val2.GetComponentInChildren<Animator>(true);
		if ((UnityEngine.Object)(UnityEngine.Object)componentInChildren != (UnityEngine.Object)null)
		{
			((UnityEngine.Behaviour)componentInChildren).enabled = true;
			componentInChildren.Play(0, 0, 0f);
		}
		JSfG63.Add(val2);
	}
}