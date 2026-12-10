using System.Collections.Generic;
using Il2CppFusion;
using UnityEngine;

namespace rPVTAA;

internal class HZPb7A
{
	private static readonly Dictionary<uint, HashSet<int>> Baf5xY = new Dictionary<uint, HashSet<int>>();

	public static void qUHoXm(NetworkObject EQ50uE, params int[] buIg88)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(UnityEngine.Object)EQ50uE == (UnityEngine.Object)null))
		{
			HashSet<int> value = new HashSet<int>(buIg88);
			Baf5xY[EQ50uE.Id.Raw] = value;
		}
	}

	internal static bool _83hCHV(NetworkObject fVQkE1, PlayerRef d5zLUh)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(UnityEngine.Object)fVQkE1 == (UnityEngine.Object)null)
		{
			return true;
		}
		if (Baf5xY.TryGetValue(fVQkE1.Id.Raw, out HashSet<int> value))
		{
			return value.Contains(d5zLUh.RawEncoded);
		}
		return true;
	}

	public static void ROFYU3(NetworkObject _2PgCuC)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(UnityEngine.Object)_2PgCuC != (UnityEngine.Object)null)
		{
			Baf5xY.Remove(_2PgCuC.Id.Raw);
		}
	}

	public static void _2SNcnr()
	{
		Baf5xY.Clear();
	}
}
