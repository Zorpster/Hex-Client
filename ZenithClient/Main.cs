using System;
using System.Reflection;
using _4KTtZa;
using _4UkLzx;
using _7pwiKk;
using ArCMp7;
using ArmHCg;
using bMJtSs;
using HarmonyLib;
using jW3GPk;
using laXVaq;
using lGb5Ax;
using m1HGWN;
using MelonLoader;
using ntM78X;
using QVspbm;
using UnityEngine;
using Whr53t;
using x4m17F;
using Y5RQF1;

namespace ZenithClient;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
public sealed class Main
{
	private MainGUI? gui;

	private static HarmonyLib.Harmony? harmony;

	private ModuleManager? modules;

	private roIXKv? vrMenu;

	private bool running;

	public void SetLicenseInfo(string json, bool refresh)
	{
		f18gkX.Update(json, refresh);
	}

	public void Heartbeat(long remainingMs)
	{
		aQSaaC.l4dVO6(remainingMs);
		_2neYFX.k9YFRx();
	}

	public string? ConsumeSecurityAlert()
	{
		return _5GPejk.EaptYM();
	}

	public void Start(Func<string, IntPtr, float, bool, bool>? nativeScriptRunner = null)
	{
		if (f18gkX.Current != null && !f18gkX.Current.Expired)
		{
			MelonLogger.Msg("License accepted: " + f18gkX.Current.Plan + ", " + (f18gkX.Current.Lifetime ? "lifetime" : ("expires " + LicenseInfo.Date(f18gkX.Current.ExpiresAt)?.ToString("u"))));
		}
		else
		{
			MelonLogger.Msg("Starting without license validation.");
		}
		SHAK1l.GcDKSz(nativeScriptRunner ?? ((_, _, _, _) => false));
		if (harmony == null)
		{
			HarmonyLib.Harmony val = new HarmonyLib.Harmony("ZenithClient.Patches");
			val.PatchAll(typeof(Main).Assembly);
			harmony = val;
		}
		modules = new ModuleManager();
		gui = new MainGUI(modules);
		vrMenu = new roIXKv(modules);
		_2neYFX.MXExnU();
		running = true;
	}

	public void Update()
	{
		if (running)
		{
			if (!aQSaaC.Valid)
			{
				Stop();
				return;
			}
			if (gui != null && gui.IntroActive)
			{
				gui.Update();
				XhuKLn.Update();
				return;
			}
			_5GPejk._0boPew();
			_7Xh12l.Update();
			_2neYFX.Update();
			modules?.EnforceVip();
			gui?.Update();
			vrMenu?.Update();
			MB68Hv.ydwVmM();
			_7eVSVK.Update();
			JarvisMod.Update();
			XhuKLn.Update();
		}
	}

	public void Gui()
	{
		if (running && aQSaaC.Valid)
		{
			if (gui != null && gui.IntroActive)
			{
				gui.Draw();
				return;
			}
			RnWCgO.jMY7Kn();
			gui?.Draw();
			XhuKLn.MfNMUI();
		}
	}

	public void SceneInitialized(int buildIndex, string sceneName)
	{
		if (running)
		{
			GHRyge._InGame = sceneName != "Title" && sceneName != "Boot";
			iBKVBt.li5sMN();
			MB68Hv.VniKjv();
			hDoyT0.QFNyud();
			MB68Hv.WyUUs6();
			MB68Hv.P6TOF4();
			MB68Hv.P3C8q3();
			MB68Hv.abVbZF();
			MB68Hv.BMf76e();
			RnWCgO.L6Xbsy();
			_7eVSVK.w80ag0();
			_7Xh12l.tSRt8n(sceneName);
			GHRyge.SceneLoadedAt = Time.time;
			MB68Hv.fullbrightFogs.Clear();
			MB68Hv.ODOxAh();
			gui?.ResetPlayers();
			g9dTVN.mD5Ynf();
		}
	}

	public void Stop()
	{
		bool flag = f18gkX.Current?.Trial ?? false;
		running = false;
		try
		{
			modules?.DisableAll();
		}
		finally
		{
			HarmonyLib.Harmony? val = harmony;
			if (val != null)
			{
				val.UnpatchSelf();
			}
			harmony = null;
			hDoyT0.QFNyud();
			MB68Hv.WyUUs6();
			MB68Hv.P6TOF4();
			MB68Hv.P3C8q3();
			MB68Hv.abVbZF();
			MB68Hv.BMf76e();
			RnWCgO.L6Xbsy();
			iBKVBt.li5sMN();
			gui = null;
			if (flag)
			{
				XhuKLn.sv2lfK("[<color=yellow>TRIAL</color> Your trial has concluded");
				MelonLogger.Msg("Your trial has concluded.");
				Application.Quit();
			}
		}
	}
}
