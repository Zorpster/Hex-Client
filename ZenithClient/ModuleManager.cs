using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using _4UkLzx;
using ArmHCg;
using bMJtSs;
using Fxfc31;
using gcQNDQ;
using Il2CppFusion;
using Il2CppSG.Airlock;
using Il2CppSG.Airlock.Network;
using Il2CppSG.Airlock.Roles;
using Il2CppSG.Airlock.UI;
using Il2CppSG.Airlock.XR;
using Il2CppSG.GlobalEvents.Variables;
using jW3GPk;
using lGb5Ax;
using MelonLoader;
using ntM78X;
using UnityEngine;
using Whr53t;
using x4m17F;
using Y5RQF1;

namespace ZenithClient;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
internal sealed class ModuleManager
{
	internal readonly System.Collections.Generic.List<ModuleInfo> Modules = new System.Collections.Generic.List<ModuleInfo>();

	internal readonly System.Collections.Generic.List<PlayerActionInfo> PlayerActions = new System.Collections.Generic.List<PlayerActionInfo>();

	internal readonly HashSet<string> AppliedPlayerToggles = new HashSet<string>();

	private readonly HashSet<(PlayerState Player, Action<PlayerState, bool> Set)> activePlayerToggles = new HashSet<(PlayerState, Action<PlayerState, bool>)>();

	private bool togglesRestored;

	internal MainConfig Config { get; }

	internal static bool IsVip => OYehU9.Active;

	internal ModuleManager()
	{
		Config = new MainConfig(Modules);
		// === Cosmetic ===
		AddButton("Unlock Cosmetics", (Func<bool>)MB68Hv.HlqfG1, "", "Cosmetic");
		AddButton("Open Wardrobe", () =>
		{
			if ((UnityEngine.Object)(UnityEngine.Object)_7Xh12l.customizationManager == (UnityEngine.Object)null)
			{
				return false;
			}
			_7Xh12l.customizationManager.FadeToWardrobe();
			return true;
		}, "", "Cosmetic");
		AddButton("Name", () =>
		{
			XRRig? rig = _7Xh12l.Rig;
			MB68Hv.sfDcM0((rig != null) ? rig.PState : null, GHRyge.CustomName.Value);
		}, "", "Cosmetic");
		AddButton("Color Name", () =>
		{
			XRRig? rig = _7Xh12l.Rig;
			if (!string.IsNullOrEmpty(GHRyge.SelfNameHex))
				MB68Hv.ApplyCustomHexColor((rig != null) ? rig.PState : null, GHRyge.SelfNameHex);
			else
				MB68Hv.w2nJWR((rig != null) ? rig.PState : null, GHRyge.SelfNameColor.Value);
		}, "", "Cosmetic");
		AddButton("Random Cosmetic Set", () =>
		{
			XRRig? rig = _7Xh12l.Rig;
			MB68Hv.mfhUNx((rig != null) ? rig.PState : null);
		}, "", "Cosmetic");
		AddButton("Equip Dev Hat", () =>
		{
			XRRig? rig = _7Xh12l.Rig;
			PlayerState val = ((rig != null) ? rig.PState : null);
			if (!((UnityEngine.Object)(UnityEngine.Object)val == (UnityEngine.Object)null))
			{
				int hatId = (val._HatId = 98);
				val.HatId = hatId;
				NetworkedLocomotionPlayer locomotionPlayer = val.LocomotionPlayer;
				if (locomotionPlayer != null)
				{
					locomotionPlayer.RPC_ApplyElement(98, val.PlayerId);
				}
			}
		}, "", "Cosmetic");
		AddToggle("Speed Boost", (bool VAhJGv) =>
		{
			GHRyge.Speedhack = VAhJGv;
		});
		AddToggle("Noclip", (bool noclip) =>
		{
			GHRyge.Noclip = noclip;
		});
		AddToggle("Death Notifications", (bool CHFHBB) =>
		{
			GHRyge.DeathNotifications = CHFHBB;
		});
		AddToggle("Better Death Notifications [H]", (bool UxBOZ9) =>
		{
			GHRyge.KillNotifications = UxBOZ9;
		});
		AddButton("Log Steam Players", () =>
		{
			if (!((UnityEngine.Object)(UnityEngine.Object)_7Xh12l.Spawn == (UnityEngine.Object)null))
			{
				var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
				while (enumerator.MoveNext())
				{
					PlayerState current = enumerator.Current;
					if (g9dTVN.mGrl1N(current).StartsWith(_003CModule_003E.wmwAxPYhuHm("\b/>:6", 91)))
					{
						MelonLogger.Msg(current.NetworkName.Value + _003CModule_003E.wmwAxPYhuHm("#jp#sobzjmd#lm#Pwfbn", 3));
					}
				}
			}
		});
		AddButton("Complete My Tasks", (Action)MB68Hv.QurWlp, "", "Client");
		AddButton("Bunny Hop", (Action)MB68Hv.if05rC, "", "Client");
		AddToggle("Teleport Gun", (bool teleportGunOn) =>
		{
			MB68Hv.TeleportGunOn = teleportGunOn;
		});
		AddToggle("Fly Mod", (bool JO6czl) =>
		{
			GHRyge.FlyMod = JO6czl;
		});
		AddButton("Reset Y Position", () =>
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			for (int i = 0; i < 7; i++)
			{
				((Component)_7Xh12l.Rig).transform.position = new Vector3(((Component)_7Xh12l.Rig).transform.position.x, 0f, ((Component)_7Xh12l.Rig).transform.position.z);
			}
			GHRyge.FlyMod = false;
		});
		AddToggle("RGB Name", MB68Hv.RMvEh7);
		AddToggle("Spam Chat", (bool bBJJuy) =>
		{
			GHRyge.SpamChat = bBJJuy;
		});
		AddToggle("Spaz Cosmetics Self", (bool vEjjdB) =>
		{
			GHRyge.SpazMyCosmetics = vEjjdB;
		});
		AddToggle("No Cooldowns", (bool kT11rr) =>
		{
			GHRyge.NoCooldowns = kT11rr;
		});
		AddToggle("Anti Crash", (bool r7TeXy) =>
		{
			GHRyge.AntiCrash = r7TeXy;
		});
		var jarvisMod = AddToggle("Jarvis", (bool jarvis) =>
		{
			JarvisMod.Enabled = jarvis;
			if (jarvis)
				JarvisMod.Start();
			else
				JarvisMod.Stop();
		});
		JarvisMod.SetModule(jarvisMod);
		AddButton("Start Game [H]", () =>
		{
			UILobbyScreenUI? lobbyUI = _7Xh12l.lobbyUI;
			if (lobbyUI != null)
			{
				lobbyUI.RPC_StartGame();
			}
		}, "", "Game");
		AddToggle("No Game End [H]", (bool value) =>
		{
			if (!((UnityEngine.Object)(UnityEngine.Object)_7Xh12l.gameState == (UnityEngine.Object)null))
			{
				((GenericVariable<bool>)(UnityEngine.Object)_7Xh12l.gameState._preventMatchEnding).Value = value;
			}
		}, "Game");
		AddToggle("Deadly Body [H]", MB68Hv.fyu3XD, "Game");
		AddButton("Medbay Scan", () =>
		{
			GameObject val = GameObject.Find(_003CModule_003E.wmwAxPYhuHm("@dcdjl`hR^xo`dy^nlc", 13));
			if (val != null)
			{
				MinigameConsole component = val.GetComponent<MinigameConsole>();
				if (component != null)
				{
					component.RPC_VisualEffectOnStart(0);
				}
			}
		}, "", "Game");
		AddButton("Stop Medbay Scan", () =>
		{
			GameObject.Find(_003CModule_003E.wmwAxPYhuHm("îÊÍÊÄÂÎÆüðÖÁÎÊ×ðÀÂÍ", 163)).GetComponent<MinigameConsole>().RPC_VisualEffectOnStop(0);
		}, "", "Game");
		AddButton("Garbage Task", () =>
		{
			GameObject.Find(_003CModule_003E.wmwAxPYhuHm("2\u0016\u0011\u0016\u0018\u001e\u0012\u001a :\u0012\u000f\v\u00068\u001e\r\u001d\u001e\u0018\u001a ,\v\u0010\r\u001e\u0018\u001a", 127)).GetComponent<MinigameConsole>().RPC_VisualEffectOnComplete();
		}, "", "Game");
		AddButton("Log Everyone's UserId", () =>
		{
			var enumerator = _7Xh12l.Spawn.ActivePlayerStates.GetEnumerator();
			while (enumerator.MoveNext())
			{
				PlayerState current = enumerator.Current;
				MelonLogger.Msg(current.NetworkName.Value + _003CModule_003E.wmwAxPYhuHm("\u008aÞ\u008døÞÈßäÉ\u008dÄÞ\u008d", 173) + current.PlayerModerationID.Value);
			}
		}, "", "Game");
		AddButton("Crewmate End Game [H]", () =>
		{
			MB68Hv.h9tGxB((GameTeam)1);
		}, "", "Game");
		AddButton("Impostor End Game [H]", () =>
		{
			MB68Hv.h9tGxB((GameTeam)2);
		}, "", "Game");
		AddToggle("Spaz Sabotages [H]", (bool QtADNP) =>
		{
			GHRyge.SpazSabotages = QtADNP;
		}, "Game");
		AddButton("Sabotage Lights [H]", () =>
		{
			_7Xh12l.sabotageManager.RPC_SendSabotageToAll(1, -1);
		}, "", "Game");
		AddButton("Sabotage Oxygen [H]", () =>
		{
			_7Xh12l.sabotageManager.RPC_SendSabotageToAll(2, -1);
		}, "", "Game");
		AddButton("Sabotage Reactor [H]", () =>
		{
			_7Xh12l.sabotageManager.RPC_SendSabotageToAll(0, -1);
		}, "", "Game");
		AddButton("End Sabotage", () =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			_7Xh12l.sabotageManager.RPC_EndSabotage((bool)(false));
		}, "", "Game");
		AddButton("Call Meeting", () =>
		{
			MB68Hv.EPUkI2(_7Xh12l.Rig.PState);
		}, "", "Game");
		AddToggle("Toggle Lobby Doors", (bool lzjq72) =>
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			_7Xh12l.gameState.RPC_ToggleLobbyDoors((bool)(!GHRyge.LobbyDoorsToggled));
			GHRyge.LobbyDoorsToggled = lzjq72;
		}, "Game");
		AddButton("Clear Bodies", (Action)MB68Hv.fjzYCI, "", "Game");
		AddButton("Change Everyone's Name [H]", (Action)MB68Hv.J4tp66, "", "Game");
		AddToggle("Kill Gun", (bool killGun) =>
		{
			GHRyge.KillGun = killGun;
		}, "Game");
		AddButton("Kill Everyone", (Action)MB68Hv.gW27rO, "", "Game");
		AddButton("Infect Everyone", (Action)MB68Hv._4fLsZY, "", "Game");
		AddButton("Uninfect Everyone [H]", () =>
		{
			MB68Hv.AavAZ3(null, (GameRole)1, XoV0me: true);
		}, "", "Game");
		AddButton("Get Powerup", () =>
		{
			MB68Hv.j62YIy(_7Xh12l.Rig.PState);
		}, "", "Game");
		AddButton("Spawn Body On All", (Action)MB68Hv.SUn2J0, "", "Game");
		AddButton("Revive Everyone [H]", (Action)MB68Hv.LB0Yo7, "", "Game");
		AddButton("Force Skip Vote", (Action)MB68Hv.LbPkW5, "", "Game");
		AddButton("Open All Vents", () =>
		{
			MB68Hv._5XyM1X();
		}, "", "Game");
		AddButton("Lock Room", () =>
		{
			MB68Hv.CP518f(AYWPND: true);
		}, "", "Overpowered");
		AddButton("Unlock Room", () =>
		{
			MB68Hv.CP518f(AYWPND: false);
		}, "", "Overpowered");
		AddButton("Random Cosmetics All", (Action)MB68Hv.Bs8Erl, "", "Overpowered");
		AddToggle("Body Gun [H]", (bool bodyGun) =>
		{
			GHRyge.BodyGun = bodyGun;
		}, "Overpowered");
		AddButton("Spawn Physics Body [H]", (Action)MB68Hv.xoUYZL, "", "Overpowered");
		AddButton("Force Cosmetics Everyone", (Action)MB68Hv.ZyRQYx, "", "Overpowered");
		AddToggle("Body Troll [H]", MB68Hv.kPcuUY, "Overpowered");
		// === Pets ===
		AddToggle("Spider [H]", (bool spiderOn) =>
		{
			if (spiderOn)
				hDoyT0.KpZxLA();
			else
				hDoyT0.QFNyud();
		}, "Pets");
		RegisterPlayerAction("Spider Target [H]", hDoyT0.Mc0oWk);
		AddToggle("Spaz Bodies [H]", MB68Hv.rlJfmk, "Overpowered");
		AddToggle("Body Rain [H]", MB68Hv.VxaCmv, "Overpowered");
		AddToggle("Give Powerup Gun", (bool ys1J5z) =>
		{
			MB68Hv.PowerupGunOn = ys1J5z;
		}, "Overpowered");
		AddToggle("Snail Gun [H]", (bool aNj2uT) =>
		{
			MB68Hv.SnailGunOn = aNj2uT;
		}, "Overpowered");
		AddToggle("Kick Aura", (bool GGPjo3) =>
		{
			MB68Hv.KickAuraOn = GGPjo3;
		}, "Overpowered");
		AddToggle("Body Orbit All [H]", MB68Hv.GImylq, "Overpowered");
		RegisterPlayerToggle("Body Orbit Player [H]", "", MB68Hv.vHXUev, MB68Hv.kYcVpt, null, saveState: false);
		AddToggle("All Vote Gun [H]", (bool w2Au0v) =>
		{
			MB68Hv.VoteGunOn = w2Au0v;
		}, "Overpowered");
		AddButton("Summon Snail Everyone", (Action)MB68Hv.mJOB6M, "", "Overpowered");
		RegisterPlayerAction("Summon Snail", MB68Hv.lJ4h8S);
		AddButton("Give Everyone All Tasks [H]", (Action)MB68Hv.T18g83, "", "Overpowered");
		RegisterPlayerAction("Give All Tasks [H]", MB68Hv._9mjC3A);
		AddToggle("Kick Gun", (bool HD4ig7) =>
		{
			GHRyge.KickGun = HD4ig7;
		}, "Overpowered");
		AddToggle("Kick Gun V2 [Bypass Anti-Kick]", (bool auxLuH) =>
		{
			GHRyge.KickGunV2 = auxLuH;
		}, "Exploits");
		AddToggle("Twerk Self [H]", (bool twerkSelf) =>
		{
			GHRyge.TwerkSelf = twerkSelf;
		}, "Overpowered");
		AddToggle("Twerk Gun [H]", (bool AUi78W) =>
		{
			GHRyge.TwerkGun = AUi78W;
		}, "Overpowered");
		AddToggle("Twerk All [H]", (bool PwNMJz) =>
		{
			GHRyge.TwerkAll = PwNMJz;
		}, "Overpowered");
		AddToggle("Invis Gun", (bool hiE9R8) =>
		{
			GHRyge.InvisGun = hiE9R8;
		}, "Exploits");
		AddToggle("Break All Tasks/Sabotages", (bool breakTasks) =>
		{
			GHRyge.BreakTasks = breakTasks;
		}, "Overpowered");
		AddToggle("Instant Crash All", MB68Hv.jndc2S, "Overpowered");
		AddButton("Give Everyone Powerup", () =>
		{
			MB68Hv.j62YIy(null, nB7xA5: true);
		}, "", "Overpowered");
		AddButton("Kick Everyone", (Action)MB68Hv.TELQc0, "", "Overpowered");
		AddButton("Non Host End Game", () =>
		{
			MB68Hv.h9tGxB((GameTeam)0);
		}, "", "Overpowered");
		AddButton("Give All Dev Hat [H]", () =>
		{
			MB68Hv.Y1akx8();
		}, "", "Overpowered");
		AddToggle("All Spam Chat", (bool k5bOwH) =>
		{
			GHRyge.AllSpamChat = k5bOwH;
		}, "Exploits");
		AddToggle("Spam System Chat", (bool vJbtbk) =>
		{
			GHRyge.SpamSystemChat = vJbtbk;
		}, "Exploits");
		AddToggle("Spam Error Chat", (bool YioES1) =>
		{
			GHRyge.SpamErrorChat = YioES1;
		}, "Exploits");
		AddToggle("Spaz Cosmetics Gun", (bool spazCosmeticsGun) =>
		{
			GHRyge.SpazCosmeticsGun = spazCosmeticsGun;
		}, "Overpowered");
		AddToggle("Spaz Cosmetics All", (bool LZXB6u) =>
		{
			GHRyge.SpazAllCosmetics = LZXB6u;
		}, "Overpowered");
		AddToggle("Intense Lag All", (bool lagAll) =>
		{
			GHRyge.LagAll = lagAll;
		}, "Exploits");
		AddToggle("Lag All V2 [H]", (bool lagAll) =>
		{
			GHRyge.LagAll = lagAll;
		}, "Exploits");
		AddToggle("Lag Gun [H]", (bool fMs0rQ) =>
		{
			GHRyge.LagGun = fMs0rQ;
			if (!fMs0rQ)
			{
				foreach (NetworkObject customObject in GHRyge.CustomObjects)
				{
					_7Xh12l.networkRunner.Despawn(customObject, false);
				}
			}
		}, "Exploits");
		AddButton("Reset Task Progress", () =>
		{
			_7Xh12l.minigameManager.RPC_ResetTaskProgress();
		}, "", "Overpowered");
		AddToggle("Anti Kick", (bool H1YAb0) =>
		{
			GHRyge.AntiKick = H1YAb0;
		}, "Overpowered").Enabled = GHRyge.AntiKick;
		AddToggle("Disable Vote Kicks [H]", (bool uEFr19) =>
		{
			GHRyge.NoKickVotes = uEFr19;
		}, "Exploits").Enabled = GHRyge.NoKickVotes;
		AddToggle("Spaz Everyone's Color", (bool nYoqbg) =>
		{
			GHRyge.SpazColors = nYoqbg;
			if (nYoqbg)
			{
				MelonCoroutines.Start(_0pL5D5.a9RW8F());
			}
		}, "Overpowered");
		// === Game Breaking ===
		AddToggle("Game Break Gun [H]", (bool gbGun) =>
		{
			GHRyge.GameBreakGun = gbGun;
			if (!gbGun)
			{
				foreach (NetworkObject customObject2 in GHRyge.CustomObjects)
				{
					_7Xh12l.networkRunner.Despawn(customObject2, false);
				}
			}
		}, "Game Breaking");
		AddToggle("Game Break All", (bool gbAll) =>
		{
			GHRyge.GameBreakAll = gbAll;
		}, "Game Breaking");
		AddToggle("Fullbright", MB68Hv.EOePcT, "Visuals");
		AddToggle("Tracers", RnWCgO.GTkPJz, "Visuals");
		AddToggle("Box ESP", RnWCgO.tSY8YX, "Visuals");
		AddToggle("Player ESP", RnWCgO.QAQaPF, "Visuals");
		AddToggle("Body Tracers", RnWCgO.ruSk1O, "Visuals");
		AddToggle("Dead Body ESP", RnWCgO.PF5E94, "Visuals");
		AddToggle("Role Tracers [H]", RnWCgO.JRJp9v, "Visuals");
		AddToggle("Infected Tracers", RnWCgO.YcE2rG, "Visuals");
		AddToggle("Info Tracers", RnWCgO.SpE6Rk, "Visuals");
		RegisterPlayerAction("Steal Identity", MB68Hv.PFz4b6);
		RegisterPlayerAction("Force Cosmetics", MB68Hv._1cSp6V);
		RegisterPlayerAction("Give Powerup", (PlayerState qr4PRz) =>
		{
			MB68Hv.j62YIy(qr4PRz);
		});
		RegisterPlayerAction("Give Role [H]", MB68Hv.uhbDnZ);
		RegisterPlayerAction("Give Color Name [H]", (PlayerState GHOUqU) =>
		{
			MB68Hv.w2nJWR(GHOUqU, GHRyge.PlayerNameColor.Value, GvmZ5g: true);
		});
		RegisterPlayerAction("Fix Name [H]", (PlayerState jykgZl) =>
		{
			MB68Hv.enyayi(jykgZl, FZqdKK: true);
		});
		RegisterPlayerAction("Kick Player", MB68Hv.tsmof4);
		RegisterPlayerAction("Kick Player V2 [Bypass Anti-Kick]", MB68Hv.o0A4GK);
		RegisterPlayerAction("Spawn Body", MB68Hv.WxNyck);
		RegisterPlayerAction("Teleport To Player", (PlayerState kt5ELF) =>
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			XRRig? rig = _7Xh12l.Rig;
			if (rig != null)
			{
				rig.Teleport(kt5ELF.LocomotionPlayer.RigidbodyPosition, kt5ELF.LocomotionPlayer.RigidbodyRotation, false, true, false);
			}
		});
		RegisterPlayerAction("Teleport Player Away", (PlayerState val) =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			val.LocomotionPlayer.RPC_CompareActiveToHost((bool)(false), val.PlayerId);
		});
		RegisterPlayerAction("Make Player Invis", (PlayerState d0vH31) =>
		{
			MelonCoroutines.Start(_0pL5D5.dP4ksm(d0vH31));
		});
		RegisterPlayerAction("UnInvis Player", (PlayerState S4GgDp) =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			S4GgDp.LocomotionPlayer.RPC_ComparePlayerStateToHost((bool)(false), S4GgDp.HatId, S4GgDp.ColorId, S4GgDp.HandsId, S4GgDp.SkinId, S4GgDp.NetworkName.Value, S4GgDp.IsPlaystationPlayer);
		});
		RegisterPlayerAction("Poof Player", (PlayerState tbIKVS) =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			tbIKVS.LocomotionPlayer.RPC_ComparePlayerStateToHost((bool)(false), tbIKVS.HatId, tbIKVS.ColorId, tbIKVS.HandsId, tbIKVS.SkinId, tbIKVS.NetworkName.Value, tbIKVS.IsPlaystationPlayer);
		});
		RegisterPlayerAction("Log Player UserId", (PlayerState QTeK1U) =>
		{
			MelonLogger.Msg(QTeK1U.NetworkName.Value + _003CModule_003E.wmwAxPYhuHm("|({\u000e(>)\u0012?{2({", 91) + QTeK1U.PlayerModerationID.Value);
		});
		RegisterPlayerAction("Kill Player", (PlayerState kWCQO2) =>
		{
			MB68Hv.Ec6kxn(kWCQO2, kWCQO2);
		});
		RegisterPlayerAction("Infect Player", (PlayerState i2jR3g) =>
		{
			MB68Hv.hwStPp(i2jR3g, i2jR3g);
		});
		RegisterPlayerAction("Fake Kill Player", (PlayerState iL6k8J) =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			iL6k8J.RPC_ShowDeathAnim((PlayerRef)(iL6k8J.PlayerId), (PlayerRef)(iL6k8J.PlayerId), false, false);
		});
		RegisterPlayerAction("Fake Infect Player", (PlayerState tNL78W) =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			tNL78W.RPC_ShowInfectAnim((PlayerRef)(tNL78W.PlayerId), (PlayerRef)(tNL78W.PlayerId));
		});
		RegisterPlayerAction("Revive Player [H]", (PlayerState kDDXps) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			kDDXps.IsAlive = (bool)(true);
		});
		RegisterPlayerToggle("Schizo Player [H]", "", (PlayerState kOyvDa) => (UnityEngine.Object)(UnityEngine.Object)GHRyge.SchizoBodyTarget == (UnityEngine.Object)(UnityEngine.Object)kOyvDa, (PlayerState val, bool ezT5IO) =>
		{
			GHRyge.SchizoBodiesV1 = ezT5IO;
			GHRyge.SchizoBodyTarget = (ezT5IO ? val : null);
			MB68Hv.kPcuUY(ezT5IO);
		}, null, saveState: false);
		RegisterPlayerToggle("Give RGB Name [H]", "", (PlayerState zbGVFt) => (UnityEngine.Object)(UnityEngine.Object)GHRyge.RGBNameTarget == (UnityEngine.Object)(UnityEngine.Object)zbGVFt, MB68Hv.jb6fkx, null, saveState: false);
		RegisterPlayerToggle("Twerk Player [H]", "", (PlayerState LAZqgE) => GHRyge.TwerkPlayer, (PlayerState Y2KU8U, bool twerkPlayer) =>
		{
			GHRyge.TwerkPlayer = twerkPlayer;
		});
		RegisterPlayerAction("All Vote Player", MB68Hv.oeQJDb);
		RegisterPlayerAction("Force Call Meeting", (PlayerState XM59uj) =>
		{
			MB68Hv.EPUkI2(XM59uj);
		});
		RegisterPlayerAction("Force Report Body", (PlayerState KUiOsR) =>
		{
			MB68Hv.EPUkI2(KUiOsR, KUiOsR);
		});
		RegisterPlayerAction("SS Change Name [H]", (PlayerState lTIkBa) =>
		{
			MB68Hv.sfDcM0(lTIkBa, GHRyge.SSName.Value);
		});
		RegisterPlayerToggle("Spaz Color", "", (PlayerState CP9DG2) => GHRyge.SpazColors, (PlayerState riMzz, bool yLECVu) =>
		{
			GHRyge.SpazColors = yLECVu;
			if (yLECVu)
			{
				MelonCoroutines.Start(_0pL5D5.a9RW8F(riMzz));
			}
		});
		RegisterPlayerAction("Random Cosmetic Set", MB68Hv.mfhUNx);
		RegisterPlayerToggle("Spaz Cosmetics [H]", "", delegate
		{
			return GHRyge.SpazCosmetics;
		}, (PlayerState nx4SaF, bool YeGccg) =>
		{
			GHRyge.SpazCosmetics = YeGccg;
		});
		RegisterPlayerAction("Wardrobe Swap", (PlayerState target) =>
		{
			MB68Hv.StartWardrobeSwap(target);
		});
		RegisterPlayerAction("Kick From Task/Sabotage", (PlayerState X3FOwo) =>
		{
			X3FOwo.LocomotionPlayer.TaskPlayer.RPC_InterruptTask();
		});
		RegisterPlayerToggle("Disable Players Tasks", "", (PlayerState AQzbFs) => GHRyge.BreakPlayerTasks, (PlayerState Z1FwQw, bool breakPlayerTasks) =>
		{
			GHRyge.BreakPlayerTasks = breakPlayerTasks;
		});
		RegisterPlayerAction("Freeze Player Rig [H]", (PlayerState OVTI3b) =>
		{
			OVTI3b.IsSpawned = false;
		});
		RegisterPlayerAction("UnFreeze Player Rig [H]", (PlayerState TshZWm) =>
		{
			TshZWm.IsSpawned = true;
		});
		RegisterPlayerToggle("Make Spam Chat", "", (PlayerState LlnRxI) => GHRyge.PlayerSpamChat, (PlayerState uVGGYB, bool uu0tK2) =>
		{
			GHRyge.PlayerSpamChat = uu0tK2;
		});
		RegisterPlayerToggle("Spam Bodies [H]", "", (PlayerState EfnXWO) => (UnityEngine.Object)(UnityEngine.Object)MB68Hv.spamBodiesTarget == (UnityEngine.Object)(UnityEngine.Object)EfnXWO, MB68Hv._99WqmG, null, saveState: false);
		_2neYFX.ulDE2F(this);
		JarvisMod.Initialize(this);
		Config.Load();
		JarvisMod.LoadPrefix(Config);
	}

	internal void RestoreToggles()
	{
		if (togglesRestored || GHRyge.Loading)
		{
			return;
		}
		togglesRestored = true;
		if (!GHRyge.RememberToggles)
		{
			return;
		}
		foreach (ModuleInfo module in Modules)
		{
			if (!module.IsAction && !module.Enabled && Config.EnabledOnLoad.Contains(module.Name))
			{
				Trigger(module);
			}
		}
	}

	internal void EnforceVip()
	{
		if (IsVip)
		{
			return;
		}
		foreach (ModuleInfo module in Modules)
		{
			if (module.VipOnly && !module.IsAction && module.Enabled)
			{
				module.Enabled = false;
				try
				{
					module.Changed?.Invoke(obj: false);
				}
				catch
				{
				}
			}
		}
	}

	internal ModuleInfo AddVipButton(string name, Action clicked, string category = "Client")
	{
		ModuleInfo moduleInfo = AddButton(name, clicked, "", category);
		moduleInfo.VipOnly = true;
		return moduleInfo;
	}

	internal ModuleInfo AddVipToggle(string name, Action<bool> changed, string category = "Client")
	{
		ModuleInfo moduleInfo = AddToggle(name, changed, category);
		moduleInfo.VipOnly = true;
		return moduleInfo;
	}

	internal ModuleInfo AddToggle(string name, Action<bool> changed, string category = "Client")
	{
		ModuleInfo moduleInfo = new ModuleInfo
		{
			Name = name,
			Changed = changed,
			Category = category
		};
		Modules.Add(moduleInfo);
		return moduleInfo;
	}

	internal ModuleInfo AddButton(string name, Action clicked, string detail = "", string category = "Client")
	{
		return AddButton(name, () =>
		{
			clicked();
			return true;
		}, detail, category);
	}

	internal ModuleInfo AddButton(string name, Func<bool> clicked, string detail = "", string category = "Client")
	{
		ModuleInfo moduleInfo = new ModuleInfo
		{
			Name = name,
			IsAction = true,
			Action = clicked,
			Detail = detail,
			Category = category
		};
		Modules.Add(moduleInfo);
		return moduleInfo;
	}

	internal void Trigger(ModuleInfo module)
	{
		if (!aQSaaC.Valid || (module.VipOnly && !IsVip))
		{
			return;
		}
		try
		{
			if (module.IsAction)
			{
				Func<bool>? action = module.Action;
				if (action != null && !action())
				{
					XhuKLn.cG434o("[<color=yellow>INFO</color>] " + module.Name + " needs you in a game");
				}
			}
			else
			{
				bool flag = !module.Enabled;
				module.Changed?.Invoke(flag);
				module.Enabled = flag;
				XhuKLn.cG434o(flag ? ("[<color=green>ON</color>] " + module.Name) : ("[<color=red>OFF</color>] " + module.Name));
				Config.Save();
			}
		}
		catch (System.Exception ex)
		{
			MelonLogger.Error(module.Name + " failed: " + ex.Message);
			XhuKLn.cG434o("[<color=red>ERROR</color>] " + module.Name + " failed");
		}
	}

	internal void RegisterPlayerAction(string label, Action<PlayerState> action, Action<PlayerState>? openSettings = null)
	{
		PlayerActions.Add(new PlayerActionInfo
		{
			Label = label,
			Run = action,
			OpenSettings = openSettings
		});
	}

	internal void RegisterPlayerToggle(string label, string detail, Func<PlayerState, bool> read, Action<PlayerState, bool> set, Action<PlayerState>? openSettings = null, bool saveState = true)
	{
		string configKey = "PlayerToggle:" + label;
		PlayerActions.Add(new PlayerActionInfo
		{
			Label = label,
			Detail = detail,
			OpenSettings = openSettings,
			ReadToggle = read,
			SetToggle = (PlayerState C5soOE, bool LMQPN8) =>
			{
				set(C5soOE, LMQPN8);
				if (LMQPN8)
				{
					activePlayerToggles.Add((C5soOE, set));
				}
				else
				{
					activePlayerToggles.Remove((C5soOE, set));
				}
				if (saveState)
				{
					string text = MainConfig.PlayerKey(configKey, C5soOE);
					Config.PlayerToggles[text] = LMQPN8;
					AppliedPlayerToggles.Add(text);
					Config.Save();
				}
			}
		});
	}

	internal static PlayerState? Target()
	{
		PlayerState selectedPlayer = GHRyge.SelectedPlayer;
		if (selectedPlayer == null)
		{
			return null;
		}
		SpawnManager? spawn = _7Xh12l.Spawn;
		var val = ((spawn != null) ? spawn.ActivePlayerStates : null);
		try
		{
			if ((UnityEngine.Object)(UnityEngine.Object)selectedPlayer == (UnityEngine.Object)null || val == null || !((Component)selectedPlayer).gameObject.activeInHierarchy)
			{
				throw new System.InvalidOperationException();
			}
			for (int i = 0; i < val.Count; i++)
			{
				if ((UnityEngine.Object)(UnityEngine.Object)val[i] != (UnityEngine.Object)null && val[i].PlayerId == selectedPlayer.PlayerId)
				{
					return selectedPlayer;
				}
			}
		}
		catch
		{
		}
		GHRyge.SelectedPlayer = null;
		return null;
	}

	internal void DisablePlayerToggles(PlayerState player)
	{
		foreach (PlayerActionInfo playerAction in PlayerActions)
		{
			if (playerAction.ReadToggle == null || playerAction.SetToggle == null)
			{
				continue;
			}
			try
			{
				if (playerAction.ReadToggle(player))
				{
					playerAction.SetToggle(player, arg2: false);
				}
			}
			catch (System.Exception ex)
			{
				MelonLogger.Error(playerAction.Label + " reset failed: " + ex.Message);
			}
			string text = MainConfig.PlayerKey("PlayerToggle:" + playerAction.Label, player);
			Config.PlayerToggles[text] = false;
			AppliedPlayerToggles.Add(text);
		}
		activePlayerToggles.RemoveWhere(((PlayerState Player, Action<PlayerState, bool> Set) By9GqQ) => (UnityEngine.Object)(UnityEngine.Object)By9GqQ.Player == (UnityEngine.Object)(UnityEngine.Object)player);
		Config.Save();
	}

	internal void DisableAll()
	{
		foreach (ModuleInfo module in Modules)
		{
			if (!module.IsAction && module.Enabled)
			{
				try
				{
					module.Changed?.Invoke(obj: false);
				}
				catch (System.Exception ex)
				{
					MelonLogger.Error(module.Name + " reset failed: " + ex.Message);
				}
				module.Enabled = false;
			}
		}
		(PlayerState, Action<PlayerState, bool>)[] array = activePlayerToggles.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			(PlayerState, Action<PlayerState, bool>) tuple = array[i];
			try
			{
				tuple.Item2(tuple.Item1, arg2: false);
			}
			catch (System.Exception ex2)
			{
				MelonLogger.Error("Player toggle reset failed: " + ex2.Message);
			}
		}
		activePlayerToggles.Clear();
		AppliedPlayerToggles.Clear();
	}

	internal void RegisterPlayerSettings(string label, string detail, Action<PlayerState> openSettings)
	{
		PlayerActions.Add(new PlayerActionInfo
		{
			Label = label,
			Detail = detail,
			OpenSettings = openSettings
		});
	}

	internal void AddPlayerSettings(string label, Action<PlayerState> openSettings)
	{
		(PlayerActions.Find((PlayerActionInfo playerActionInfo) => playerActionInfo.Label == label) ?? throw new ArgumentException("Register the player control first: " + label, "label")).OpenSettings = openSettings;
	}
}