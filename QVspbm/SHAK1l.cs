using System;
using Il2CppInterop.Runtime.InteropTypes;
using MelonLoader;
using ntM78X;
using UnityEngine;

namespace QVspbm;

internal static class SHAK1l
{
	private static Func<string, IntPtr, float, bool, bool>? _3r5PNU;

	private static bool Z6woFD;

	internal static void GcDKSz(Func<string, IntPtr, float, bool, bool> Fdyire)
	{
		_3r5PNU = Fdyire;
		Z6woFD = false;
	}

	internal static bool sLtlhW(string IuMYyM, IntPtr Kw9zIg = default(IntPtr), float sqH9KR = 0f, bool _1bsOIC = true)
	{
		if (_3r5PNU != null)
		{
			return _3r5PNU(IuMYyM, Kw9zIg, sqH9KR, _1bsOIC);
		}
		if (!Z6woFD)
		{
			MelonLogger.Warning(_003CModule_003E.wmwAxPYhuHm("Kdqls`%vfwluq%wpkk`w%lv%kjq%lklqldil\u007f`a+", 5));
			Z6woFD = true;
		}
		return false;
	}

	internal static bool _1YoI62(string IAkB6x, float oAQc2r = 0f, bool eJgzGw = true)
	{
		if (_7Xh12l.InGame && (UnityEngine.Object)(UnityEngine.Object)_7Xh12l.Rig != (UnityEngine.Object)null)
		{
			return sLtlhW(IAkB6x, ((Il2CppObjectBase)_7Xh12l.Rig).Pointer, oAQc2r, eJgzGw);
		}
		return false;
	}

	internal static void eiqWlH(string pqyVqq, bool _9gCjdN, float w6hWmF = 0f)
	{
		if (!_1YoI62(pqyVqq, w6hWmF, _9gCjdN))
		{
			throw new System.InvalidOperationException(pqyVqq + _003CModule_003E.wmwAxPYhuHm("0s\u007fe|t0~\u007fd0be~0y~0S;;>", 16));
		}
	}
}
