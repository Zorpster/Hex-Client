using System;
using Il2CppFusion;
using Il2CppSG;
using Il2CppSG.Airlock;
using Il2CppSG.Airlock.Customization;
using Il2CppSG.Airlock.Minigames;
using Il2CppSG.Airlock.Network;
using Il2CppSG.Airlock.Roles;
using Il2CppSG.Airlock.Sabotage;
using Il2CppSG.Airlock.UI;
using Il2CppSG.Airlock.XR;
using UnityEngine;

namespace ntM78X;

internal static class _7Xh12l
{
	internal static bool InGame;

	private static float V2zQCy;

	internal static SpawnManager? Spawn;

	internal static NetworkRunner? networkRunner;

	internal static GameStateManager? gameState;

	internal static VoteManager? vote;

	internal static NetworkedKillBehaviour? killing;

	internal static XRRig? Rig;

	internal static ModerationManager? moderation;

	internal static AirlockPeer? peer;

	internal static UILobbyScreenUI? lobbyUI;

	internal static RoleManager? role;

	internal static SabotageManager? sabotageManager;

	internal static NetworkedBody? networkedBody;

	internal static MinigameManager? minigameManager;

	internal static AvatarCosmetics? avatarCosmetics;

	internal static CustomizationManager? customizationManager;

	internal static TakePhoto? takePhoto;

	internal static ChatManager? chatManager;

	internal static VoiceChatManager? voiceChatManager;

	private static int Vqq4iE;

	private static readonly System.Action[] MIGEqF = new System.Action[18]
	{
		() =>
		{
			if ((UnityEngine.Object)(UnityEngine.Object)Rig == (UnityEngine.Object)null)
			{
				Rig = UnityEngine.Object.FindObjectOfType<XRRig>();
			}
		},
		() =>
		{
			if ((UnityEngine.Object)(UnityEngine.Object)networkRunner == (UnityEngine.Object)null)
			{
				networkRunner = UnityEngine.Object.FindObjectOfType<NetworkRunner>();
			}
		},
		() =>
		{
			if ((UnityEngine.Object)(UnityEngine.Object)Spawn == (UnityEngine.Object)null)
			{
				Spawn = UnityEngine.Object.FindObjectOfType<SpawnManager>();
			}
		},
		() =>
		{
			if ((UnityEngine.Object)(UnityEngine.Object)gameState == (UnityEngine.Object)null)
			{
				gameState = UnityEngine.Object.FindObjectOfType<GameStateManager>();
			}
		},
		() =>
		{
			if ((UnityEngine.Object)(UnityEngine.Object)vote == (UnityEngine.Object)null)
			{
				vote = UnityEngine.Object.FindObjectOfType<VoteManager>();
			}
		},
		() =>
		{
			if ((UnityEngine.Object)(UnityEngine.Object)killing == (UnityEngine.Object)null)
			{
				killing = UnityEngine.Object.FindObjectOfType<NetworkedKillBehaviour>();
			}
		},
		() =>
		{
			if ((UnityEngine.Object)(UnityEngine.Object)moderation == (UnityEngine.Object)null)
			{
				moderation = UnityEngine.Object.FindObjectOfType<ModerationManager>();
			}
		},
		() =>
		{
			if ((object)(object)peer == (object)null)
			{
				peer = UnityEngine.Object.FindObjectOfType<AirlockPeer>();
			}
		},
		() =>
		{
			if ((UnityEngine.Object)(UnityEngine.Object)lobbyUI == (UnityEngine.Object)null)
			{
				lobbyUI = UnityEngine.Object.FindObjectOfType<UILobbyScreenUI>();
			}
		},
		() =>
		{
			if ((UnityEngine.Object)(UnityEngine.Object)role == (UnityEngine.Object)null)
			{
				role = UnityEngine.Object.FindObjectOfType<RoleManager>();
			}
		},
		() =>
		{
			if ((UnityEngine.Object)(UnityEngine.Object)sabotageManager == (UnityEngine.Object)null)
			{
				sabotageManager = UnityEngine.Object.FindObjectOfType<SabotageManager>();
			}
		},
		() =>
		{
			if ((UnityEngine.Object)(UnityEngine.Object)networkedBody == (UnityEngine.Object)null)
			{
				networkedBody = UnityEngine.Object.FindObjectOfType<NetworkedBody>();
			}
		},
		() =>
		{
			if ((UnityEngine.Object)(UnityEngine.Object)minigameManager == (UnityEngine.Object)null)
			{
				minigameManager = UnityEngine.Object.FindObjectOfType<MinigameManager>();
			}
		},
		() =>
		{
			if ((UnityEngine.Object)(UnityEngine.Object)avatarCosmetics == (UnityEngine.Object)null)
			{
				avatarCosmetics = UnityEngine.Object.FindObjectOfType<AvatarCosmetics>();
			}
		},
		() =>
		{
			if ((UnityEngine.Object)(UnityEngine.Object)customizationManager == (UnityEngine.Object)null)
			{
				customizationManager = UnityEngine.Object.FindObjectOfType<CustomizationManager>();
			}
		},
		() =>
		{
			if ((UnityEngine.Object)(UnityEngine.Object)takePhoto == (UnityEngine.Object)null)
			{
				takePhoto = UnityEngine.Object.FindObjectOfType<TakePhoto>();
			}
		},
		() =>
		{
			if ((UnityEngine.Object)(UnityEngine.Object)chatManager == (UnityEngine.Object)null)
			{
				chatManager = UnityEngine.Object.FindObjectOfType<ChatManager>();
			}
		},
		() =>
		{
			if ((UnityEngine.Object)(UnityEngine.Object)voiceChatManager == (UnityEngine.Object)null)
			{
				voiceChatManager = UnityEngine.Object.FindObjectOfType<VoiceChatManager>();
			}
		}
	};

	internal static void tSRt8n(string duQ3RY)
	{
		InGame = duQ3RY != _003CModule_003E.wmwAxPYhuHm("rORJC", 38) && duQ3RY != _003CModule_003E.wmwAxPYhuHm("\u0084©©²", 198);
		Reset();
	}

	internal static void Update()
	{
		if (InGame && !(Time.unscaledTime < V2zQCy))
		{
			MIGEqF[Vqq4iE++]();
			if (Vqq4iE == MIGEqF.Length)
			{
				Vqq4iE = 0;
				V2zQCy = Time.unscaledTime + 1f;
			}
		}
	}

	internal static void Reset()
	{
		Vqq4iE = 0;
		V2zQCy = Time.unscaledTime + 0.1f;
		Rig = null;
		networkRunner = null;
		Spawn = null;
		gameState = null;
		vote = null;
		killing = null;
		moderation = null;
		peer = null;
		lobbyUI = null;
		role = null;
		sabotageManager = null;
		networkedBody = null;
		minigameManager = null;
		avatarCosmetics = null;
		customizationManager = null;
		takePhoto = null;
		chatManager = null;
		voiceChatManager = null;
	}

	internal static PlayerState? KMcLPO(int N6JFgX)
	{
		SpawnManager? spawn = Spawn;
		var val = ((spawn != null) ? spawn.ActivePlayerStates : null);
		if (val == null)
		{
			return null;
		}
		for (int i = 0; i < val.Count; i++)
		{
			PlayerState val2 = val[i];
			if ((UnityEngine.Object)(UnityEngine.Object)val2 != (UnityEngine.Object)null && val2.PlayerId == N6JFgX)
			{
				return val2;
			}
		}
		return null;
	}

	internal static Color OoMjvm(int p2NT2j)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		return p2NT2j switch
		{
			0 => new Color(1f, 0f, 0f), 
			1 => new Color(0f, 0f, 1f), 
			2 => new Color(0f, 1f, 0f), 
			3 => new Color(1f, 0.4f, 0.7f), 
			4 => new Color(1f, 0.5f, 0f), 
			5 => new Color(1f, 1f, 0f), 
			6 => Color.black, 
			7 => Color.white, 
			8 => new Color(0.5f, 0f, 0.5f), 
			9 => new Color(0.6f, 0.3f, 0f), 
			10 => new Color(0.53f, 0.81f, 0.98f), 
			11 => new Color(0.56f, 0.93f, 0.56f), 
			_ => Color.gray, 
		};
	}

	internal static string cluxVB(PlayerState? T0tPFJ)
	{
		if ((UnityEngine.Object)(UnityEngine.Object)T0tPFJ == (UnityEngine.Object)null)
		{
			return string.Empty;
		}
		string text = T0tPFJ.PlayerModerationID.Value ?? string.Empty;
		int num = text.IndexOf('_');
		string text2 = ((num >= 0) ? text.Substring(0, num) : string.Empty);
		if (!(text2 == _003CModule_003E.wmwAxPYhuHm("\u00b8\u0090\u0081\u0094", 245)))
		{
			if (!(text2 == _003CModule_003E.wmwAxPYhuHm("Pwfbn", 3)))
			{
				if (!(text2 == _003CModule_003E.wmwAxPYhuHm("º¹ß", 234)))
				{
					if (text2 == _003CModule_003E.wmwAxPYhuHm("Xakg", 8))
					{
						return _003CModule_003E.wmwAxPYhuHm("/\u0016\u001c\u0010_)-", 127);
					}
					return _003CModule_003E.wmwAxPYhuHm("Rwqvqv\u007f66", 24);
				}
				return _003CModule_003E.wmwAxPYhuHm("¦\u009a\u0097\u008f\u0085\u0082\u0097\u0082\u009f\u0099\u0098Ö\u00a0¤", 246);
			}
			if (!T0tPFJ.Is3DPlayer)
			{
				return _003CModule_003E.wmwAxPYhuHm("áÆ×Óß\u0092äà", 178);
			}
			return _003CModule_003E.wmwAxPYhuHm("®\u0089\u0098\u009c\u0090ÝÎ¹", 253);
		}
		return _003CModule_003E.wmwAxPYhuHm("¹\u0091\u0080\u0095", 244);
	}
}