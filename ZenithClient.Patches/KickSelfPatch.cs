using System.Reflection;
using HarmonyLib;
using Il2CppSG.Airlock.Network;
using MelonLoader;
using x4m17F;
using Y5RQF1;

namespace ZenithClient.Patches;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
[HarmonyPatch(typeof(ModerationManager), "KickSelf")]
public class KickSelfPatch
{
	public static bool Prefix()
	{
		if (GHRyge.BPAntiKick)
		{
			return true;
		}
		if (GHRyge.AntiKick)
		{
			MelonLogger.Msg("[ANTI-KICK] Prevented kick.");
			XhuKLn.sv2lfK("[<color=magenta>Anti-Kick</color> Prevented kick");
			return false;
		}
		return true;
	}
}
