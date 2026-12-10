using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Il2CppFusion;
using ntM78X;
using rPVTAA;
using UnityEngine;

namespace ZenithClient.Patches;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
[HarmonyPatch]
internal static class StateReplicatorPatch
{
	private static MethodBase TargetMethod()
	{
		var type = System.AppDomain.CurrentDomain.GetAssemblies()
			.SelectMany(a => { try { return a.GetTypes(); } catch { return System.Array.Empty<Type>(); } })
			.FirstOrDefault(t => t.Name == "StateReplicatorEventualConsistencyBase");
		return AccessTools.Method(type, "WriteObject", (Type[])null, (Type[])null);
	}

	private unsafe static bool Prefix(NetworkObjectHeader* header, PlayerRef player)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			NetworkRunner networkRunner = _7Xh12l.networkRunner;
			if ((UnityEngine.Object)(UnityEngine.Object)networkRunner == (UnityEngine.Object)null)
			{
				return true;
			}
			return HZPb7A._83hCHV(networkRunner.FindObject((*header).Id), player);
		}
		catch
		{
			return true;
		}
	}
}
