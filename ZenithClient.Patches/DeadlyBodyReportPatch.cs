using System.Reflection;
using HarmonyLib;
using Il2CppSG.Airlock;
using Il2CppSG.Airlock.XR;
using lGb5Ax;
using ntM78X;
using UnityEngine;
using x4m17F;

namespace ZenithClient.Patches;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
[HarmonyPatch(typeof(GameStateManager), "StartBodyFound")]
public class DeadlyBodyReportPatch
{
	public static void Postfix(int foundPlayer, int callingPlayer)
	{
		try
		{
			XRRig? rig = _7Xh12l.Rig;
			PlayerState val = ((rig != null) ? rig.PState : null);
			if (!MB68Hv.DeadlyBodyOn || (UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null || foundPlayer != val.PlayerId || callingPlayer == val.PlayerId)
			{
				return;
			}
			var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
			while (enumerator.MoveNext())
			{
				PlayerState current = enumerator.Current;
				if (current.PlayerId == callingPlayer)
				{
					MB68Hv.Ec6kxn(current, val);
					XhuKLn.cG434o("[<color=red>DEADLY BODY</color>] " + current.NetworkName.Value + " reported your body");
					break;
				}
			}
		}
		catch
		{
		}
	}
}