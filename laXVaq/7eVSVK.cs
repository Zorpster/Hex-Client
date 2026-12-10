using System.Collections.Generic;
using Il2CppFusion;
using Il2CppSG.Airlock;
using Il2CppSG.Airlock.Network;
using ntM78X;
using UnityEngine;
using x4m17F;
using Y5RQF1;

namespace laXVaq;

internal static class _7eVSVK
{
	private static readonly System.Collections.Generic.Dictionary<int, bool> K9iqlW = new System.Collections.Generic.Dictionary<int, bool>();

	private static readonly System.Collections.Generic.Dictionary<int, float> tUJjvq = new System.Collections.Generic.Dictionary<int, float>();

	internal static void w80ag0()
	{
		K9iqlW.Clear();
		tUJjvq.Clear();
	}

	internal static void Update()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		SpawnManager? spawn = _7Xh12l.Spawn;
		var val = ((spawn != null) ? spawn.ActivePlayerStates : null);
		if (val == null)
		{
			return;
		}
		for (int i = 0; i < val.Count; i++)
		{
			PlayerState val2 = val[i];
			if ((UnityEngine.Object)(UnityEngine.Object)val2 == (UnityEngine.Object)null)
			{
				continue;
			}
			bool flag;
			try
			{
				flag = (bool)(val2.IsAlive);
			}
			catch
			{
				continue;
			}
			int playerId = val2.PlayerId;
			bool flag2 = K9iqlW.TryGetValue(playerId, out var value);
			K9iqlW[playerId] = flag;
			if (!((!flag2 || !value) | flag) && GHRyge.DeathNotifications)
			{
				string value2;
				try
				{
					value2 = val2.NetworkName.Value;
				}
				catch
				{
					continue;
				}
				if (!string.IsNullOrEmpty(value2) && (!tUJjvq.TryGetValue(playerId, out var value3) || !(Time.time - value3 < 5f)))
				{
					tUJjvq[playerId] = Time.time;
					XhuKLn.cG434o(_003CModule_003E.wmwAxPYhuHm("k\fS_\\_B\rBUT\u000etuqdx\f\u001fS_\\_B\u000em\u0010", 48) + value2 + _003CModule_003E.wmwAxPYhuHm("¥áìàá", 133));
				}
			}
		}
	}
}