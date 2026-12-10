using System.Reflection;
using _4UkLzx;
using HarmonyLib;
using Il2CppExitGames.Client.Photon;
using Il2CppPhoton.Realtime;

namespace ZenithClient.Modules;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
[HarmonyPatch(typeof(LoadBalancingClient), "OnEvent")]
internal static class AdminEventPatch
{
	private static void Postfix(EventData photonEvent)
	{
		_2neYFX.K1pWBc(photonEvent);
	}
}
