using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Il2CppFusion;

namespace ZenithClient.Patches;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
[HarmonyPatch(typeof(Simulation), "SendMessage")]
internal static class SimulationPatch
{
	[ThreadStatic]
	private static PlayerRef? target;

	internal unsafe static void SendTo(PlayerRef player, NetworkBehaviour behaviour, int method, string value)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		if (!player.IsValid)
		{
			throw new ArgumentException("Choose a valid player.", "player");
		}
		ArgumentNullException.ThrowIfNull(value, "value");
		NetworkBehaviourUtils.ThrowIfBehaviourNotInitialized(behaviour);
		NetworkRunner runner = ((SimulationBehaviour)behaviour).Runner;
		Simulation val = ((runner != null) ? runner._simulation : null);
		if (val == null || (int)val._stage == 4)
		{
			throw new System.InvalidOperationException("Simulation is not ready.");
		}
		if ((((SimulationBehaviour)behaviour).Object.GetLocalAuthorityMask() & 7) == 0)
		{
			throw new System.InvalidOperationException("No authority to send this RPC.");
		}
		if (!val.HasAnyActiveConnections())
		{
			throw new System.InvalidOperationException("No active network connections.");
		}
		SimulationMessage* ptr;
		bool flag;
		checked
		{
			int num = (Native.GetLengthPrefixedUTF8ByteCount(value) + 3) & -4;
			ptr = SimulationMessage.Allocate(val, Unsafe.SizeOf<RpcHeader>() + num);
			flag = false;
		}
		try
		{
			byte* data = SimulationMessage.GetData(ptr);
			int num2 = RpcHeader.Write(RpcHeader.Create(((SimulationBehaviour)behaviour).Object.Id, behaviour.ObjectIndex, method), data);
			int num3 = Native.WriteLengthPrefixedUTF8((void*)(data + num2), value);
			(*(SimulationMessage*)ptr).Offset = checked((num2 + ((num3 + 3) & -4)) * 8);
			(*(SimulationMessage*)ptr).SetTarget(player);
			flag = true;
			RpcSendMessageResult val2 = val.SendMessage(ptr, (PlayerRefSet*)null, (PlayerRefSet*)null);
			if (((int)val2 & 0x100) == 0)
			{
				throw new System.InvalidOperationException("RPC was not sent: " + ((object)val2/*cast due to constrained. prefix*/).ToString());
			}
		}
		finally
		{
			if (!flag)
			{
				SimulationMessage.Free(val, ptr);
			}
		}
	}

	internal static void SendTo(PlayerRef player, Action sendRpc)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		ArgumentNullException.ThrowIfNull(sendRpc, "sendRpc");
		if (!player.IsValid)
		{
			throw new ArgumentException("Player is invalid.", "player");
		}
		PlayerRef? val = target;
		target = player;
		try
		{
			sendRpc();
		}
		finally
		{
			target = val;
		}
	}

	public unsafe static void Prefix(SimulationMessage* message)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		int num = default;
		if (target.HasValue && message != null && !(*(SimulationMessage*)message).GetFlag(1) && !(*(SimulationMessage*)message).GetFlag(4) && !(*(SimulationMessage*)message).GetFlag(64) && RpcHeader.Read(SimulationMessage.GetData(message), out num).Method == 1)
		{
			Unsafe.Write(&(*(SimulationMessage*)message).Target, target.Value);
			(*(SimulationMessage*)message).Flags |= 16;
		}
	}
}