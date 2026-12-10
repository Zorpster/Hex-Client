using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSG.Airlock;
using Il2CppSG.Airlock.Customization;
using Il2CppSG.Airlock.Localization;
using Il2CppSG.Airlock.UI;
using MelonLoader;
using ntM78X;
using UnityEngine;
using Y5RQF1;

namespace ArmHCg;

internal static class g9dTVN
{
	private static QuickChatData? FrowH1;

	private static readonly System.Collections.Generic.List<int[]> thEMUn = new System.Collections.Generic.List<int[]>();

	private static readonly int[][] dY6fwb = new int[2][]
	{
		new int[6] { -2, 0, -1, -1, -1, -1 },
		new int[6] { -3, -1, -1, -1, -1, -1 }
	};

	private static readonly int[][] e9QYLz = new int[2][]
	{
		new int[6] { -5, -1, -1, -1, -1, -1 },
		new int[6] { -4, -1, -1, -1, -1, -1 }
	};

	internal static void mD5Ynf()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected I4, but got Unknown
		if (GHRyge.CosmeticsCached)
		{
			return;
		}
		CustomizationManager? obj = _7Xh12l.customizationManager ?? UnityEngine.Object.FindObjectOfType<CustomizationManager>(true);
		object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			CustomizationElementCollection elementCollection = obj._elementCollection;
			obj2 = ((elementCollection != null) ? elementCollection.AllCustomizationElements : null);
		}
		var val = (Il2CppSystem.Collections.Generic.List<CustomizationElement>)obj2;
		if (val != null)
		{
			GHRyge.Hats.Clear();
			GHRyge.Hands.Clear();
			GHRyge.Skins.Clear();
			GHRyge.Colors.Clear();
			int num = 0;
			var enumerator = val.GetEnumerator();
			while (enumerator.MoveNext())
			{
				var type = enumerator.Current.Type;
				((int)type switch
				{
					1 => GHRyge.Hats, 
					2 => GHRyge.Hands, 
					3 => GHRyge.Skins, 
					0 => GHRyge.Colors, 
					_ => null, 
				})?.Add(num);
				num++;
			}
			if (num != 0)
			{
				GHRyge.CosmeticsCached = true;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(68, 5);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.wmwAxPYhuHm("£\u0081\u0083\u0088\u0085\u0084À", 224));
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.wmwAxPYhuHm("3r``|pzrgvw3p|`~vgzp`2\u0019_|rwvw3", 19));
				defaultInterpolatedStringHandler.AppendFormatted(GHRyge.Hats.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.wmwAxPYhuHm("\u0003KBWP\u000f\u0003", 35));
				defaultInterpolatedStringHandler.AppendFormatted(GHRyge.Hands.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.wmwAxPYhuHm("$lej`w($", 4));
				defaultInterpolatedStringHandler.AppendFormatted(GHRyge.Skins.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.wmwAxPYhuHm("Û\u0088\u0090\u0092\u0095\u0088×Û", 251));
				defaultInterpolatedStringHandler.AppendFormatted(GHRyge.Colors.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.wmwAxPYhuHm("î\u00ad¡¢¡¼½à", 206));
				MelonLogger.Msg(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
	}

	internal static int[] tTdqDH(bool RvgFcI = false, bool m2RSH4 = false, bool _5X0VSa = false)
	{
		if (_5X0VSa)
		{
			return (int[])e9QYLz[UnityEngine.Random.Range(0, e9QYLz.Length)].Clone();
		}
		if (m2RSH4)
		{
			return (int[])dY6fwb[UnityEngine.Random.Range(0, dY6fwb.Length)].Clone();
		}
		if ((UnityEngine.Object)(UnityEngine.Object)FrowH1 == (UnityEngine.Object)null)
		{
			QuickChat val = UnityEngine.Object.FindObjectOfType<QuickChat>(true);
			QuickChatData val2 = ((val != null) ? val._quickChatData : null);
			if (((val2 != null) ? val2.Packs : null) == null)
			{
				throw new System.InvalidOperationException(_003CModule_003E.wmwAxPYhuHm("îÊÖÜÔ\u009fÜ×ÞË\u009fÖÌ\u009fÑÐË\u009fÍÚÞÛÆ\u0091", 191));
			}
			string[] source = new string[4] { val2.SubjectA, val2.SubjectB, val2.Location, val2.Sabotage };
			if (source.Any(string.IsNullOrEmpty))
			{
				throw new System.InvalidOperationException(_003CModule_003E.wmwAxPYhuHm("Pthbj,bi`u!qm`bdinmedsr!`sd!onu!sd`ex/", 1));
			}
			thEMUn.Clear();
			for (int i = 0; i < ((Il2CppArrayBase<CategoryPack>)(object)val2.Packs).Length; i++)
			{
				Il2CppReferenceArray<PhraseCategory> pack = ((Il2CppArrayBase<CategoryPack>)(object)val2.Packs)[i].Pack;
				if (pack == null)
				{
					continue;
				}
				for (int j = 0; j < ((Il2CppArrayBase<PhraseCategory>)(object)pack).Length; j++)
				{
					Il2CppReferenceArray<UserString> phrases = ((Il2CppArrayBase<PhraseCategory>)(object)pack)[j].Phrases;
					if (phrases == null)
					{
						continue;
					}
					for (int k = 0; k < ((Il2CppArrayBase<UserString>)(object)phrases).Length; k++)
					{
						UserString val3 = ((Il2CppArrayBase<UserString>)(object)phrases)[k];
						string text = ((val3 != null) ? val3.DefaultValue : null);
						if (text != null && !string.IsNullOrWhiteSpace(text) && !source.Any(text.Contains))
						{
							thEMUn.Add(new int[6] { i, j, k, -1, -1, -1 });
						}
					}
				}
			}
			FrowH1 = val2;
		}
		int count = thEMUn.Count;
		if (count == 0 && !RvgFcI)
		{
			throw new System.InvalidOperationException(_003CModule_003E.wmwAxPYhuHm("/\u000eA\u0002\u000e\f\u0011\r\u0004\u0015\u0004A\u0002\t\0\u0015A\u0011\t\u0013\0\u0012\u0004\u0012A\a\u000e\u0014\u000f\u0005^@", 97));
		}
		int num = UnityEngine.Random.Range(0, count + (RvgFcI ? dY6fwb.Length : 0));
		return (int[])((num < count) ? thEMUn[num] : dY6fwb[num - count]).Clone();
	}

	internal static string mGrl1N(PlayerState XsXsYJ)
	{
		if ((UnityEngine.Object)(UnityEngine.Object)XsXsYJ == (UnityEngine.Object)null)
		{
			return "";
		}
		string text = XsXsYJ.PlayerModerationID.Value ?? "";
		int num = text.IndexOf('_');
		string text2 = ((num >= 0) ? text.Substring(0, num) : "");
		if (!(text2 == _003CModule_003E.wmwAxPYhuHm("¦\u008e\u009f\u008a", 235)))
		{
			if (!(text2 == _003CModule_003E.wmwAxPYhuHm("\u0018?.*&", 75)))
			{
				if (!(text2 == _003CModule_003E.wmwAxPYhuHm("\u001a\u0019\u007f", 74)))
				{
					if (text2 == _003CModule_003E.wmwAxPYhuHm("\u008a³¹µ", 218))
					{
						return _003CModule_003E.wmwAxPYhuHm("©\u0090\u009a\u0096Ù\u00af«", 249);
					}
					return _003CModule_003E.wmwAxPYhuHm("\u009d\u00b8¾¹¾¹°ùù", 215);
				}
				return _003CModule_003E.wmwAxPYhuHm("¶\u008a\u0087\u009f\u0095\u0092\u0087\u0092\u008f\u0089\u0088Æ°\u00b4", 230);
			}
			if (XsXsYJ.Is3DPlayer)
			{
				return _003CModule_003E.wmwAxPYhuHm("iN_[W\u001a\t~", 58);
			}
			return _003CModule_003E.wmwAxPYhuHm("åÂÓ×Û\u0096àä", 182);
		}
		return _003CModule_003E.wmwAxPYhuHm("ðØÉÜ", 189);
	}
}