using System.Collections.Concurrent;
using System.Collections.Generic;
using MwqbpS;
using UnityEngine;
using Y5RQF1;

namespace x4m17F;

internal static class XhuKLn
{
	private sealed class Notification
	{
		public TextMesh Text;

		public float SpawnTime;

		public float Height;
	}

	private const float FadeTime = 0.5f;

	private const int MaxShown = 8;

	private static readonly List<Notification> MjirvS = new List<Notification>();

	private static readonly ConcurrentQueue<string> vv1s3Y = new ConcurrentQueue<string>();

	private static GameObject? S6zZ7f;

	private static Font? u7LNns;

	private static GUIStyle? mzgbpE;

	private static bool ra01Ng
	{
		get
		{
			if (GHRyge.NotificationsOnTop)
			{
				return !uTSOvl.IsVR;
			}
			return false;
		}
	}

	internal static void sv2lfK(string hZmXgE, bool _5dYzrY = false)
	{
		if (GHRyge.ShowNotifications | _5dYzrY)
		{
			vv1s3Y.Enqueue(hZmXgE);
		}
	}

	internal static void cG434o(string gkHjkm, bool eESlwC = false)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (!GHRyge.ShowNotifications && !eESlwC)
		{
			return;
		}
		if (GHRyge.Loading)
		{
			vv1s3Y.Enqueue(gkHjkm);
			return;
		}
		if ((UnityEngine.Object)(UnityEngine.Object)S6zZ7f == (UnityEngine.Object)null)
		{
			S6zZ7f = new GameObject(_003CModule_003E.wmwAxPYhuHm("_`klqm+Kjqlclfdqljkv", 5));
			UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(UnityEngine.Object)S6zZ7f);
			MjirvS.Clear();
		}
		if ((UnityEngine.Object)(UnityEngine.Object)u7LNns == (UnityEngine.Object)null)
		{
			u7LNns = Resources.GetBuiltinResource<Font>(_003CModule_003E.wmwAxPYhuHm("^wusqk@g|f{\u007fw<fft", 18));
		}
		GameObject val = new GameObject(_003CModule_003E.wmwAxPYhuHm("\u001c=&;4;13&;=<", 82));
		val.transform.SetParent(S6zZ7f.transform, false);
		MeshRenderer val2 = val.AddComponent<MeshRenderer>();
		((Renderer)val2).material = u7LNns.material;
		if (GHRyge.NotificationsOnTop)
		{
			((Renderer)val2).material.renderQueue = 5000;
			((Renderer)val2).material.SetInt(_003CModule_003E.wmwAxPYhuHm("lwpm`F^LPCM|jmTv}|", 25), 8);
		}
		((Renderer)val2).enabled = !ra01Ng;
		TextMesh val3 = val.AddComponent<TextMesh>();
		val3.font = u7LNns;
		val3.fontSize = 45;
		val3.characterSize = 0.009f * GHRyge.NotificationScale;
		val3.richText = true;
		val3.text = gkHjkm;
		MjirvS.Insert(0, new Notification
		{
			Text = val3,
			SpawnTime = Time.unscaledTime,
			Height = (0.072f + (float)(gkHjkm.Split('\n').Length - 1) * 0.03f) * GHRyge.NotificationScale
		});
		if (MjirvS.Count > 8)
		{
			UnityEngine.Object.Destroy((UnityEngine.Object)(UnityEngine.Object)((Component)MjirvS[8].Text).gameObject);
			MjirvS.RemoveAt(8);
		}
		maNRXT();
	}

	internal static void Update()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		string result;
		while (!GHRyge.Loading && vv1s3Y.TryDequeue(out result))
		{
			cG434o(result, eESlwC: true);
		}
		if (MjirvS.Count == 0)
		{
			return;
		}
		for (int num = MjirvS.Count - 1; num >= 0; num--)
		{
			Notification notification = MjirvS[num];
			float num2 = Time.unscaledTime - notification.SpawnTime;
			if ((UnityEngine.Object)(UnityEngine.Object)notification.Text != (UnityEngine.Object)null && num2 <= GHRyge.NotificationTime)
			{
				Color white = Color.white;
				white.a = Mathf.Clamp01((GHRyge.NotificationTime - num2) / 0.5f);
				notification.Text.color = white;
				Renderer component = ((Component)notification.Text).GetComponent<Renderer>();
				if ((UnityEngine.Object)(UnityEngine.Object)component != (UnityEngine.Object)null)
				{
					component.enabled = !ra01Ng;
				}
			}
			else
			{
				if ((UnityEngine.Object)(UnityEngine.Object)notification.Text != (UnityEngine.Object)null)
				{
					UnityEngine.Object.Destroy((UnityEngine.Object)(UnityEngine.Object)((Component)notification.Text).gameObject);
				}
				MjirvS.RemoveAt(num);
			}
		}
		maNRXT();
	}

	private static Texture2D? notifBgTex;

	internal static void MfNMUI()
	{
		if (!ra01Ng || MjirvS.Count == 0)
		{
			return;
		}
		GUI.depth = -1000;
		if (mzgbpE == null)
		{
			mzgbpE = new GUIStyle(GUI.skin.label)
			{
				richText = true,
				wordWrap = false
			};
		}
		if ((UnityEngine.Object)(UnityEngine.Object)notifBgTex == (UnityEngine.Object)null)
		{
			notifBgTex = new Texture2D(1, 1);
			notifBgTex.SetPixel(0, 0, new Color(0.08f, 0.08f, 0.1f, 0.85f));
			notifBgTex.Apply();
		}
		mzgbpE.fontSize = Mathf.Max(10, Mathf.RoundToInt(22f * GHRyge.NotificationScale * (float)Screen.height / 1080f));
		int notificationCorner = GHRyge.NotificationCorner;
		bool flag = notificationCorner == 0 || notificationCorner == 2;
		bool flag2 = notificationCorner >= 2;
		mzgbpE.alignment = (TextAnchor)((!flag2) ? (flag ? 8 : 6) : (flag ? 2 : 0));
		float pad = 24f;
		float maxW = (float)Screen.width * 0.5f;
		float yPos = (flag2 ? pad : ((float)Screen.height - pad));
		Color color = GUI.color;
		float spacing = 6f;
		float hPad = 14f;
		float vPad = 6f;
		foreach (Notification mjirv in MjirvS)
		{
			if (!((UnityEngine.Object)(UnityEngine.Object)mjirv.Text == (UnityEngine.Object)null))
			{
				string text = mjirv.Text.text;
				int lines = text.Split('\n').Length;
				float textH = (float)mzgbpE.fontSize * 1.35f * (float)lines;
				float cardH = textH + vPad * 2f;
				GUIContent content = new GUIContent(text);
				float textW = Mathf.Min(mzgbpE.CalcSize(content).x + hPad * 2f, maxW);
				float cardX = flag ? ((float)Screen.width - pad - textW) : pad;
				float cardY = flag2 ? yPos : (yPos - cardH);
				float alpha = mjirv.Text.color.a;
				GUI.color = new Color(1f, 1f, 1f, alpha * 0.85f);
				GUI.DrawTexture(new Rect(cardX, cardY, textW, cardH), (Texture)(UnityEngine.Object)notifBgTex);
				Color accentColor = new Color(0.6f, 0.04f, 0.04f, alpha);
				GUI.color = accentColor;
				GUI.DrawTexture(new Rect(cardX, cardY, 3f, cardH), (Texture)(UnityEngine.Object)Texture2D.whiteTexture);
				GUI.color = new Color(1f, 1f, 1f, alpha);
				GUI.Label(new Rect(cardX + hPad, cardY + vPad, textW - hPad * 2f, textH), text, mzgbpE);
				yPos += (flag2 ? (cardH + spacing) : (0f - cardH - spacing));
			}
		}
		GUI.color = color;
	}

	internal static void BFgDoh()
	{
		foreach (Notification mjirv in MjirvS)
		{
			if ((UnityEngine.Object)(UnityEngine.Object)mjirv.Text != (UnityEngine.Object)null)
			{
				UnityEngine.Object.Destroy((UnityEngine.Object)(UnityEngine.Object)((Component)mjirv.Text).gameObject);
			}
		}
		MjirvS.Clear();
	}

	private static void maNRXT()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		Camera main = Camera.main;
		if ((UnityEngine.Object)(UnityEngine.Object)main == (UnityEngine.Object)null || MjirvS.Count == 0)
		{
			return;
		}
		Transform transform = ((Component)main).transform;
		int num = (uTSOvl.IsVR ? 1 : GHRyge.NotificationCorner);
		bool flag = num == 0 || num == 2;
		bool flag2 = num >= 2;
		float num2 = (uTSOvl.IsVR ? 0.5f : 1.15f);
		float num3;
		if (uTSOvl.IsVR)
		{
			num3 = 0.35f;
		}
		else
		{
			num3 = (flag2 ? 0.38f : 0.45f);
		}
		Vector3 val = transform.position + transform.forward * 1.2f + transform.right * (flag ? num2 : (0f - num2)) + transform.up * (flag2 ? num3 : (0f - num3));
		TextAnchor anchor = (TextAnchor)((!flag2) ? (flag ? 8 : 6) : (flag ? 2 : 0));
		foreach (Notification mjirv in MjirvS)
		{
			if (!((UnityEngine.Object)(UnityEngine.Object)mjirv.Text == (UnityEngine.Object)null))
			{
				mjirv.Text.anchor = anchor;
				mjirv.Text.alignment = (TextAlignment)(flag ? 2 : 0);
				((Component)mjirv.Text).transform.SetPositionAndRotation(val, transform.rotation);
				val += (flag2 ? (-transform.up) : transform.up) * mjirv.Height;
			}
		}
	}
}
