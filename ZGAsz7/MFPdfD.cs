using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace ZGAsz7;

internal sealed class MFPdfD
{
	internal readonly string Name;

	internal readonly int DefaultWidth;

	internal readonly int DefaultHeight;

	internal readonly int MinWidth;

	internal readonly int MaxWidth;

	internal readonly int MinHeight;

	internal readonly int MaxHeight;

	internal float Scale;

	internal int Width;

	internal int Height;

	internal float Opacity;

	internal float X;

	internal float Y;

	internal bool Locked;

	internal bool Fps;

	internal bool Placed
	{
		get
		{
			if (X >= 0f)
			{
				return Y >= 0f;
			}
			return false;
		}
	}

	internal MFPdfD(string NFl94y, int V46P9r, int oTTnvc, int _7U6yFy, int MfY3qO, int ND9bYN, int tvIbVk)
	{
		Name = NFl94y;
		DefaultWidth = V46P9r;
		DefaultHeight = oTTnvc;
		MinWidth = _7U6yFy;
		MaxWidth = MfY3qO;
		MinHeight = ND9bYN;
		MaxHeight = tvIbVk;
		Reset();
	}

	internal void Reset()
	{
		Scale = 1f;
		Width = DefaultWidth;
		Height = DefaultHeight;
		Opacity = 1f;
		X = -1f;
		Y = -1f;
		Locked = false;
		Fps = true;
	}

	internal void Center()
	{
		X = (Y = -2f);
	}

	internal void _73UwKO(List<string> XrwPQh)
	{
		XrwPQh.Add(_003CModule_003E.wmwAxPYhuHm("\u00ad±\u0084", 248) + Name + _003CModule_003E.wmwAxPYhuHm("\u000446;2+", 87) + Scale.ToString(CultureInfo.InvariantCulture));
		XrwPQh.Add(_003CModule_003E.wmwAxPYhuHm("JVc", 31) + Name + _003CModule_003E.wmwAxPYhuHm("&\u0018\u0015\u0005\u0019\r", 113) + Width);
		XrwPQh.Add(_003CModule_003E.wmwAxPYhuHm("SOz", 6) + Name + _003CModule_003E.wmwAxPYhuHm("àÍÁÏÀÜÔ", 168) + Height);
		XrwPQh.Add(_003CModule_003E.wmwAxPYhuHm("plY", 37) + Name + _003CModule_003E.wmwAxPYhuHm("åÚËÉÃÞÓÖ", 170) + Opacity.ToString(CultureInfo.InvariantCulture));
		XrwPQh.Add(_003CModule_003E.wmwAxPYhuHm("ßÃö", 138) + Name + _003CModule_003E.wmwAxPYhuHm("?\u001b", 103) + Mathf.Max(-1f, X).ToString(CultureInfo.InvariantCulture));
		XrwPQh.Add(_003CModule_003E.wmwAxPYhuHm("ÚÆó", 143) + Name + _003CModule_003E.wmwAxPYhuHm("ôÑ", 173) + Mathf.Max(-1f, Y).ToString(CultureInfo.InvariantCulture));
		XrwPQh.Add(_003CModule_003E.wmwAxPYhuHm("ÝÁô", 136) + Name + _003CModule_003E.wmwAxPYhuHm("\u00b8\u009b\u0097\u009f\u0091\u0090\u0088", 244) + Locked);
		XrwPQh.Add(_003CModule_003E.wmwAxPYhuHm("ui\\", 32) + Name + _003CModule_003E.wmwAxPYhuHm("¤\u0092\u0091\u009e", 226) + Fps);
	}

	internal void HpazKs(string kcndMf, string CPolMb)
	{
		if (!kcndMf.StartsWith(Name))
		{
			return;
		}
		string text = kcndMf.Substring(Name.Length);
		bool flag = float.TryParse(CPolMb, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && !float.IsNaN(result) && !float.IsInfinity(result);
		string text2 = text;
		if (text2 == null)
		{
			return;
		}
		switch (text2.Length)
		{
		case 5:
			switch (text2[0])
			{
			case 'S':
				if (text2 == _003CModule_003E.wmwAxPYhuHm("]mobk", 14) && flag)
				{
					Scale = Mathf.Clamp(result, 0.5f, 2f);
				}
				break;
			case 'W':
				if (text2 == _003CModule_003E.wmwAxPYhuHm("Ôêç÷ë", 131))
				{
				}
				break;
			}
			break;
		case 6:
			switch (text2[0])
			{
			case 'H':
				if (text2 == _003CModule_003E.wmwAxPYhuHm("Zw{uzf", 18))
				{
				}
				break;
			case 'L':
				if (text2 == _003CModule_003E.wmwAxPYhuHm("c@LDJK", 47))
				{
					Locked = CPolMb == _003CModule_003E.wmwAxPYhuHm("$\u0002\u0005\u0015", 112);
				}
				break;
			}
			break;
		case 1:
			switch (text2[0])
			{
			case 'X':
				if (flag)
				{
					X = Mathf.Clamp(result, -1f, 10000f);
				}
				break;
			case 'Y':
				if (flag)
				{
					Y = Mathf.Clamp(result, -1f, 10000f);
				}
				break;
			}
			break;
		case 7:
			if (text2 == _003CModule_003E.wmwAxPYhuHm("Ñîÿý÷êç", 158))
			{
				if (flag)
				{
				}
				Opacity = Mathf.Clamp(result, 0.4f, 1f);
			}
			break;
		case 3:
			if (text2 == _003CModule_003E.wmwAxPYhuHm("³\u0085\u0086", 245))
			{
				Fps = CPolMb == _003CModule_003E.wmwAxPYhuHm("Êìëû", 158);
			}
			break;
		case 2:
		case 4:
			break;
		}
	}
}
