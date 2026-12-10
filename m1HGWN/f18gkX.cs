using System;
using System.Linq;
using System.Text.Json;
using System.Threading;
using Fxfc31;
using ZenithClient;

namespace m1HGWN;

internal static class f18gkX
{
	private static readonly JsonSerializerOptions afbG3P = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true
	};

	private static LicenseInfo? n8oWou;

	internal static LicenseInfo? Current => Volatile.Read(ref n8oWou);

	private static string SWspfV(JsonElement AzA4mi, string lQQGjj)
	{
		if (!AzA4mi.TryGetProperty(lQQGjj, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return "";
		}
		return value.GetString() ?? "";
	}

	private static bool gTHbYG(JsonElement VyL5CV, string _2Ar4Ws)
	{
		if (VyL5CV.TryGetProperty(_2Ar4Ws, out var value))
		{
			return value.ValueKind == JsonValueKind.True;
		}
		return false;
	}

	private static long? e14r8p(JsonElement ifluWR, string l0RlBe)
	{
		if (!ifluWR.TryGetProperty(l0RlBe, out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetInt64(out var value2))
		{
			return null;
		}
		return value2;
	}

	internal static bool Update(string HTX1A3, bool _9EnBdY)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(HTX1A3) || HTX1A3.Length > 16384)
			{
				return false;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(HTX1A3);
			JsonElement rootElement = jsonDocument.RootElement;
			if (rootElement.ValueKind != JsonValueKind.Object)
			{
				return false;
			}
			LicenseInfo licenseInfo = new LicenseInfo
			{
				DiscordId = SWspfV(rootElement, _003CModule_003E.wmwAxPYhuHm("çêðàìñçÊç", 131)),
				DiscordUsername = SWspfV(rootElement, _003CModule_003E.wmwAxPYhuHm("§ª°\u00a0¬±§\u0096°¦±\u00ad¢®¦", 195)),
				DiscordDisplayName = SWspfV(rootElement, _003CModule_003E.wmwAxPYhuHm("þóéùõèþÞóéêöûãÔû÷ÿ", 154)),
				LicenseKey = SWspfV(rootElement, _003CModule_003E.wmwAxPYhuHm("8=71:'1\u001f1-", 84)),
				Plan = SWspfV(rootElement, _003CModule_003E.wmwAxPYhuHm("ÊÖÛÔ", 186)),
				Status = SWspfV(rootElement, _003CModule_003E.wmwAxPYhuHm("\u008f\u0088\u009d\u0088\u0089\u008f", 252)),
				Lifetime = gTHbYG(rootElement, _003CModule_003E.wmwAxPYhuHm("\u0002\a\b\v\u001a\a\u0003\v", 110)),
				ExpiresAt = e14r8p(rootElement, _003CModule_003E.wmwAxPYhuHm("\u001a\a\u000f\u0016\r\u001a\f>\v", 127)),
				RedeemedAt = e14r8p(rootElement, _003CModule_003E.wmwAxPYhuHm("dsrss{srWb", 22)),
				UpdatedAt = e14r8p(rootElement, _003CModule_003E.wmwAxPYhuHm("¬©½\u00b8\u00ad¼½\u0098\u00ad", 217)),
				Authentications = (int)e14r8p(rootElement, _003CModule_003E.wmwAxPYhuHm("\u0084\u0090\u0091\u008d\u0080\u008b\u0091\u008c\u0086\u0084\u0091\u008c\u008a\u008b\u0096", 229)).GetValueOrDefault(),
				DeviceBound = gTHbYG(rootElement, _003CModule_003E.wmwAxPYhuHm("ïîýâèîÉäþåï", 139)),
				Vip = gTHbYG(rootElement, _003CModule_003E.wmwAxPYhuHm("ÆÙÀ", 176)),
				Trial = gTHbYG(rootElement, _003CModule_003E.wmwAxPYhuHm("\u0090\u0096\u008d\u0085\u0088", 228))
			};
			if (licenseInfo.DiscordId.Length == 0 || licenseInfo.DiscordId.Length > 25 || !licenseInfo.DiscordId.All(char.IsDigit))
			{
				return false;
			}
			if (licenseInfo.LicenseKey.Length > 128 || licenseInfo.DiscordUsername.Length > 80 || licenseInfo.DiscordDisplayName.Length > 80 || licenseInfo.Plan.Length > 80 || licenseInfo.Status.Length > 80)
			{
				return false;
			}
			if (_9EnBdY)
			{
				LicenseInfo current = Current;
				if (current == null || licenseInfo.DiscordId != current.DiscordId)
				{
					return false;
				}
				licenseInfo.LicenseKey = current.LicenseKey;
			}
			OYehU9.cNByx6(licenseInfo);
			Volatile.Write(ref n8oWou, licenseInfo);
			return true;
		}
		catch (JsonException)
		{
			return false;
		}
		catch (ArgumentException)
		{
			return false;
		}
	}
}
