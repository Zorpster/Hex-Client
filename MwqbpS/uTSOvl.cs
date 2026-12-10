using System;
using System.Runtime.InteropServices;
using Il2CppValve.VR;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.XR;
using ZenithClient.Modules;
using Hand = ZenithClient.Modules.Hand;
using InputDevice = UnityEngine.XR.InputDevice;

namespace MwqbpS;

internal static class uTSOvl
{
	public static bool ForcePC;

	public static float Deadzone = 0.6f;

	public static float PressPoint = 0.55f;

	private const int HandCount = 2;

	private const int ButtonCount = 6;

	private const float RetryDelay = 1f;

	private static readonly InputDevice[] SvTGye = new InputDevice[2];

	private static readonly bool[] zgUweY = new bool[2];

	private static readonly bool[,] _74AwuK = new bool[2, 6];

	private static readonly bool[,] JhiVR1 = new bool[2, 6];

	private static readonly Vector2[] nkPCd6 = new Vector2[2];

	private static readonly bool[] _9acaUl = new bool[2];

	private static int RMQt0X = -1;

	private static float fypLXe;

	public static bool IsVR
	{
		get
		{
			DFEowv();
			if (!zgUweY[0])
			{
				return zgUweY[1];
			}
			return true;
		}
	}

	[DllImport("user32.dll")]
	private static extern short GetAsyncKeyState(int tETivj);

	internal static bool JUvjGC(int _9yCTMp)
	{
		if (_9yCTMp != 0)
		{
			return (GetAsyncKeyState(_9yCTMp) & 0x8000) != 0;
		}
		return false;
	}

	public static bool gvSlvg(Hand _4ajR0w, Btn _49DZsM)
	{
		DFEowv();
		return _74AwuK[(int)_4ajR0w, (int)_49DZsM];
	}

	public static bool eIU18v(Hand AJyKIe, Btn XGbh7y)
	{
		DFEowv();
		if (_74AwuK[(int)AJyKIe, (int)XGbh7y])
		{
			return !JhiVR1[(int)AJyKIe, (int)XGbh7y];
		}
		return false;
	}

	public static bool jwJIif(Hand QFRsi0, Btn VCFp6O)
	{
		DFEowv();
		if (JhiVR1[(int)QFRsi0, (int)VCFp6O])
		{
			return !_74AwuK[(int)QFRsi0, (int)VCFp6O];
		}
		return false;
	}

	public static Vector2 ZVotOW(Hand V7zsgm)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		DFEowv();
		return nkPCd6[(int)V7zsgm];
	}

	public static int _6Nyp14(Hand _3OLXyW)
	{
		DFEowv();
		float x = nkPCd6[(int)_3OLXyW].x;
		if (Mathf.Abs(x) < Deadzone)
		{
			_9acaUl[(int)_3OLXyW] = false;
			return 0;
		}
		if (_9acaUl[(int)_3OLXyW])
		{
			return 0;
		}
		_9acaUl[(int)_3OLXyW] = true;
		if (!(x > 0f))
		{
			return -1;
		}
		return 1;
	}

	public static bool Vz8aS6(Hand sDmvGq, out Vector3 X8uSkP, out Quaternion pGJ9ZQ)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		DFEowv();
		X8uSkP = Vector3.zero;
		pGJ9ZQ = Quaternion.identity;
		if (!zgUweY[(int)sDmvGq])
		{
			return false;
		}
		try
		{
			return SvTGye[(int)sDmvGq].TryGetFeatureValue(UnityEngine.XR.CommonUsages.devicePosition, out X8uSkP) && SvTGye[(int)sDmvGq].TryGetFeatureValue(UnityEngine.XR.CommonUsages.deviceRotation, out pGJ9ZQ);
		}
		catch
		{
			return false;
		}
	}

	public static void _6Hbodc(Hand y3Ll3v, float GFYzJq, float XyOFHt)
	{
		DFEowv();
		if (!zgUweY[(int)y3Ll3v])
		{
			return;
		}
		try
		{
			SvTGye[(int)y3Ll3v].SendHapticImpulse(0u, Mathf.Clamp01(GFYzJq), XyOFHt);
		}
		catch
		{
		}
	}

	private static void DFEowv()
	{
		if (RMQt0X == Time.frameCount)
		{
			return;
		}
		RMQt0X = Time.frameCount;
		Array.Copy(_74AwuK, JhiVR1, _74AwuK.Length);
		tVMNyI();
		for (int i = 0; i < 2; i++)
		{
			if (zgUweY[i])
			{
				X00rpT(i);
			}
			else
			{
				_8d86tN(i);
			}
		}
		if (!zgUweY[0] && !zgUweY[1])
		{
			UxyWwu();
		}
	}

	private static void tVMNyI()
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		if (ForcePC)
		{
			zgUweY[0] = false;
			zgUweY[1] = false;
			return;
		}
		try
		{
			zgUweY[0] = SvTGye[0].isValid;
			zgUweY[1] = SvTGye[1].isValid;
		}
		catch
		{
			zgUweY[0] = false;
			zgUweY[1] = false;
		}
		if ((zgUweY[0] && zgUweY[1]) || Time.unscaledTime < fypLXe)
		{
			return;
		}
		fypLXe = Time.unscaledTime + 1f;
		try
		{
			if (!zgUweY[0])
			{
				SvTGye[0] = InputDevices.GetDeviceAtXRNode((XRNode)4);
				zgUweY[0] = SvTGye[0].isValid;
			}
			if (!zgUweY[1])
			{
				SvTGye[1] = InputDevices.GetDeviceAtXRNode((XRNode)5);
				zgUweY[1] = SvTGye[1].isValid;
			}
		}
		catch
		{
			zgUweY[0] = false;
			zgUweY[1] = false;
		}
	}

	private static void X00rpT(int xMz4oz)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			InputDevice xCs29E = SvTGye[xMz4oz];
			_74AwuK[xMz4oz, 0] = YIDF1A(xMz4oz);
			_74AwuK[xMz4oz, 1] = Fkxq3g(xMz4oz);
			_74AwuK[xMz4oz, 2] = WecwFn(xCs29E, UnityEngine.XR.CommonUsages.primaryButton);
			_74AwuK[xMz4oz, 3] = WecwFn(xCs29E, UnityEngine.XR.CommonUsages.secondaryButton);
			_74AwuK[xMz4oz, 4] = WecwFn(xCs29E, UnityEngine.XR.CommonUsages.primary2DAxisClick);
			_74AwuK[xMz4oz, 5] = WecwFn(xCs29E, UnityEngine.XR.CommonUsages.menuButton);
			Vector2 val = default;
			nkPCd6[xMz4oz] = (xCs29E.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primary2DAxis, out val) ? val : Vector2.zero);
		}
		catch
		{
			_8d86tN(xMz4oz);
		}
	}

	private static bool YIDF1A(int _4bRWGe)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SteamVR_Input_Sources val = (SteamVR_Input_Sources)((_4bRWGe == 0) ? 1 : 2);
			return SteamVR_Actions.default_triggerPressed.GetAxis(val) >= PressPoint;
		}
		catch
		{
			return false;
		}
	}

	private static bool Fkxq3g(int jAHTPD)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SteamVR_Input_Sources val = (SteamVR_Input_Sources)((jAHTPD == 0) ? 1 : 2);
			return SteamVR_Actions.default_gripPressed.GetAxis(val) >= PressPoint;
		}
		catch
		{
			return false;
		}
	}

	private static bool QGL9zx(InputDevice i1oTw5, InputFeatureUsage<float> YhNZnL, InputFeatureUsage<bool> _8i4pUH)
	{
		float num = default;
		if (i1oTw5.TryGetFeatureValue(YhNZnL, out num))
		{
			return num >= PressPoint;
		}
		bool flag = default;
		return i1oTw5.TryGetFeatureValue(_8i4pUH, out flag) & flag;
	}

	private static bool WecwFn(InputDevice XCs29E, InputFeatureUsage<bool> mOKLRN)
	{
		bool flag = default;
		return XCs29E.TryGetFeatureValue(mOKLRN, out flag) & flag;
	}

	private static void _8d86tN(int RxuZ9f)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 6; i++)
		{
			_74AwuK[RxuZ9f, i] = false;
		}
		nkPCd6[RxuZ9f] = Vector2.zero;
	}

	private static void UxyWwu()
	{
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		Mouse current = Mouse.current;
		Keyboard current2 = Keyboard.current;
		if (current != null)
		{
			_74AwuK[1, 0] = current.leftButton.isPressed;
			_74AwuK[1, 1] = current.rightButton.isPressed;
			_74AwuK[1, 2] = current.middleButton.isPressed;
		}
		if (current2 != null)
		{
			bool isPressed = ((ButtonControl)current2.insertKey).isPressed;
			_74AwuK[1, 3] = ((ButtonControl)current2.fKey).isPressed;
			_74AwuK[1, 4] = isPressed;
			_74AwuK[1, 5] = isPressed;
			_74AwuK[0, 0] = ((ButtonControl)current2.eKey).isPressed;
			_74AwuK[0, 1] = ((ButtonControl)current2.qKey).isPressed;
			_74AwuK[0, 2] = ((ButtonControl)current2.rKey).isPressed;
			_74AwuK[0, 3] = ((ButtonControl)current2.gKey).isPressed;
			_74AwuK[0, 4] = isPressed;
			_74AwuK[0, 5] = isPressed;
			float num = (((ButtonControl)current2.rightArrowKey).isPressed ? 1f : 0f) - (((ButtonControl)current2.leftArrowKey).isPressed ? 1f : 0f);
			float num2 = (((ButtonControl)current2.upArrowKey).isPressed ? 1f : 0f) - (((ButtonControl)current2.downArrowKey).isPressed ? 1f : 0f);
			nkPCd6[0] = new Vector2(num, num2);
			nkPCd6[1] = nkPCd6[0];
		}
	}
}
