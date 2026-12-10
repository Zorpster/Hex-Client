using System.Reflection;
using HarmonyLib;
using Il2CppSG.Airlock.Util;
using lGb5Ax;
using UnityEngine;

namespace ZenithClient.Patches;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
[HarmonyPatch(typeof(FogHelper), "SetFogDensity")]
internal static class FullbrightFogPatch
{
	private static void Prefix(FogHelper __instance, ref float __0, out float __state)
	{
		__state = __0;
		if (MB68Hv.fullbrightEnabled)
		{
			MB68Hv.fullbrightFogs[((UnityEngine.Object)__instance).GetInstanceID()] = (__instance, __0);
			__0 = 0f;
		}
	}

	private static void Postfix(FogHelper __instance, float __state)
	{
		if (MB68Hv.fullbrightEnabled)
		{
			__instance.MostRecentDensity = __state;
		}
	}
}
