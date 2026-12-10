using System.Reflection;
using HarmonyLib;
using Il2CppSG;
using Y5RQF1;

namespace ZenithClient.Patches;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
[HarmonyPatch(typeof(TakePhoto), "TakeAPicture")]
public class AntiCrashPatch
{
	public static bool Prefix()
	{
		if (!GHRyge.CrashAll && !GHRyge.AntiCrash)
		{
			return !GHRyge.BPAntiKick;
		}
		return false;
	}
}
