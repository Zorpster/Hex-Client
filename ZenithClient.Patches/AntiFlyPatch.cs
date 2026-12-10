using System.Reflection;
using HarmonyLib;
using Il2CppSG.Airlock;
using Il2CppSG.Airlock.Network;
using Il2CppSG.Airlock.XR;
using ntM78X;
using UnityEngine;
using Y5RQF1;

namespace ZenithClient.Patches;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
[Obfuscation(Exclude = true, ApplyToMembers = true)]
[HarmonyPatch(typeof(NetworkedLocomotionPlayer), "RPC_ForceRigidbodyRefresh")]
public class AntiFlyPatch
{
	public static bool Prefix(NetworkedLocomotionPlayer __instance)
	{
		try
		{
			PlayerState pState = __instance.PState;
			XRRig? rig = _7Xh12l.Rig;
			return (UnityEngine.Object)(UnityEngine.Object)pState != (UnityEngine.Object)(UnityEngine.Object)((rig != null) ? rig.PState : null) || !GHRyge.FlyMod;
		}
		catch
		{
			return true;
		}
	}
}
