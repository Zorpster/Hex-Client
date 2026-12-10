using System;
using System.Collections.Generic;
using System.Reflection;

namespace ZenithClient;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
internal sealed class ModuleInfo
{
	public Func<string>? ReadDetail;

	public string Name = "";

	public string Category = "Client";

	public bool Enabled;

	public bool VipOnly;

	public bool IsAction;

	public bool HasValue;

	public bool HasKeybind = true;

	public float Value;

	public float MinValue;

	public float MaxValue = 1f;

	public int Keybind;

	public int DefaultKeybind;

	public Func<bool>? Action;

	public bool Held;

	public float PressedUntil;

	public string Detail = "";

	public Action<bool>? Changed;

	public readonly List<ModuleOption> CustomOptions = new List<ModuleOption>();
}
