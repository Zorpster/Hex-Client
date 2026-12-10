using System;
using System.Reflection;

namespace ZenithClient;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
internal sealed class LicenseInfo
{
	public string LicenseKey { get; set; } = "";

	public string DiscordId { get; set; } = "";

	public string DiscordUsername { get; set; } = "";

	public string DiscordDisplayName { get; set; } = "";

	public string Plan { get; set; } = "";

	public string Status { get; set; } = "";

	public bool Lifetime { get; set; }

	public long? ExpiresAt { get; set; }

	public long? RedeemedAt { get; set; }

	public long? UpdatedAt { get; set; }

	public int Authentications { get; set; }

	public bool DeviceBound { get; set; }

	public bool Vip { get; init; }

	public bool Trial { get; set; }

	internal bool Expired
	{
		get
		{
			if (!Lifetime)
			{
				DateTimeOffset? dateTimeOffset = Date(ExpiresAt);
				if (dateTimeOffset.HasValue)
				{
					DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
					return valueOrDefault <= DateTimeOffset.UtcNow;
				}
			}
			return false;
		}
	}

	internal static DateTimeOffset? Date(long? milliseconds)
	{
		if (milliseconds.HasValue)
		{
			long valueOrDefault = milliseconds.GetValueOrDefault();
			if (valueOrDefault >= -62135596800000L && valueOrDefault <= 253402300799999L)
			{
				return DateTimeOffset.FromUnixTimeMilliseconds(milliseconds.Value);
			}
		}
		return null;
	}
}
