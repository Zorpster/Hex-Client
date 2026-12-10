using System.Reflection;

namespace ZenithClient;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
internal sealed class ConfigValue<T>
{
	public T Value;

	public ConfigValue(T value)
	{
		Value = value;
	}
}
