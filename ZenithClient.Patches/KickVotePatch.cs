using System.Reflection;
using HarmonyLib;
using Il2CppSG.Airlock.Network;
using MelonLoader;
using Y5RQF1;

namespace ZenithClient.Patches;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
[HarmonyPatch(typeof(ModerationManager), "RPC_KickVote")]
public class KickVotePatch
{
	public static bool Prefix(int sourcePlayer, int kickPlayer)
	{
		if (GHRyge.BPAntiKick || !GHRyge.IsHost)
		{
			return true;
		}
		if (GHRyge.NoKickVotes)
		{
			MelonLogger.Msg($"Blocked {sourcePlayer} from vote kicking {kickPlayer}");
			return false;
		}
		return true;
	}
}
