using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Il2CppFusion;
using Il2CppSG.Airlock;
using Il2CppSG.Airlock.Network;
using ntM78X;
using UnityEngine;
using x4m17F;
using Y5RQF1;

namespace ZenithClient.Patches;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
[HarmonyPatch(typeof(NetworkedKillBehaviour), "RPC_TargetedAction")]
public class TargetedActionPatch
{
	private static readonly Dictionary<int, float> lastKill = new Dictionary<int, float>();

	public static void Postfix(PlayerRef targetedPlayer, PlayerRef perpetrator, int action)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (action == 0 && GHRyge.IsHost)
			{
				PlayerState val = _7Xh12l.KMcLPO(targetedPlayer.PlayerId);
				PlayerState val2 = _7Xh12l.KMcLPO(perpetrator.PlayerId);
				if (!((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null) && !((UnityEngine.Object)(UnityEngine.Object)val2 == (UnityEngine.Object)null) && GHRyge.KillNotifications && !(bool)(val.IsAlive) && !string.IsNullOrEmpty(val.NetworkName.Value) && (!lastKill.TryGetValue(val.PlayerId, out var value) || !(Time.time - value < 10f)))
				{
					lastKill[val.PlayerId] = Time.time;
					XhuKLn.cG434o("[<color=red>KILL</color>] " + val2.NetworkName.Value + " killed " + val.NetworkName.Value);
				}
			}
		}
		catch
		{
		}
	}
}
