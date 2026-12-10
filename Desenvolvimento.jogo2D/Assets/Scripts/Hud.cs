using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Interface do jogo: pontos, moedas, vidas, fase e mensagens centrais.
/// </summary>
public class Hud : MonoBehaviour
{
    Font font;
    Sprite whiteSprite;
    Text scoreText, coinText, livesText, levelText, messageText;
    Coroutine msgRoutine;

    public static Hud Create()
    {
        GameObject go = new GameObject("HUD");
        Canvas canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;

        CanvasScaler scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1600f, 900f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        Hud hud = go.AddComponent<Hud>();
        hud.Build();
        return hud;
    }

    void Build()
    {
        font = LoadFont();
        whiteSprite = WhiteSprite();

        RectTransform bar = Panel(transform, "Barra", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 100f));
        Image barImg = bar.gameObject.AddComponent<Image>();
        barImg.sprite = whiteSprite;
        barImg.color = new Color(0.07f, 0.08f, 0.13f, 0.62f);
        barImg.raycastTarget = false;

        scoreText = Label(bar, "Pontos", "PONTOS 0000", 38, TextAnchor.MiddleLeft,
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(34f, 0f), new Vector2(340f, 60f), Color.white, FontStyle.Bold);

        coinText = Label(bar, "Moedas", "MOEDAS 0/0", 38, TextAnchor.MiddleLeft,
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(360f, 0f), new Vector2(320f, 60f), Color.white, FontStyle.Bold);

        livesText = Label(bar, "Vidas", "VIDAS 3", 38, TextAnchor.MiddleLeft,
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(670f, 0f), new Vector2(260f, 60f), Color.white, FontStyle.Bold);

        levelText = Label(bar, "Fase", "FASE 1/3", 38, TextAnchor.MiddleRight,
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-34f, 0f), new Vector2(300f, 60f), Color.white, FontStyle.Bold);

        messageText = Label(transform, "Mensagem", "", 96, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 70f), new Vector2(1400f, 320f), Color.white, FontStyle.Bold);
        Outline outline = messageText.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0.05f, 0.05f, 0.1f, 0.85f);
        outline.effectDistance = new Vector2(4f, -4f);

        Label(transform, "Dica", "A/D ou setas: andar   -   Shift: correr   -   Espaco: pular   -   W/S: escada   -   R: reiniciar", 26, TextAnchor.LowerCenter,
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 18f), new Vector2(1500f, 40f), new Color(0.1f, 0.1f, 0.15f, 0.75f), FontStyle.Bold);
    }

    static Font LoadFont()
    {
        Font f = null;
        try { f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch { }
        if (f == null)
        {
            try { f = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { }
        }
        if (f == null)
        {
            string[] names = Font.GetOSInstalledFontNames();
            if (names != null && names.Length > 0) f = Font.CreateDynamicFontFromOSFont(names[0], 36);
        }
        return f;
    }

    static Sprite WhiteSprite()
    {
        Texture2D t = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        Color32[] px = new Color32[16];
        for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, 255);
        t.SetPixels32(px);
        t.Apply();
        return Sprite.Create(t, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 4f);
    }

    static RectTransform Panel(Transform parent, string name, Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return rt;
    }

    Text Label(Transform parent, string name, string text, int size, TextAnchor align,
        Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 box, Color color, FontStyle style)
    {
        RectTransform rt = Panel(parent, name, aMin, aMax, pivot, pos, box);
        Text t = rt.gameObject.AddComponent<Text>();
        t.font = font;
        t.text = text;
        t.fontSize = size;
        t.fontStyle = style;
        t.color = color;
        t.alignment = align;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;

        Shadow sh = rt.gameObject.AddComponent<Shadow>();
        sh.effectColor = new Color(0f, 0f, 0f, 0.55f);
        sh.effectDistance = new Vector2(2f, -2f);
        return t;
    }

    public void SetScore(int v)
    {
        if (scoreText != null) scoreText.text = "PONTOS " + v.ToString("0000");
    }

    public void SetCoins(int got, int total)
    {
        if (coinText != null) coinText.text = "MOEDAS " + got + "/" + total;
    }

    public void SetLives(int v)
    {
        if (livesText != null) livesText.text = "VIDAS " + Mathf.Max(0, v);
    }

    public void SetLevel(int index, int total)
    {
        if (levelText != null) levelText.text = "FASE " + (index + 1) + "/" + total;
    }

    public void Message(string msg, float hold = 1.5f)
    {
        if (messageText == null) return;
        if (msgRoutine != null) StopCoroutine(msgRoutine);
        msgRoutine = StartCoroutine(Flash(msg, hold));
    }

    IEnumerator Flash(string msg, float hold)
    {
        messageText.text = msg;
        SetAlpha(messageText, 1f);
        yield return new WaitForSeconds(hold);

        float t = 0f;
        while (t < 0.45f)
        {
            t += Time.deltaTime;
            SetAlpha(messageText, 1f - t / 0.45f);
            yield return null;
        }
        messageText.text = "";
        SetAlpha(messageText, 1f);
    }

    static void SetAlpha(Text t, float a)
    {
        Color c = t.color;
        c.a = Mathf.Clamp01(a);
        t.color = c;
    }
}
