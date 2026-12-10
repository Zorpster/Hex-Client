using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using MelonLoader;
using Whr53t;

namespace _4KTtZa;

internal static class _5GPejk
{
	private static readonly HashSet<string> w2o0YB = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase)
	{
		_003CModule_003E.wmwAxPYhuHm("ÀÏÞÈØËÃÄÙ\u008aÎÅÞÚÏÏÁ", 170),
		_003CModule_003E.wmwAxPYhuHm("éâùýèèæ»¹", 141),
		_003CModule_003E.wmwAxPYhuHm("\u0003\t\u0014\u0017\u001e", 103),
		_003CModule_003E.wmwAxPYhuHm(";1,/&:'", 95),
		_003CModule_003E.wmwAxPYhuHm("\u008b\u008e\u0091\u0092\u009b", 226),
		_003CModule_003E.wmwAxPYhuHm("\u00af¤¿»®®\u00a0", 203),
		_003CModule_003E.wmwAxPYhuHm("\u0086\u0091\u0092\u0098\u0091\u0097\u0080\u009b\u0086", 244),
		_003CModule_003E.wmwAxPYhuHm("ªµ³\u00b4¤¥£\u00af\u00ad°©¬¥", 192),
		_003CModule_003E.wmwAxPYhuHm("36>;)7", 90),
		_003CModule_003E.wmwAxPYhuHm("\u008a\u008f\u0087\u0082\u0090\u008eÕ×", 227),
		_003CModule_003E.wmwAxPYhuHm("\u0015\u0014E\u0015\u001e\u0005", 113),
		_003CModule_003E.wmwAxPYhuHm("Â\u008c\u008eÞØÝ", 186),
		_003CModule_003E.wmwAxPYhuHm("I\u0002\u0003USV", 49),
		_003CModule_003E.wmwAxPYhuHm("µ¶¶£¾\u00b8½", 218),
		_003CModule_003E.wmwAxPYhuHm("ëõòøþû", 156),
		_003CModule_003E.wmwAxPYhuHm(" '!", 67),
		_003CModule_003E.wmwAxPYhuHm("[AFQ", 53),
		_003CModule_003E.wmwAxPYhuHm("ØÕÐ", 177),
		_003CModule_003E.wmwAxPYhuHm("\u001a\u0017\u0012EG", 115),
		_003CModule_003E.wmwAxPYhuHm("ÁÌÉÏ", 168),
		_003CModule_003E.wmwAxPYhuHm("øõðö§¥", 145),
		_003CModule_003E.wmwAxPYhuHm("ÛÔÕØÎÝ", 188),
		_003CModule_003E.wmwAxPYhuHm("\u00b8³\u00b4»\u00a8£\u00b4³\u00b4°»", 218),
		_003CModule_003E.wmwAxPYhuHm("µ¦£¦µ¢õ", 199),
		_003CModule_003E.wmwAxPYhuHm("gqppav", 4),
		_003CModule_003E.wmwAxPYhuHm("\0\u0001\r\u001f", 104),
		_003CModule_003E.wmwAxPYhuHm("[__G\\[FKVWPGUUW@", 50),
		_003CModule_003E.wmwAxPYhuHm("\u009a\u0091\u009c\u0098\u008d\u009c\u0097\u009e\u0090\u0097\u009c", 249),
		_003CModule_003E.wmwAxPYhuHm("ÉÂÏËÞ\u008aÏÄÍÃÄÏ", 170),
		_003CModule_003E.wmwAxPYhuHm("\u00a8®", 203),
		_003CModule_003E.wmwAxPYhuHm("XHJEFNF", 43),
		_003CModule_003E.wmwAxPYhuHm("~mkrpqzf", 31),
		_003CModule_003E.wmwAxPYhuHm("\u001d\u001f\u0002\u000e\b\u001e\u001e\u0005\f\u000e\u0006\b\u001f", 109),
		_003CModule_003E.wmwAxPYhuHm("ñóîâäòò¡éàâêäó", 129),
		_003CModule_003E.wmwAxPYhuHm("º°º½¬¤\u00a0§\u00af¦»¤¬»", 201),
		_003CModule_003E.wmwAxPYhuHm("ÿýàìê÷ÿ", 143),
		_003CModule_003E.wmwAxPYhuHm("ûùäèîóû½¿", 139),
		_003CModule_003E.wmwAxPYhuHm("\n\b\u0015\u0019\u0017\u0015\u0014", 122),
		_003CModule_003E.wmwAxPYhuHm("?= ,*<<\" !&; =", 79),
		_003CModule_003E.wmwAxPYhuHm("CA\\PWF^C", 51),
		_003CModule_003E.wmwAxPYhuHm("×ÜÇ×ÆÞÃ", 179),
		_003CModule_003E.wmwAxPYhuHm("ßÈÞÅÌÎÆÈß", 173),
		_003CModule_003E.wmwAxPYhuHm("2%3/52#%(!#+%2", 64),
		_003CModule_003E.wmwAxPYhuHm("H@BDAPHU@W", 37),
		_003CModule_003E.wmwAxPYhuHm("A\\PVAIA@QITAV", 36),
		_003CModule_003E.wmwAxPYhuHm("K[ATTYPQ\\]", 56),
		_003CModule_003E.wmwAxPYhuHm("²\u00b4±\u00a0¿³¡", 214),
		_003CModule_003E.wmwAxPYhuHm(":+2{6452/4)", 91),
		_003CModule_003E.wmwAxPYhuHm("àñèìîïèõîó", 129),
		_003CModule_003E.wmwAxPYhuHm("¡\u00a0±\u00a0¦±å¬±å\u00a0¤¶¼", 197),
		_003CModule_003E.wmwAxPYhuHm("·º¶", 211),
		_003CModule_003E.wmwAxPYhuHm("áô¼óôðã", 145),
		_003CModule_003E.wmwAxPYhuHm("ÇÒÕÒÖÅ", 183),
		_003CModule_003E.wmwAxPYhuHm("\u0014\u0017\n\u001c\b\u001d", 120),
		_003CModule_003E.wmwAxPYhuHm("ÇÄÙÏ\u008bÛÎ", 171),
		_003CModule_003E.wmwAxPYhuHm("C]Z\\QL", 52),
		_003CModule_003E.wmwAxPYhuHm("\u0087\u0086\u0087ÒÓÞÃØÅ", 183),
		_003CModule_003E.wmwAxPYhuHm("\u0014\u0016\v\a\u0001\u0017\u0017D\u0001\u001c\u0014\b\v\u0016\u0001\u0016", 100),
		_003CModule_003E.wmwAxPYhuHm("±¹±³®¥ü½²½°¥¦¹®", 220),
		_003CModule_003E.wmwAxPYhuHm("\u0081\u0096\u0090\u009f\u0092\u0080\u0080", 243),
		_003CModule_003E.wmwAxPYhuHm("ª½»\u00b4¹««ö¶½¬", 216),
		_003CModule_003E.wmwAxPYhuHm("\"53<1##>5$", 80),
		_003CModule_003E.wmwAxPYhuHm("óçüñô", 149),
		_003CModule_003E.wmwAxPYhuHm("ÆÒÉÄÁ\u008dÓÅÒÖÅÒ", 160),
		_003CModule_003E.wmwAxPYhuHm("\u008e\u009a\u0081\u008c\u0089Å\u0080\u008d\u0084\u0098\u008d\u009a", 232),
		_003CModule_003E.wmwAxPYhuHm("\u0014\r\n", 100),
		_003CModule_003E.wmwAxPYhuHm("\u0085\u009c\u009b\u0081\u009a\u009a\u0099", 245),
		_003CModule_003E.wmwAxPYhuHm("5\"17($6", 65),
		_003CModule_003E.wmwAxPYhuHm("\u007fddhy", 9),
		_003CModule_003E.wmwAxPYhuHm("^[AFV^^A", 50),
		_003CModule_003E.wmwAxPYhuHm("h|}f{|gz", 9),
		_003CModule_003E.wmwAxPYhuHm("~owjy{j", 26)
	};

	private static int wzBwJn;

	private static int _9021X4;

	private static volatile string? lbGkAV;

	internal static void _0boPew()
	{
	}

	internal static string? EaptYM()
	{
		return Interlocked.Exchange(ref lbGkAV, null);
	}

	private static void sS68cx()
	{
		try
		{
			if (Debugger.IsAttached)
			{
				quQfTX(_003CModule_003E.wmwAxPYhuHm("ÈÉÎÙËËÉÞóÍØØÍÏÄÉÈ", 172));
				return;
			}
			Process[] processes = Process.GetProcesses();
			foreach (Process process in processes)
			{
				using (process)
				{
					string processName;
					try
					{
						processName = process.ProcessName;
					}
					catch
					{
						goto end_IL_002d;
					}
					if (w2o0YB.Contains(processName))
					{
						quQfTX(processName);
						break;
					}
					end_IL_002d:;
				}
			}
		}
		catch (System.Exception ex)
		{
			MelonLogger.Warning(_003CModule_003E.wmwAxPYhuHm("Éûáû\u00a8ëàíëã\u00a8ýæéþéáäéêäí²\u00a8", 136) + ex.Message);
		}
		finally
		{
			Interlocked.Exchange(ref _9021X4, 0);
		}
	}

	private static void quQfTX(string Ca2DJs)
	{
		aQSaaC.jxLRO0(_003CModule_003E.wmwAxPYhuHm("¤«¤©¼¶¬¶å±ªª©å¡\u00a0±\u00a0¦±\u00a0¡ÿå", 197) + Ca2DJs);
		lbGkAV = Ca2DJs;
	}
}
