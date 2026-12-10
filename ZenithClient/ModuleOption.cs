using System;
using System.Reflection;
using UnityEngine;

namespace ZenithClient;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
internal sealed class ModuleOption
{
	public string Label = "";

	public Func<float>? Height;

	public Action<Rect> Draw = (Rect gIaL90) =>
	{
	};
}
