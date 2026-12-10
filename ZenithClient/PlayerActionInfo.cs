using System;
using System.Reflection;
using Il2CppSG.Airlock;

namespace ZenithClient;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
internal sealed class PlayerActionInfo
{
	public string Label = "";

	public string Detail = "";

	public Func<string>? ReadDetail;

	public Action<PlayerState> Run = (PlayerState IHAyzn) =>
	{
	};

	public Action<PlayerState>? OpenSettings;

	public Func<PlayerState, bool>? ReadToggle;

	public Action<PlayerState, bool>? SetToggle;
}
