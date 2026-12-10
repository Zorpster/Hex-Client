using System.Collections;
using Il2CppFusion;
using Il2CppSG.Airlock;
using MelonLoader;
using ntM78X;
using UnityEngine;
using Y5RQF1;

namespace gcQNDQ;

internal class _0pL5D5
{
	private static readonly WaitForSeconds ZJwhh5 = new WaitForSeconds(0.1f);

	internal static IEnumerator a9RW8F(PlayerState? riMzz8 = null)
	{
		WaitForSeconds delay = new WaitForSeconds(0.25f);
		try
		{
			while (GHRyge.SpazColors)
			{
				_7Xh12l.customizationManager._inWardrobe = true;
				if ((UnityEngine.Object)(UnityEngine.Object)riMzz8 != (UnityEngine.Object)null)
				{
					Apply(riMzz8);
				}
				else
				{
					var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
					while (enumerator.MoveNext())
					{
						Apply(enumerator.Current);
					}
				}
				yield return delay;
			}
		}
		finally
		{
			_7Xh12l.customizationManager._inWardrobe = false;
		}
		static void Apply(PlayerState DztfsG)
		{
			int num = UnityEngine.Random.Range(0, 12);
			if (GHRyge.IsHost)
			{
				DztfsG.ColorId = num;
				DztfsG._ColorId = num;
			}
			else
			{
				_7Xh12l.Rig.PState.LocomotionPlayer.RPC_ApplyElement(num, DztfsG.PlayerId);
			}
		}
	}

	internal static IEnumerator dP4ksm(PlayerState RTsZsC)
	{
		if ((UnityEngine.Object)(UnityEngine.Object)RTsZsC == (UnityEngine.Object)null || GHRyge.SettingPlayerInvis)
		{
			yield break;
		}
		GHRyge.SettingPlayerInvis = true;
		MelonLogger.Msg(_003CModule_003E.wmwAxPYhuHm("xT^\\[R\u0015", 53) + RTsZsC.NetworkName.Value + _003CModule_003E.wmwAxPYhuHm("\aNIQNTNEKB\aTBUQBU\aTNCBC\v\aSONT\aPNKK\aTBIC\aSOBJ\aSH\aSOBNU\aTWFPI\aWHNIS\aSHH", 39));
		for (int attempt = 0; attempt < 6; attempt++)
		{
			try
			{
				RTsZsC.LocomotionPlayer.RPC_CompareActiveToHost((bool)(false), RTsZsC.PlayerId);
			}
			catch
			{
				break;
			}
			yield return ZJwhh5;
		}
		GHRyge.SettingPlayerInvis = false;
	}

	static _0pL5D5()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
	}
}