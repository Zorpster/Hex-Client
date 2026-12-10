using System;
using System.Collections.Generic;
using _4UkLzx;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSG.Airlock;
using Il2CppSG.Airlock.Network;
using Il2CppSG.Airlock.XR;
using Il2CppValve.VR;
using kgVAZH;
using MwqbpS;
using ntM78X;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Whr53t;
using x4m17F;
using Y5RQF1;
using ZenithClient;
using ZenithClient.Modules;
using ZGAsz7;

namespace ArCMp7;

internal sealed class roIXKv
{
	private sealed class Row
	{
		public string Label = "";

		public string Info = "";

		public bool Toggle;

		public bool On;

		public System.Action? Action;
	}

	private sealed class Button
	{
		public Rect Area;

		public Image Bg;

		public Image Bar;

		public Text Text;

		public System.Action? Click;

		public bool Selected;

		public bool Shown = true;

		public void Show(bool qSs5ag, bool Y2dJBH = true)
		{
			Shown = qSs5ag;
			((Behaviour)Text).enabled = qSs5ag;
			((Behaviour)Bg).enabled = qSs5ag & Y2dJBH;
			if (!qSs5ag)
			{
				((Behaviour)Bar).enabled = false;
			}
		}
	}

	private sealed class RowUi
	{
		public Button Button;

		public Image Track;

		public Image Knob;

		public Text Info;

		public float Slide;
	}

	private float ELUsia = 720f;

	private float _1l2p2n = 480f;

	private const float Scale = 0.0004f;

	private const float WristBack = 0.07f;

	private const float WristLift = 0.07f;

	private int Bhzl6V = 5;

	private int frUY2w = 8;

	private const float RowStep = 66f;

	private const float RowHeight = 58f;

	private const float ListTop = 76f;

	private const float ListLeft = 190f;

	private float nds4nB = 706f;

	private float k0w3mu = 422f;

	internal static readonly string[] ButtonNames = new string[6]
	{
		_003CModule_003E.wmwAxPYhuHm("º\u0093\u0090\u0082Ö\u00af", 246),
		_003CModule_003E.wmwAxPYhuHm("Ôýþì\u00b8À", 152),
		_003CModule_003E.wmwAxPYhuHm("Qx{i=Nit~v", 29),
		_003CModule_003E.wmwAxPYhuHm("\u00b4\u008f\u0081\u008e\u0092Æ¤", 230),
		_003CModule_003E.wmwAxPYhuHm("vMCLP\u0004e", 36),
		_003CModule_003E.wmwAxPYhuHm("\u008d¶\u00b8·«ÿ\u008c«¶¼\u00b4", 223)
	};

	private static Color MzImMo = new Color(0.045f, 0.04f, 0.085f, 0.97f);

	private static Color CgFovN = new Color(0.52f, 0.44f, 0.98f, 0.55f);

	private static readonly Color AhOrYA = new Color(1f, 1f, 1f, 0.07f);

	private static Color Hz9h0C = new Color(0.11f, 0.1f, 0.19f, 1f);

	private static Color wJHF3H = new Color(0.2f, 0.17f, 0.37f, 1f);

	private static Color cJA8kz = new Color(0.26f, 0.21f, 0.52f, 1f);

	private static Color _7c6gWx = new Color(0.52f, 0.44f, 0.98f, 1f);

	private static readonly Color K93USo = new Color(0.24f, 0.23f, 0.33f, 1f);

	private static readonly Color EnHbnH = new Color(0.6f, 0.6f, 0.72f, 1f);

	private static Sprite? _7HlEbz;

	private readonly ModuleManager _3IdQxN;

	private readonly System.Collections.Generic.List<Row> _8cvisk = new System.Collections.Generic.List<Row>();

	private readonly System.Collections.Generic.List<string> eAABai = new System.Collections.Generic.List<string>();

	private readonly System.Collections.Generic.List<Button> OIuYAp = new System.Collections.Generic.List<Button>();

	private readonly System.Collections.Generic.List<Button> kkcSOg = new System.Collections.Generic.List<Button>();

	private readonly System.Collections.Generic.List<System.Action> a1WIdM = new System.Collections.Generic.List<System.Action>();

	private const string LockedVip = "VIP ";

	private static readonly Color aPodIP = new Color(0.96f, 0.76f, 0.26f, 1f);

	private readonly System.Collections.Generic.List<RowUi> g0pAoe = new System.Collections.Generic.List<RowUi>();

	private GameObject? _6BBzqc;

	private Transform Rfn1HL;

	private CanvasGroup nsELpH;

	private Font hsfgZo;

	private Text _9mgNZv;

	private Text _9ZDRLd;

	private Text _8T58u3;

	private Button JPdVwS;

	private Button XNi9Dz;

	private Image tAgzNU;

	private Image lUqoAo;

	private Image _3pIfSf;

	private Image qvkhgT;

	private RawImage jAsA4U;

	private Image mqSbXb;

	private Button? sOQMS5;

	private Vector2 Z17al8;

	private Vector3 _35WFUO;

	private string O1xexT = "";

	private int _2HwVR0;

	private bool E9lVC7;

	private bool _7kVWV4;

	private bool kpY5Z2;

	private bool LHvTzh;

	private bool _1UeAef;

	private bool CoYn5F;

	private string UF17HC = "";

	private Vector2 Gd6Zzq;

	private Vector2 yw0uaQ;

	private RectTransform X4pqzz;

	private float _045zVs;

	private float lHEYi8;

	private float yb4kGY;

	private float I4mTel;

	private int MlWQsH;

	private PlayerState? K3CjGQ;

	private static readonly float[] nnM9oe = new float[6] { 0.75f, 0.9f, 1f, 1.15f, 1.3f, 1.5f };

	private static readonly float[] ZoiPqo = new float[5] { 600f, 720f, 840f, 960f, 1080f };

	private static readonly float[] hyV3p1 = new float[5] { 400f, 480f, 560f, 640f, 720f };

	private static readonly float[] Qaxgf3 = new float[5] { 1f, 0.9f, 0.8f, 0.7f, 0.6f };

	private const string SettingsPage = "Settings";

	private static readonly string[] BGYNuU = new string[4]
	{
		_003CModule_003E.wmwAxPYhuHm("çõé", 160),
		_003CModule_003E.wmwAxPYhuHm(">\u0016\u001d\u0006", 115),
		_003CModule_003E.wmwAxPYhuHm("þßÄÙÖÙÓÑÄÙßÞÃ", 176),
		_003CModule_003E.wmwAxPYhuHm("\u0091\u0095", 199)
	};

	private static readonly string[] OvnCpB = new string[4]
	{
		_003CModule_003E.wmwAxPYhuHm("°\u0098\u0093\u0088", 253),
		_003CModule_003E.wmwAxPYhuHm("\u0098¹¢¿°¿µ·¢¿¹\u00b8¥", 214),
		_003CModule_003E.wmwAxPYhuHm("§£", 241),
		_003CModule_003E.wmwAxPYhuHm("SA]", 20)
	};

	private string YVqYq7 = "";

	private string Lu3Y5N = "";

	internal static bool DeskMode
	{
		get
		{
			if (GHRyge.VipGuiBeta && ModuleManager.IsVip && !GHRyge.ForceVrMenu)
			{
				return !uTSOvl.IsVR;
			}
			return false;
		}
	}

	internal roIXKv(ModuleManager _6SN7kk)
	{
		_3IdQxN = _6SN7kk;
	}

	internal void Update()
	{
		try
		{
			Vj1lp1();
		}
		catch
		{
			if ((UnityEngine.Object)(UnityEngine.Object)_6BBzqc != (UnityEngine.Object)null)
			{
				UnityEngine.Object.Destroy((UnityEngine.Object)(UnityEngine.Object)_6BBzqc);
			}
			_6BBzqc = null;
			E9lVC7 = false;
		}
	}

	private void Vj1lp1()
	{
		if (!aQSaaC.Valid)
		{
			return;
		}
		bool flag = QSCXfh();
		bool flag2 = flag || uTSOvl.IsVR;
		bool flag3 = !flag2 && DeskMode;
		bool flag4 = flag || GHRyge.ForceVrMenu || (flag3 && MainGUI.Visible);
		string text = (flag3 ? (GHRyge.BetaLayout.Width + _003CModule_003E.wmwAxPYhuHm("ÿ", 135) + GHRyge.BetaLayout.Height) : _003CModule_003E.wmwAxPYhuHm("ÍÉ", 187));
		if (text != UF17HC)
		{
			if ((UnityEngine.Object)(UnityEngine.Object)_6BBzqc != (UnityEngine.Object)null)
			{
				UnityEngine.Object.Destroy((UnityEngine.Object)(UnityEngine.Object)_6BBzqc);
			}
			_6BBzqc = null;
			E9lVC7 = false;
			CoYn5F = false;
			lHEYi8 = 0f;
			UF17HC = text;
		}
		_1UeAef = flag3;
		if (flag4 != E9lVC7 || (E9lVC7 && (UnityEngine.Object)(UnityEngine.Object)_6BBzqc == (UnityEngine.Object)null))
		{
			Apj2QM(flag4);
		}
		if (!E9lVC7 || (UnityEngine.Object)(UnityEngine.Object)_6BBzqc == (UnityEngine.Object)null)
		{
			return;
		}
		_045zVs = Mathf.MoveTowards(_045zVs, 1f, Time.unscaledDeltaTime * 7f);
		_9eUHAe();
		JZWylb(flag2);
		if (Time.unscaledTime >= yb4kGY)
		{
			yb4kGY = Time.unscaledTime + 0.25f;
			CkuDR3();
		}
		if (_1UeAef)
		{
			obolGX();
			BUOlFC(Rear52: false);
			return;
		}
		Button button = sOQMS5;
		keZyiP(flag2);
		if (sOQMS5 != null && sOQMS5 != button)
		{
			uTSOvl._6Hbodc(Hand.Right, 0.2f, 0.01f);
		}
		bool flag5 = uTSOvl.gvSlvg(Hand.Right, Btn.Trigger);
		if (flag5 && !LHvTzh && sOQMS5 != null)
		{
			uTSOvl._6Hbodc(Hand.Right, 0.6f, 0.03f);
			sOQMS5.Click();
			yb4kGY = 0f;
		}
		LHvTzh = flag5;
		BUOlFC(flag5);
	}

	internal static void QCB81I()
	{
		GHRyge.BetaLayout.Reset();
	}

	private void obolGX()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		Mouse current = Mouse.current;
		sOQMS5 = null;
		_7kVWV4 = false;
		if (current == null)
		{
			return;
		}
		Vector2 val = ((InputControl<Vector2>)(object)((Pointer)current).position).ReadValue();
		Vector2 val2 = new Vector2(val.x, (float)Screen.height - val.y);
		Z17al8 = (val2 - yw0uaQ) / Rfn1HL.localScale.x;
		_7kVWV4 = Z17al8.x >= 0f && Z17al8.x <= ELUsia && Z17al8.y >= 0f && Z17al8.y <= _1l2p2n;
		if (_7kVWV4 && !CoYn5F)
		{
			foreach (Button item in OIuYAp)
			{
				if (item.Shown && item.Click != null && item.Area.Contains(Z17al8))
				{
					sOQMS5 = item;
					break;
				}
			}
		}
		bool isPressed = current.leftButton.isPressed;
		if (isPressed && !LHvTzh && _7kVWV4)
		{
			if (sOQMS5 != null)
			{
				sOQMS5.Click();
				yb4kGY = 0f;
			}
			else if (Z17al8.y < 64f && !GHRyge.BetaLayout.Locked)
			{
				CoYn5F = true;
				Gd6Zzq = val2 - yw0uaQ;
			}
		}
		if (CoYn5F)
		{
			if (isPressed)
			{
				Vector2 val3 = NfpCcm(val2 - Gd6Zzq);
				GHRyge.BetaLayout.X = val3.x;
				GHRyge.BetaLayout.Y = val3.y;
			}
			else
			{
				CoYn5F = false;
				_3IdQxN.Config.Save();
			}
		}
		LHvTzh = isPressed;
		float y = ((InputControl<Vector2>)(object)current.scroll).ReadValue().y;
		if (_7kVWV4 && y != 0f)
		{
			_8ZYtNE((!(y > 0f)) ? 1 : (-1));
		}
		MainGUI.MouseOverMenu = _7kVWV4 || CoYn5F;
	}

	private Vector2 NfpCcm(Vector2 jC0CSK)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		float scale = GHRyge.BetaLayout.Scale;
		return new Vector2(Mathf.Clamp(jC0CSK.x, 0f, Mathf.Max(0f, (float)Screen.width - ELUsia * scale)), Mathf.Clamp(jC0CSK.y, 0f, Mathf.Max(0f, (float)Screen.height - 64f * scale)));
	}

	private bool QSCXfh()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			int vRMenuButton = _3IdQxN.Config.VRMenuButton;
			SteamVR_Input_Sources val = (SteamVR_Input_Sources)((vRMenuButton < 3) ? 1 : 2);
			return (vRMenuButton % 3) switch
			{
				0 => SteamVR_Actions.default_secondaryButton.GetState(val), 
				1 => SteamVR_Actions.default_primaryButton.GetState(val), 
				_ => SteamVR_Actions.default_thumbstickClicked.GetState(val), 
			};
		}
		catch
		{
			return false;
		}
	}

	private static Transform? IsxbSh(bool EKA13Z)
	{
		XRRig rig = _7Xh12l.Rig;
		if ((UnityEngine.Object)(UnityEngine.Object)rig == (UnityEngine.Object)null)
		{
			return null;
		}
		XRHand val = (EKA13Z ? rig.LeftHand : rig.RightHand);
		if (!((UnityEngine.Object)(UnityEngine.Object)val != (UnityEngine.Object)null))
		{
			return null;
		}
		return val.RaycastTransform;
	}

	private void Apj2QM(bool E63V2g)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if (E63V2g && (UnityEngine.Object)(UnityEngine.Object)_6BBzqc == (UnityEngine.Object)null)
		{
			if (Time.unscaledTime < lHEYi8)
			{
				return;
			}
			lHEYi8 = Time.unscaledTime + 3f;
			KWaKnO();
		}
		if ((UnityEngine.Object)(UnityEngine.Object)_6BBzqc != (UnityEngine.Object)null)
		{
			_6BBzqc.SetActive(E63V2g);
		}
		E9lVC7 = E63V2g;
		if (E63V2g)
		{
			_2HwVR0 = 0;
			_045zVs = 0f;
			yb4kGY = 0f;
			kpY5Z2 = true;
			LHvTzh = true;
			if (!_1UeAef)
			{
				_35WFUO = SEzeUc(QSCXfh() || uTSOvl.IsVR);
			}
		}
	}

	private static void _9eUHAe()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		_7c6gWx = MainGUI.ThemeAccent;
		Hz9h0C = MainGUI.ThemeCard;
		cJA8kz = MainGUI.ThemeActive;
		MzImMo = new Color(MainGUI.ThemePanel.r, MainGUI.ThemePanel.g, MainGUI.ThemePanel.b, 0.97f);
		wJHF3H = Color.Lerp(Hz9h0C, cJA8kz, 0.45f);
		CgFovN = new Color(_7c6gWx.r, _7c6gWx.g, _7c6gWx.b, 0.55f);
	}

	private Vector3 SEzeUc(bool r8phgZ)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Transform val = (r8phgZ ? IsxbSh(EKA13Z: true) : null);
		if ((UnityEngine.Object)(UnityEngine.Object)val != (UnityEngine.Object)null)
		{
			return val.position - val.forward * 0.07f + Vector3.up * (0.07f + _1l2p2n * 0.0004f * 0.5f);
		}
		Transform transform = ((Component)Camera.main).transform;
		return transform.position + transform.forward * 0.55f;
	}

	private void JZWylb(bool TdJ8ek)
	{
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		if (_1UeAef)
		{
			float num = 1f - Mathf.Pow(1f - _045zVs, 3f);
			float scale = GHRyge.BetaLayout.Scale;
			Vector2 jC0CSK = ((!GHRyge.BetaLayout.Placed) ? new Vector2(((float)Screen.width - ELUsia * scale) * 0.5f, ((float)Screen.height - _1l2p2n * scale) * 0.5f) : new Vector2(GHRyge.BetaLayout.X, GHRyge.BetaLayout.Y));
			yw0uaQ = NfpCcm(jC0CSK);
			X4pqzz.anchoredPosition = new Vector2(yw0uaQ.x, 0f - yw0uaQ.y);
			Rfn1HL.localScale = Vector3.one * scale * (0.92f + 0.08f * num);
			nsELpH.alpha = num * GHRyge.BetaLayout.Opacity;
		}
		else
		{
			Transform transform = ((Component)Camera.main).transform;
			_35WFUO = Vector3.Lerp(_35WFUO, SEzeUc(TdJ8ek), 1f - Mathf.Exp(-20f * Time.unscaledDeltaTime));
			float num2 = 1f - Mathf.Pow(1f - _045zVs, 3f);
			float num3 = 0.0004f * (0.8f + 0.2f * num2);
			Quaternion val = Quaternion.LookRotation(_35WFUO - transform.position, Vector3.up);
			Rfn1HL.SetPositionAndRotation(_35WFUO + val * new Vector3((0f - ELUsia) * 0.5f, _1l2p2n * 0.5f, 0f) * num3, val);
			Rfn1HL.localScale = Vector3.one * num3;
			nsELpH.alpha = num2;
		}
	}

	private void keZyiP(bool hplnEU)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		sOQMS5 = null;
		_7kVWV4 = false;
		((Behaviour)tAgzNU).enabled = false;
		Transform val = (hplnEU ? IsxbSh(EKA13Z: false) : null);
		Vector3 val2;
		Vector3 val3;
		if ((UnityEngine.Object)(UnityEngine.Object)val != (UnityEngine.Object)null)
		{
			val2 = val.position;
			val3 = val.forward;
		}
		else
		{
			Mouse current = Mouse.current;
			if (hplnEU || current == null)
			{
				return;
			}
			Ray val4 = Camera.main.ScreenPointToRay((Vector2)(((InputControl<Vector2>)(object)((Pointer)current).position).ReadValue()));
			val2 = val4.origin;
			val3 = val4.direction;
		}
		float num = Vector3.Dot(val3, Rfn1HL.forward);
		float num2 = ((num > 0.05f) ? (Vector3.Dot(Rfn1HL.position - val2, Rfn1HL.forward) / num) : 0f);
		if (num2 > 0f)
		{
			Vector3 val5 = Rfn1HL.InverseTransformPoint(val2 + val3 * num2);
			Z17al8 = new Vector2(val5.x, 0f - val5.y);
			_7kVWV4 = Z17al8.x >= 0f && Z17al8.x <= ELUsia && Z17al8.y >= 0f && Z17al8.y <= _1l2p2n;
		}
		if (_7kVWV4)
		{
			foreach (Button item in OIuYAp)
			{
				if (item.Shown && item.Click != null && item.Area.Contains(Z17al8))
				{
					sOQMS5 = item;
					break;
				}
			}
		}
		if (!((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null))
		{
			Vector3 val6 = Vector3.ProjectOnPlane(((Component)Camera.main).transform.position - val2, val3);
			RectTransform rectTransform = ((Graphic)tAgzNU).rectTransform;
			((Transform)rectTransform).SetPositionAndRotation(val2, Quaternion.LookRotation(val6, val3));
			rectTransform.sizeDelta = new Vector2(4f, (_7kVWV4 ? num2 : 0.2f) / Rfn1HL.localScale.x);
			((Graphic)tAgzNU).color = (Color)(_7kVWV4 ? _7c6gWx : new Color(_7c6gWx.r, _7c6gWx.g, _7c6gWx.b, 0.35f));
			((Behaviour)tAgzNU).enabled = true;
		}
	}

	private int vtzRpY()
	{
		return Mathf.Max(1, Mathf.CeilToInt((float)_8cvisk.Count / (float)Bhzl6V));
	}

	private void _8ZYtNE(int yVdlHW)
	{
		_2HwVR0 = Mathf.Clamp(_2HwVR0 + yVdlHW, 0, vtzRpY() - 1);
		kpY5Z2 = true;
	}

	private void CkuDR3()
	{
		eAABai.Clear();
		bool isVip = ModuleManager.IsVip;
		bool flag = _3IdQxN.Modules.Exists((ModuleInfo q7xhdG) => q7xhdG.Category == _003CModule_003E.wmwAxPYhuHm(" ?&", 118));
		if (isVip & flag)
		{
			eAABai.Add(_003CModule_003E.wmwAxPYhuHm("ÛÄÝ", 141));
		}
		foreach (ModuleInfo module in _3IdQxN.Modules)
		{
			if (!eAABai.Contains(module.Category) && module.Category != _003CModule_003E.wmwAxPYhuHm("¥º£", 243) && (module.Category != _003CModule_003E.wmwAxPYhuHm("+\u000e\a\u0003\u0004", 106) || _2neYFX.Enabled))
			{
				eAABai.Add(module.Category);
			}
		}
		eAABai.Add(_003CModule_003E.wmwAxPYhuHm("\u0093\u00af¢º¦±°", 195));
		if (!isVip & flag)
		{
			eAABai.Add(_003CModule_003E.wmwAxPYhuHm("£¼¥Õ", 245));
		}
		eAABai.Add(_003CModule_003E.wmwAxPYhuHm("\u008a¼\u00ad\u00ad°·¾ª", 217));
		if (!eAABai.Contains(O1xexT) || O1xexT == _003CModule_003E.wmwAxPYhuHm("çøá\u0091", 177))
		{
			O1xexT = eAABai[0];
		}
		_8cvisk.Clear();
		if (O1xexT == _003CModule_003E.wmwAxPYhuHm("\u00035$$9>7#", 80))
		{
			Buihhb();
			return;
		}
		if (O1xexT != _003CModule_003E.wmwAxPYhuHm("[gjrnyx", 11))
		{
			foreach (ModuleInfo module2 in _3IdQxN.Modules)
			{
				if (!(module2.Category != O1xexT))
				{
					ModuleInfo item = module2;
					_8cvisk.Add(new Row
					{
						Label = NzEVrW(item.Name),
						Info = pf8PJr(item.Name, item.ReadDetail?.Invoke() ?? item.Detail),
						Toggle = !item.IsAction,
						On = item.Enabled,
						Action = () =>
						{
							_3IdQxN.Trigger(item);
						}
					});
				}
			}
			return;
		}
		PlayerState val = ModuleManager.Target();
		if ((UnityEngine.Object)(UnityEngine.Object)val != (UnityEngine.Object)(UnityEngine.Object)K3CjGQ)
		{
			K3CjGQ = val;
			_2HwVR0 = 0;
			kpY5Z2 = true;
		}
		if ((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null)
		{
			mqpQRa();
			return;
		}
		PlayerState leaving = val;
		_8cvisk.Add(new Row
		{
			Label = _003CModule_003E.wmwAxPYhuHm("\u00b8¤¤Æåçï¤ðë¤ôèåýáö÷", 132),
			Info = _003CModule_003E.wmwAxPYhuHm("ePCVTEX_V\u0011", 49) + val.NetworkName.Value,
			Action = () =>
			{
				_3IdQxN.DisablePlayerToggles(leaving);
				GHRyge.SelectedPlayer = null;
			}
		});
		foreach (PlayerActionInfo playerAction in _3IdQxN.PlayerActions)
		{
			PlayerActionInfo item2 = playerAction;
			bool stateful = item2.ReadToggle != null && item2.SetToggle != null;
			_8cvisk.Add(new Row
			{
				Label = NzEVrW(item2.Label),
				Info = pf8PJr(item2.Label, item2.Detail),
				Toggle = stateful,
				On = (stateful && (UnityEngine.Object)(UnityEngine.Object)val != (UnityEngine.Object)null && item2.ReadToggle(val)),
				Action = () =>
				{
					PlayerState val2 = ModuleManager.Target();
					if (!((UnityEngine.Object)(UnityEngine.Object)val2 == (UnityEngine.Object)null))
					{
						if (stateful)
						{
							item2.SetToggle(val2, !item2.ReadToggle(val2));
						}
						else
						{
							item2.Run(val2);
						}
					}
				}
			});
		}
	}

	private static string NzEVrW(string cPMpRC)
	{
		if (!cPMpRC.EndsWith(_003CModule_003E.wmwAxPYhuHm("\u0080ûèý", 160)))
		{
			return cPMpRC;
		}
		return _003CModule_003E.wmwAxPYhuHm("Í\u0092\u009e\u009d\u009e\u0083ÌÒ·Å²ÃÅ°Ïª¹¬ÍÞ\u0092\u009e\u009d\u009e\u0083ÏÑÑ", 241) + cPMpRC.Substring(0, cPMpRC.Length - 4);
	}

	private void mqpQRa()
	{
		XRRig? rig = _7Xh12l.Rig;
		PlayerState self = ((rig != null) ? rig.PState : null);
		SpawnManager? spawn = _7Xh12l.Spawn;
		var val = ((spawn != null) ? spawn.ActivePlayerStates : null);
		if (val == null || (UnityEngine.Object)(UnityEngine.Object)self == (UnityEngine.Object)null)
		{
			_8cvisk.Add(new Row
			{
				Label = _003CModule_003E.wmwAxPYhuHm("\u00b8\u0099Ö\u0086\u009a\u0097\u008f\u0093\u0084\u0085Ö\u0090\u0099\u0083\u0098\u0092", 246),
				Info = _003CModule_003E.wmwAxPYhuHm("rWQV\u0018Y\u0018TWZZA\u0018LW\u0018K]]\u0018HTYA]JK", 56)
			});
			return;
		}
		List<PlayerState> list = new List<PlayerState>();
		var enumerator = val.GetEnumerator();
		while (enumerator.MoveNext())
		{
			PlayerState current = enumerator.Current;
			if ((UnityEngine.Object)(UnityEngine.Object)current != (UnityEngine.Object)null)
			{
				list.Add(current);
			}
		}
		list.Sort((PlayerState L9G7GI, PlayerState bXiIPj) => (L9G7GI.PlayerId != self.PlayerId) ? ((bXiIPj.PlayerId == self.PlayerId) ? 1 : bXiIPj.PlayerId.CompareTo(L9G7GI.PlayerId)) : (-1));
		foreach (PlayerState item in list)
		{
			PlayerState target = item;
			_8cvisk.Add(new Row
			{
				Label = target.NetworkName.Value + ((target.PlayerId == self.PlayerId) ? _003CModule_003E.wmwAxPYhuHm("\u00a0\u00a0\u00a8Ùïõ©", 128) : ""),
				Info = _7Xh12l.cluxVB(target) + _003CModule_003E.wmwAxPYhuHm("55i55\\Q5", 21) + target.PlayerId,
				Action = () =>
				{
					GHRyge.SelectedPlayer = target;
				}
			});
		}
	}

	private static float nKKhG3(float TYDxjl, float[] Uxp0bd)
	{
		for (int i = 0; i < Uxp0bd.Length; i++)
		{
			if (Mathf.Abs(Uxp0bd[i] - TYDxjl) < 0.001f)
			{
				return Uxp0bd[(i + 1) % Uxp0bd.Length];
			}
		}
		return Uxp0bd[0];
	}

	private static string pf8PJr(string hLKcIA, string mvZBHY)
	{
		string text = XkGgbD.Tlb3Qx(hLKcIA);
		if (text.Length <= 0)
		{
			return mvZBHY;
		}
		return text;
	}

	private void BUOlFC(bool Rear52)
	{
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0654: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < kkcSOg.Count; i++)
		{
			Button button = kkcSOg[i];
			button.Show(i < eAABai.Count);
			if (button.Shown)
			{
				bool flag = eAABai[i] == _003CModule_003E.wmwAxPYhuHm("fy`\u0010", 48);
				button.Text.text = eAABai[i];
				bool flag2 = flag || eAABai[i] == _003CModule_003E.wmwAxPYhuHm("\u008c\u0093\u008a", 218);
				((Graphic)button.Text).color = (Color)((!flag2) ? Color.white : (flag ? new Color(aPodIP.r, aPodIP.g, aPodIP.b, 0.45f) : aPodIP));
				button.Text.fontStyle = (FontStyle)(flag2 ? 1 : 0);
				button.Text.text = (flag ? _003CModule_003E.wmwAxPYhuHm("? 9IIA\u0005\u0006\n\u0002\f\r@", 105) : eAABai[i]);
				button.Click = (flag ? null : a1WIdM[i]);
				button.Selected = eAABai[i] == O1xexT;
			}
		}
		int num = vtzRpY();
		_2HwVR0 = Mathf.Min(_2HwVR0, num - 1);
		bool enabled;
		for (int j = 0; j < g0pAoe.Count; j++)
		{
			RowUi rowUi = g0pAoe[j];
			int num2 = _2HwVR0 * Bhzl6V + j;
			Row row = ((num2 < _8cvisk.Count) ? _8cvisk[num2] : null);
			bool flag3 = row?.Toggle ?? false;
			rowUi.Button.Show(row != null, row?.Action != null);
			rowUi.Button.Click = row?.Action;
			Image track = rowUi.Track;
			enabled = (((Behaviour)rowUi.Knob).enabled = flag3);
			((Behaviour)track).enabled = enabled;
			((Behaviour)rowUi.Info).enabled = row != null;
			if (row != null)
			{
				rowUi.Button.Text.text = row.Label;
				rowUi.Info.text = row.Info;
				((Graphic)rowUi.Button.Text).color = ((row.Action != null) ? Color.white : EnHbnH);
				if (flag3)
				{
					float num3 = (row.On ? 1f : 0f);
					rowUi.Slide = (kpY5Z2 ? num3 : Mathf.MoveTowards(rowUi.Slide, num3, Time.unscaledDeltaTime * 9f));
					((Graphic)rowUi.Track).color = Color.Lerp(K93USo, _7c6gWx, rowUi.Slide);
					((Graphic)rowUi.Knob).rectTransform.anchoredPosition = new Vector2(nds4nB - 57f + rowUi.Slide * 22f, 0f - (76f + (float)j * 66f + 20f));
				}
			}
		}
		kpY5Z2 = false;
		((Graphic)_3pIfSf).color = CgFovN;
		((Graphic)qvkhgT).color = MzImMo;
		((Graphic)jAsA4U).color = _7c6gWx;
		((Graphic)lUqoAo).color = new Color(_7c6gWx.r, _7c6gWx.g, _7c6gWx.b, 0.6f);
		foreach (Button item in OIuYAp)
		{
			((Graphic)item.Bar).color = _7c6gWx;
			if (item.Shown)
			{
				((Graphic)item.Bg).color = ((item == sOQMS5) ? wJHF3H : (item.Selected ? cJA8kz : Hz9h0C));
				((Behaviour)item.Bar).enabled = item == sOQMS5 || item.Selected;
			}
		}
		_9mgNZv.text = ((O1xexT == _003CModule_003E.wmwAxPYhuHm("¤\u0098\u0095\u008d\u0091\u0086\u0087", 244) && (UnityEngine.Object)(UnityEngine.Object)K3CjGQ != (UnityEngine.Object)null) ? K3CjGQ.NetworkName.Value : O1xexT);
		_8T58u3.text = _2HwVR0 + 1 + _003CModule_003E.wmwAxPYhuHm(")&)", 9) + num;
		MlWQsH++;
		if (Time.unscaledTime - I4mTel >= 0.5f)
		{
			_9ZDRLd.text = Mathf.RoundToInt((float)MlWQsH / (Time.unscaledTime - I4mTel)) + _003CModule_003E.wmwAxPYhuHm("j\f\u001a\u0019", 74);
			I4mTel = Time.unscaledTime;
			MlWQsH = 0;
		}
		((Behaviour)_9ZDRLd).enabled = !_1UeAef || GHRyge.BetaLayout.Fps;
		Image val = lUqoAo;
		enabled = (((Behaviour)mqSbXb).enabled = _7kVWV4 && !_1UeAef);
		((Behaviour)val).enabled = enabled;
		if (_7kVWV4)
		{
			float num4 = (Rear52 ? 12f : 20f);
			((Graphic)lUqoAo).rectTransform.sizeDelta = new Vector2(num4, num4);
			((Graphic)lUqoAo).rectTransform.anchoredPosition = new Vector2(Z17al8.x - num4 * 0.5f, 0f - (Z17al8.y - num4 * 0.5f));
			((Graphic)mqSbXb).rectTransform.anchoredPosition = new Vector2(Z17al8.x - 4f, 0f - (Z17al8.y - 4f));
		}
	}

	private void KWaKnO()
	{
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected Obj, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected Obj, but got Unknown
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0728: Unknown result type (might be due to invalid IL or missing references)
		//IL_0753: Unknown result type (might be due to invalid IL or missing references)
		//IL_077c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e9: Unknown result type (might be due to invalid IL or missing references)
		OIuYAp.Clear();
		kkcSOg.Clear();
		a1WIdM.Clear();
		g0pAoe.Clear();
		Text val = UnityEngine.Object.FindObjectOfType<Text>(true);
		hsfgZo = (((UnityEngine.Object)(UnityEngine.Object)val != (UnityEngine.Object)null && (UnityEngine.Object)(UnityEngine.Object)val.font != (UnityEngine.Object)null) ? val.font : Resources.GetBuiltinResource<Font>(_003CModule_003E.wmwAxPYhuHm("\u008a£¡§¥¿\u0094³\u00a8²\u00af«£è²²\u00a0", 198)));
		ELUsia = (_1UeAef ? ((float)GHRyge.BetaLayout.Width) : 720f);
		_1l2p2n = (_1UeAef ? ((float)GHRyge.BetaLayout.Height) : 480f);
		nds4nB = ELUsia - 14f;
		k0w3mu = _1l2p2n - 58f;
		Bhzl6V = Mathf.Max(1, (int)((k0w3mu - 76f) / 66f));
		frUY2w = 8;
		float num = Mathf.Min(42f, (_1l2p2n - 76f - 24f) / (float)frUY2w);
		_6BBzqc = new GameObject(_003CModule_003E.wmwAxPYhuHm("\u0019&-*7+m\u0015\u0011\u000e&-6", 67));
		UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(UnityEngine.Object)_6BBzqc);
		Canvas val2 = _6BBzqc.AddComponent<Canvas>();
		val2.renderMode = (RenderMode)((!_1UeAef) ? 2 : 0);
		val2.sortingOrder = 32000;
		if (_1UeAef)
		{
			GameObject val3 = new GameObject(_003CModule_003E.wmwAxPYhuHm("\f25?4,", 91));
			val3.transform.SetParent(_6BBzqc.transform, false);
			X4pqzz = val3.AddComponent<RectTransform>();
			nsELpH = val3.AddComponent<CanvasGroup>();
			Rfn1HL = val3.transform;
		}
		else
		{
			nsELpH = _6BBzqc.AddComponent<CanvasGroup>();
			Rfn1HL = _6BBzqc.transform;
			X4pqzz = _6BBzqc.GetComponent<RectTransform>();
		}
		RectTransform x4pqzz = X4pqzz;
		Vector2 anchorMin = (X4pqzz.anchorMax = new Vector2(0f, 1f));
		x4pqzz.anchorMin = anchorMin;
		X4pqzz.sizeDelta = new Vector2(ELUsia, _1l2p2n);
		X4pqzz.pivot = new Vector2(0f, 1f);
		_3pIfSf = xsjsLz(-2f, -2f, ELUsia + 4f, _1l2p2n + 4f, CgFovN, 24f);
		qvkhgT = xsjsLz(0f, 0f, ELUsia, _1l2p2n, MzImMo, 22f);
		jAsA4U = new GameObject(_003CModule_003E.wmwAxPYhuHm("~]U]", 50)).AddComponent<RawImage>();
		((Component)jAsA4U).transform.SetParent(Rfn1HL, false);
		jAsA4U.texture = (Texture)(UnityEngine.Object)MainGUI.Logo;
		((Graphic)jAsA4U).color = _7c6gWx;
		((Graphic)jAsA4U).raycastTarget = false;
		rcKuaa(((Graphic)jAsA4U).rectTransform, 16f, 12f, 40f, 40f);
		SNxevs(62f, 12f, 120f, 24f, 19, (TextAnchor)3, Color.white, VpYk8p: true, _003CModule_003E.wmwAxPYhuHm("àÿôóîò", 186));
		SNxevs(62f, 34f, 120f, 16f, 11, (TextAnchor)3, EnHbnH, VpYk8p: false, (ModuleManager.IsVip ? _003CModule_003E.wmwAxPYhuHm("C\\E5VY\\P[A5", 21) : _003CModule_003E.wmwAxPYhuHm("¹¶³¿\u00b4®Ú", 250)) + GHRyge.version);
		_9mgNZv = SNxevs(192f, 14f, 300f, 36f, 20, (TextAnchor)3, Color.white, VpYk8p: true, "");
		_9ZDRLd = SNxevs(nds4nB - 160f, 14f, 158f, 36f, 12, (TextAnchor)5, EnHbnH, VpYk8p: false, "");
		xsjsLz(16f, 63f, ELUsia - 32f, 1f, AhOrYA, 0f);
		for (int i = 0; i < frUY2w; i++)
		{
			int index = i;
			Button button = eEymbW(16f, 76f + (float)i * num, 158f, num - 6f, 14, (TextAnchor)3);
			button.Click = () =>
			{
				O1xexT = eAABai[index];
				_2HwVR0 = 0;
				kpY5Z2 = true;
			};
			a1WIdM.Add(button.Click);
			kkcSOg.Add(button);
		}
		for (int num2 = 0; num2 < Bhzl6V; num2++)
		{
			float num3 = 76f + (float)num2 * 66f;
			RowUi rowUi = new RowUi
			{
				Button = eEymbW(190f, num3, nds4nB - 190f, 58f, 16, (TextAnchor)3),
				Info = SNxevs(206f, num3 + 31f, nds4nB - 190f - 100f, 20f, 12, (TextAnchor)3, EnHbnH, VpYk8p: false, ""),
				Track = xsjsLz(nds4nB - 60f, num3 + 17f, 46f, 24f, K93USo, 12f),
				Knob = xsjsLz(nds4nB - 57f, num3 + 20f, 18f, 18f, Color.white, 9f)
			};
			((Graphic)rowUi.Button.Text).rectTransform.anchoredPosition = new Vector2(206f, 0f - (num3 + 8f));
			((Graphic)rowUi.Button.Text).rectTransform.sizeDelta = new Vector2(nds4nB - 190f - 100f, 24f);
			g0pAoe.Add(rowUi);
		}
		JPdVwS = eEymbW(190f, k0w3mu, 96f, 36f, 14, (TextAnchor)4);
		JPdVwS.Text.text = _003CModule_003E.wmwAxPYhuHm("ÆÚÚª\u0088\u009f\u008c", 250);
		JPdVwS.Click = () =>
		{
			_8ZYtNE(-1);
		};
		XNi9Dz = eEymbW(nds4nB - 96f, k0w3mu, 96f, 36f, 14, (TextAnchor)4);
		XNi9Dz.Text.text = _003CModule_003E.wmwAxPYhuHm("©\u0082\u009f\u0093ÇÇÙ", 231);
		XNi9Dz.Click = () =>
		{
			_8ZYtNE(1);
		};
		_8T58u3 = SNxevs(286f, k0w3mu, nds4nB - 190f - 192f, 36f, 13, (TextAnchor)4, EnHbnH, VpYk8p: false, "");
		tAgzNU = xsjsLz(0f, 0f, 4f, 4f, _7c6gWx, 0f);
		((Graphic)tAgzNU).rectTransform.pivot = new Vector2(0.5f, 0f);
		lUqoAo = xsjsLz(0f, 0f, 20f, 20f, new Color(_7c6gWx.r, _7c6gWx.g, _7c6gWx.b, 0.6f), 10f);
		mqSbXb = xsjsLz(0f, 0f, 8f, 8f, Color.white, 4f);
	}

	private Button eEymbW(float D6qAZI, float _48OXLj, float _0tVYvz, float udjsJB, int xU9Au2, TextAnchor ksNbfl)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		Button button = new Button
		{
			Area = new Rect(D6qAZI, _48OXLj, _0tVYvz, udjsJB),
			Bg = xsjsLz(D6qAZI, _48OXLj, _0tVYvz, udjsJB, Hz9h0C, 10f),
			Bar = xsjsLz(D6qAZI + 4f, _48OXLj + udjsJB * 0.5f - 8f, 3f, 16f, _7c6gWx, 1.5f),
			Text = SNxevs(D6qAZI + 16f, _48OXLj, _0tVYvz - 32f, udjsJB, xU9Au2, ksNbfl, Color.white, VpYk8p: false, "")
		};
		OIuYAp.Add(button);
		return button;
	}

	private Image xsjsLz(float _0EykVv, float YOTI9F, float _9mbZ08, float bgL1gz, Color b6h9EA, float BTz57J)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject(_003CModule_003E.wmwAxPYhuHm("Ïâõ", 141));
		val.transform.SetParent(Rfn1HL, false);
		Image val2 = val.AddComponent<Image>();
		((Graphic)val2).color = b6h9EA;
		((Graphic)val2).raycastTarget = false;
		if (BTz57J > 0f)
		{
			val2.sprite = _8mXTKv();
			val2.type = (UnityEngine.UI.Image.Type)1;
			val2.pixelsPerUnitMultiplier = 31f / BTz57J;
		}
		rcKuaa(((Graphic)val2).rectTransform, _0EykVv, YOTI9F, _9mbZ08, bgL1gz);
		return val2;
	}

	private Text SNxevs(float z2TwEq, float Yh8Yrf, float fCh0el, float UiVOJH, int jqdXMa, TextAnchor U6NlDq, Color TZGACe, bool VpYk8p, string bKUzcm)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject(_003CModule_003E.wmwAxPYhuHm("×æû÷", 131));
		val.transform.SetParent(Rfn1HL, false);
		Text val2 = val.AddComponent<Text>();
		val2.font = hsfgZo;
		val2.fontSize = jqdXMa;
		val2.fontStyle = (FontStyle)(VpYk8p ? 1 : 0);
		val2.alignment = U6NlDq;
		((Graphic)val2).color = TZGACe;
		val2.text = bKUzcm;
		((Graphic)val2).raycastTarget = false;
		rcKuaa(((Graphic)val2).rectTransform, z2TwEq, Yh8Yrf, fCh0el, UiVOJH);
		return val2;
	}

	private static void rcKuaa(RectTransform iMVB7U, float D2pEUT, float UvEFDd, float XqmTkV, float DMlA1S)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = (iMVB7U.pivot = new Vector2(0f, 1f));
		Vector2 anchorMin = (iMVB7U.anchorMax = val);
		iMVB7U.anchorMin = anchorMin;
		iMVB7U.anchoredPosition = new Vector2(D2pEUT, 0f - UvEFDd);
		iMVB7U.sizeDelta = new Vector2(XqmTkV, DMlA1S);
	}

	private static Sprite _8mXTKv()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(UnityEngine.Object)_7HlEbz != (UnityEngine.Object)null)
		{
			return _7HlEbz;
		}
		Texture2D val = new Texture2D(64, 64, (TextureFormat)4, false)
		{
			hideFlags = (HideFlags)61
		};
		Color32[] array = new Color32[4096];
		for (int i = 0; i < 64; i++)
		{
			for (int j = 0; j < 64; j++)
			{
				Vector2 val2 = new Vector2((float)j + 0.5f, (float)i + 0.5f);
				Vector2 val3 = new Vector2(Mathf.Clamp(val2.x, 31f, 33f), Mathf.Clamp(val2.y, 31f, 33f));
				float num = Mathf.Clamp01(31.5f - Vector2.Distance(val2, val3));
				array[i * 64 + j] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(num * 255f));
			}
		}
		val.SetPixels32((Il2CppStructArray<Color32>)(array));
		val.Apply();
		_7HlEbz = Sprite.Create(val, new Rect(0f, 0f, 64f, 64f), new Vector2(0.5f, 0.5f), 100f, 0u, (SpriteMeshType)0, new Vector4(31f, 31f, 31f, 31f));
		((UnityEngine.Object)_7HlEbz).hideFlags = (HideFlags)61;
		return _7HlEbz;
	}

	private void Buihhb()
	{
		if (YVqYq7 == _003CModule_003E.wmwAxPYhuHm("!3/", 102) && !ModuleManager.IsVip)
		{
			YVqYq7 = "";
		}
		if (YVqYq7 != Lu3Y5N)
		{
			Lu3Y5N = YVqYq7;
			_2HwVR0 = 0;
			kpY5Z2 = true;
		}
		if (YVqYq7.Length == 0)
		{
			bool isVip = ModuleManager.IsVip;
			string[] array = (isVip ? BGYNuU : OvnCpB);
			foreach (string text in array)
			{
				string target = text;
				bool flag = text == _003CModule_003E.wmwAxPYhuHm("øêö", 191) && !isVip;
				_8cvisk.Add(new Row
				{
					Label = ((text == _003CModule_003E.wmwAxPYhuHm("R@\\", 21)) ? (flag ? _003CModule_003E.wmwAxPYhuHm("Ö\u0089\u0085\u0086\u0085\u0098×ÉÒ«Ò«Ó\u00afÔ\u00ad¿£ÖÅ\u0089\u0085\u0086\u0085\u0098ÔÊÊÖ\u0089\u0085\u0086\u0085\u0098×ÉÝ«ÜÜÙÚÔÖ\u0088Ô¼£ºÖÅ\u0088ÔÖÅ\u0089\u0085\u0086\u0085\u0098Ô", 234) : _003CModule_003E.wmwAxPYhuHm("UG[22.q}~}`/1T&Q &S,.p,D[B.=p,.=q}~}`,", 18)) : text),
					Info = (flag ? _003CModule_003E.wmwAxPYhuHm("êõì\u009cÓÒÐÅ", 188) : ASzuNf(text)),
					Action = (flag ? null : ((Action)(() =>
					{
						YVqYq7 = target;
					})))
				});
			}
		}
		else
		{
			_8cvisk.Add(new Row
			{
				Label = _003CModule_003E.wmwAxPYhuHm("\u0089\u0095\u0095÷ÔÖÞ\u0095ÁÚ\u0095ÆÐÁÁÜÛÒÆ", 181),
				Info = YVqYq7 + _003CModule_003E.wmwAxPYhuHm("\u000f\\J[[FAH\\", 47),
				Action = () =>
				{
					YVqYq7 = "";
				}
			});
			if (YVqYq7 == _003CModule_003E.wmwAxPYhuHm("O]A", 8))
			{
				hm8UMY();
			}
			else if (YVqYq7 == _003CModule_003E.wmwAxPYhuHm("ðØÓÈ", 189))
			{
				Rnbjja();
			}
			else if (YVqYq7 == _003CModule_003E.wmwAxPYhuHm("\u0088©²\u00af\u00a0\u00af¥§²\u00af©\u00a8µ", 198))
			{
				Ov2sts();
			}
			else
			{
				PQLcGz();
			}
		}
	}

	private static string ASzuNf(string mGL8Cg)
	{
		if (!(mGL8Cg == _003CModule_003E.wmwAxPYhuHm("·¥¹", 240)))
		{
			if (!(mGL8Cg == _003CModule_003E.wmwAxPYhuHm("\u00a8\u0080\u008b\u0090", 229)))
			{
				if (mGL8Cg == _003CModule_003E.wmwAxPYhuHm("\u009f¾¥\u00b8·\u00b8²°¥\u00b8¾¿¢", 209))
				{
					return _003CModule_003E.wmwAxPYhuHm("æÁÙ\u008eÏÀÊ\u008eÙÆËÜË\u008eÀÁÚÇÈÇÍÏÚÇÁÀÝ\u008eÝÆÁÙ", 174);
				}
				return _003CModule_003E.wmwAxPYhuHm("im\u001fRZQJ\u001f]JKKPQ\u001f^Q[\u001fPOKVPQL", 63);
			}
			return _003CModule_003E.wmwAxPYhuHm("oS^V^\u0017\u001bLZO^IVZIP\u001bZU_\u001bRUOIT", 59);
		}
		return _003CModule_003E.wmwAxPYhuHm("\u0099§\u00a0ª¡¹âî\u00ad»½º¡£îº¦«£«î\u00af\u00a0ªî¬«º\u00afî¡¾º§¡\u00a0½", 206);
	}

	private void wg3BQ9(string xwzYf7, string Txi6hQ, bool ZdUtWY, bool H7CPo5, System.Action sf2gBv)
	{
		_8cvisk.Add(new Row
		{
			Label = xwzYf7,
			Info = Txi6hQ,
			Toggle = ZdUtWY,
			On = H7CPo5,
			Action = () =>
			{
				sf2gBv();
				_3IdQxN.Config.Save();
			}
		});
	}

	private void Rnbjja()
	{
		MainConfig config = _3IdQxN.Config;
		wg3BQ9(_003CModule_003E.wmwAxPYhuHm("Õýöí\u00b8Ìðýõý", 152), config.MenuTheme, ZdUtWY: false, H7CPo5: false, () =>
		{
			config.MenuTheme = MainGUI.NextTheme(config.MenuTheme, 1);
		});
		wg3BQ9(_003CModule_003E.wmwAxPYhuHm("\u0085\u00ad¦½è\u0083\u00ad±", 200), MainGUI.KeyName(config.MenuKey) + _003CModule_003E.wmwAxPYhuHm("WW\vWW\u0014\u001f\u0016\u0019\u0010\u0012W\u001e\u0003W\u001e\u0019W\u0003\u001f\u0012W\u0014\u001b\u0016\u0004\u0004\u001e\u0014W\u001a\u0012\u0019\u0002", 119), ZdUtWY: false, H7CPo5: false, () =>
		{
		});
		wg3BQ9(_003CModule_003E.wmwAxPYhuHm("\u00ad\u0081\u009c\u0080\u008b\u009cÎ¹\u008f\u009a\u008b\u009c\u0083\u008f\u009c\u0085", 238), _003CModule_003E.wmwAxPYhuHm("gXSTIU\u001dI\\Z\u001dTS\u001dIUX\u001d^ROSXO", 61), ZdUtWY: true, config.ShowWatermark, () =>
		{
			config.ShowWatermark = !config.ShowWatermark;
		});
		wg3BQ9(_003CModule_003E.wmwAxPYhuHm("jMWQL", 35), _003CModule_003E.wmwAxPYhuHm("æÚ×Ï\u0096ÂÞÓ\u0096ßØÂÄÙ\u0096ÁÞÓØ\u0096ÂÞÓ\u0096ÛÓØÃ\u0096ÚÙ×ÒÅ", 182), ZdUtWY: true, config.ShowIntro, () =>
		{
			config.ShowIntro = !config.ShowIntro;
		});
		wg3BQ9(_003CModule_003E.wmwAxPYhuHm("kPQ^L\u0015{TQ[S\u0018LW\u0018~YNWJQL]", 56), _003CModule_003E.wmwAxPYhuHm("\u0099¾½µñ¢¹\u00b8·¥ñ°¿µñ²½\u00b8²ºñ°ñ¼¾µñ¥¾ñ·°§¾£\u00b8¥\u00b4ñ\u00b8¥", 209), ZdUtWY: true, GHRyge.ShiftFavorite, () =>
		{
			GHRyge.ShiftFavorite = !GHRyge.ShiftFavorite;
		});
	}

	private void Ov2sts()
	{
		wg3BQ9(_003CModule_003E.wmwAxPYhuHm("\u0092©®¶á\u008f®µ\u00a8§\u00a8¢\u00a0µ\u00a8®\u00af²", 193), _003CModule_003E.wmwAxPYhuHm("úÅÚ\u008aßÚÙ\u008aÝÂÏÄ\u008aÇÅÎÙ\u008aÞßØÄ\u008aÅÄ\u008aÅØ\u008aÅÌÌ", 170), ZdUtWY: true, GHRyge.ShowNotifications, () =>
		{
			GHRyge.ShowNotifications = !GHRyge.ShowNotifications;
		});
		wg3BQ9(_003CModule_003E.wmwAxPYhuHm("\u0004%>#,#)+>#%$9j\u0005$j\u001e%:", 74), _003CModule_003E.wmwAxPYhuHm("§\u0091\u0082\u0094Ã\u0082\u0081\u008c\u0095\u0086Ã\u0086\u0095\u0086\u0091\u009a\u0097\u008b\u008a\u008d\u0084Ã\u0086\u008f\u0090\u0086", 227), ZdUtWY: true, GHRyge.NotificationsOnTop, () =>
		{
			GHRyge.NotificationsOnTop = !GHRyge.NotificationsOnTop;
		});
		wg3BQ9(_003CModule_003E.wmwAxPYhuHm("Tuns|sy{nsut:Nsw\u007f", 26), GHRyge.NotificationTime.ToString(_003CModule_003E.wmwAxPYhuHm("öèö", 198)) + _003CModule_003E.wmwAxPYhuHm("\u0093ÀÖÐÜÝ×À", 179), ZdUtWY: false, H7CPo5: false, () =>
		{
			GHRyge.NotificationTime = ((GHRyge.NotificationTime >= 10f) ? 1f : (GHRyge.NotificationTime + 1f));
		});
		wg3BQ9(_003CModule_003E.wmwAxPYhuHm("nOTIFICATION\0sCALE", 32), GHRyge.NotificationScale.ToString(_003CModule_003E.wmwAxPYhuHm("PNP", 96)) + _003CModule_003E.wmwAxPYhuHm("i", 17), ZdUtWY: false, H7CPo5: false, () =>
		{
			GHRyge.NotificationScale = ((GHRyge.NotificationScale >= 2f) ? 0.5f : (Mathf.Round((GHRyge.NotificationScale + 0.1f) * 10f) / 10f));
		});
		wg3BQ9(_003CModule_003E.wmwAxPYhuHm("ö×ÌÑÞÑÛÙÌÑ×Ö\u0098è×ËÑÌÑ×Ö", 184), GHRyge.NotificationCorners[GHRyge.NotificationCorner], ZdUtWY: false, H7CPo5: false, () =>
		{
			GHRyge.NotificationCorner = (GHRyge.NotificationCorner + 1) % GHRyge.NotificationCorners.Length;
		});
		wg3BQ9(_003CModule_003E.wmwAxPYhuHm("\u0014%34`\u000e/4)&)#!4)/.", 64), _003CModule_003E.wmwAxPYhuHm("m[PZ\u001eQP[\u001eJQ\u001eM[[\u001eVQI\u001eWJ\u001eRQQUM", 62), ZdUtWY: false, H7CPo5: false, () =>
		{
			XhuKLn.cG434o(_003CModule_003E.wmwAxPYhuHm("\u0083ä»·\u00b4·ªå»¡¹¶æ\u008c\u009d\u008b\u008cä÷»·\u00b4·ªæ\u0085ø\u0096·¬±¾±»¹¬±·¶«ø¹ª½ø\u00af·ª³±¶¿", 216), eESlwC: true);
		});
	}

	private void PQLcGz()
	{
		MainConfig config = _3IdQxN.Config;
		wg3BQ9(_003CModule_003E.wmwAxPYhuHm("\u008b\u008fý\u0090\u00b8³\u00a8ý\u009f\u00a8©©²³", 221), ButtonNames[config.VRMenuButton], ZdUtWY: false, H7CPo5: false, () =>
		{
			config.VRMenuButton = (config.VRMenuButton + 1) % ButtonNames.Length;
		});
		wg3BQ9(_003CModule_003E.wmwAxPYhuHm("Cjwf`%SW%H`kp%Ju`k", 5), _003CModule_003E.wmwAxPYhuHm("3\u001d\u001d\b\vX\f\u0010\u001dX.*X\u0015\u001d\u0016\rX\r\bX\u0019\u0016\u001cX\f\r\n\u0016\vX\f\u0010\u001dX\u001a\u001d\f\u0019X\u0017\u001e\u001e", 120), ZdUtWY: true, GHRyge.ForceVrMenu, () =>
		{
			GHRyge.ForceVrMenu = !GHRyge.ForceVrMenu;
		});
	}

	private void hm8UMY()
	{
		MainConfig config = _3IdQxN.Config;
		MFPdfD layout = GHRyge.BetaLayout;
		wg3BQ9(_003CModule_003E.wmwAxPYhuHm("EZC3TFZ3Qvgr", 19), _1UeAef ? _003CModule_003E.wmwAxPYhuHm("¹\u0098\u009f\u0083Í\u0082\u008b\u008bÍ\u0099\u0082Í\u008a\u0082Í\u008f\u008c\u008e\u0086Í\u0099\u0082Í\u0099\u0085\u0088Í\u008e\u0081\u008c\u009e\u009e\u0084\u008eÍ\u0080\u0088\u0083\u0098", 237) : _003CModule_003E.wmwAxPYhuHm("Üúì©ýáàú©äìçü©æç©ÙÊ©àçúýìèí©æï©ýáì©êåèúúàê©æçì", 137), ZdUtWY: true, GHRyge.VipGuiBeta, () =>
		{
			GHRyge.VipGuiBeta = !GHRyge.VipGuiBeta;
		});
		wg3BQ9(_003CModule_003E.wmwAxPYhuHm("íÛÝÚÁÃ\u008eúÆËÃË", 174), (config.MenuTheme == MainGUI.CustomThemeName) ? _003CModule_003E.wmwAxPYhuHm("\u0098¿ñ¤¢\u00b4", 209) : _003CModule_003E.wmwAxPYhuHm("Êÿî¾êñ¾ëíû¾÷ê", 158), ZdUtWY: true, config.MenuTheme == MainGUI.CustomThemeName, () =>
		{
			config.MenuTheme = ((config.MenuTheme == MainGUI.CustomThemeName) ? _003CModule_003E.wmwAxPYhuHm("t[VDD^T", 55) : MainGUI.CustomThemeName);
		});
		int preset = MainGUI.CurrentPreset();
		wg3BQ9(_003CModule_003E.wmwAxPYhuHm("`\\QYQ\u0014dFQGQ@", 52), (preset < 0) ? _003CModule_003E.wmwAxPYhuHm("Pf`g|~3p|\u007f|a`", 19) : (_003CModule_003E.wmwAxPYhuHm("Ïíúìúë¿", 159) + (preset + 1) + _003CModule_003E.wmwAxPYhuHm("s<5s", 83) + MainGUI.PresetCount), ZdUtWY: false, H7CPo5: false, () =>
		{
			MainGUI.ApplyPreset(preset + 1);
			config.MenuTheme = MainGUI.CustomThemeName;
		});
		wg3BQ9(_003CModule_003E.wmwAxPYhuHm("²\u008e\u0083\u008b\u0083Æµ\u0092\u009f\u008a\u0083", 230), MainGUI.StyleName, ZdUtWY: false, H7CPo5: false, () =>
		{
			GHRyge.CustomThemeStyle = (GHRyge.CustomThemeStyle + 1) % 6;
			config.MenuTheme = MainGUI.CustomThemeName;
		});
		wg3BQ9(_003CModule_003E.wmwAxPYhuHm("Õâôâó§Óïâêâ§Äèëèõô", 135), _003CModule_003E.wmwAxPYhuHm("\u0084§¥\u00adæ²©æ²®£æ¢£\u00a0§³ª²æ¡\u00b4§¢\u00af£\u00a8²", 198), ZdUtWY: false, H7CPo5: false, MainGUI.ResetCustomColors);
		if (_1UeAef)
		{
			wg3BQ9(_003CModule_003E.wmwAxPYhuHm("Ñëøç", 130), layout.Scale.ToString(_003CModule_003E.wmwAxPYhuHm("\u00a8¶\u00a8\u00a8", 152)) + _003CModule_003E.wmwAxPYhuHm("2", 74), ZdUtWY: false, H7CPo5: false, () =>
			{
				layout.Scale = nKKhG3(layout.Scale, nnM9oe);
			});
			wg3BQ9(_003CModule_003E.wmwAxPYhuHm("Ýãîþâ", 138), layout.Width + _003CModule_003E.wmwAxPYhuHm("÷§\u00af", 215), ZdUtWY: false, H7CPo5: false, () =>
			{
				layout.Width = (int)nKKhG3(layout.Width, ZoiPqo);
			});
			wg3BQ9(_003CModule_003E.wmwAxPYhuHm("r_S]RN", 58), layout.Height + _003CModule_003E.wmwAxPYhuHm("\u0099ÉÁ", 185), ZdUtWY: false, H7CPo5: false, () =>
			{
				layout.Height = (int)nKKhG3(layout.Height, hyV3p1);
			});
			wg3BQ9(_003CModule_003E.wmwAxPYhuHm("Ðïþüöëæ", 159), Mathf.RoundToInt(layout.Opacity * 100f) + _003CModule_003E.wmwAxPYhuHm("V", 115), ZdUtWY: false, H7CPo5: false, () =>
			{
				layout.Opacity = nKKhG3(layout.Opacity, Qaxgf3);
			});
			wg3BQ9(_003CModule_003E.wmwAxPYhuHm("hKGO\u0004tKWMPMKJ", 36), _003CModule_003E.wmwAxPYhuHm("·\u0090\u008b\u0094Ä\u0090\u008c\u0081Ä\u008c\u0081\u0085\u0080\u0081\u0096Ä\u0082\u0096\u008b\u0089Ä\u0080\u0096\u0085\u0083\u0083\u008d\u008a\u0083Ä\u0090\u008c\u0081Ä\u0089\u0081\u008a\u0091", 228), ZdUtWY: true, layout.Locked, () =>
			{
				layout.Locked = !layout.Locked;
			});
			wg3BQ9(_003CModule_003E.wmwAxPYhuHm("îÕÒÊ\u009dûíî", 189), _003CModule_003E.wmwAxPYhuHm("WAB1r~d\u007fetc1x\u007f1eyt1ytputc", 17), ZdUtWY: true, layout.Fps, () =>
			{
				layout.Fps = !layout.Fps;
			});
			wg3BQ9(_003CModule_003E.wmwAxPYhuHm("¡\u0087\u008c\u0096\u0087\u0090Â\u00af\u0087\u008c\u0097", 226), _003CModule_003E.wmwAxPYhuHm("\"\0\u0019\nO\u001b\a\nO\u0002\n\u0001\u001aO\r\u000e\f\u0004O\u001b\0O\u001b\a\nO\u0002\u0006\v\v\u0003\n", 111), ZdUtWY: false, H7CPo5: false, () =>
			{
				layout.X = (layout.Y = -1f);
			});
			wg3BQ9(_003CModule_003E.wmwAxPYhuHm("]j|j{/HZF", 15), _003CModule_003E.wmwAxPYhuHm("\u009c¹\u00b8ì©º©¾µì»¥¢\u00a8£»ì£¼\u00b8¥£¢ì®\u00ad\u00af§ì\u00b8£ì\u00a8©ª\u00ad¹\u00a0\u00b8", 204), ZdUtWY: false, H7CPo5: false, QCB81I);
		}
	}

	static roIXKv()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
	}
}