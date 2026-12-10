using UnityEngine;

/// <summary>
/// Gera todos os sprites do jogo por codigo (pixel art procedural).
/// Nenhuma imagem externa e necessaria: o projeto abre e roda do zero.
/// </summary>
public static class Art
{
    public static Sprite[] Idle;
    public static Sprite[] Run;
    public static Sprite[] Jump;
    public static Sprite[] Fall;
    public static Sprite[] Climb;

    public static Sprite[] EnemyWalk;
    public static Sprite[] Coins;
    public static Sprite GroundGrass;
    public static Sprite GroundDirt;
    public static Sprite Brick;
    public static Sprite LadderTile;
    public static Sprite Spike;
    public static Sprite Flag;
    public static Sprite[] Skies;
    public static Sprite SquareSprite;

    static bool built;

    // ------------------------------------------------------------------ cores
    public static Color Hex(string h)
    {
        Color c;
        if (ColorUtility.TryParseHtmlString("#" + h, out c)) return c;
        return Color.magenta;
    }

    static readonly Color OutlineC = Hex("1b1a22");
    static readonly Color SkinC = Hex("f3c9a2");
    static readonly Color SkinDarkC = Hex("e2b189");
    static readonly Color HairC = Hex("46301f");
    static readonly Color ShirtC = Hex("4a90d9");
    static readonly Color ShirtDarkC = Hex("3b76b8");
    static readonly Color PantsC = Hex("2f3e5a");
    static readonly Color ShoeC = Hex("22222b");

    // ------------------------------------------------------------------ entrada
    public static void EnsureBuilt()
    {
        if (built) return;
        built = true;

        Idle = new Sprite[] { CharSprite(0, 0), CharSprite(0, 1) };
        Run = new Sprite[] { CharSprite(1, 0), CharSprite(1, 1), CharSprite(1, 2), CharSprite(1, 3) };
        Jump = new Sprite[] { CharSprite(2, 0) };
        Fall = new Sprite[] { CharSprite(3, 0) };
        Climb = new Sprite[] { CharSprite(4, 0), CharSprite(4, 1) };

        EnemyWalk = new Sprite[] { EnemySprite(0), EnemySprite(1) };

        Coins = new Sprite[8];
        for (int i = 0; i < 8; i++) Coins[i] = CoinSprite(i);

        GroundGrass = TileSprite(true);
        GroundDirt = TileSprite(false);
        Brick = BrickSprite();
        LadderTile = LadderSprite();
        Spike = SpikeSprite();
        Flag = FlagSprite();

        Skies = new Sprite[] { SkySprite(0), SkySprite(1), SkySprite(2) };
        SquareSprite = SquareTex();
    }

    // ------------------------------------------------------------------ helpers
    static Texture2D NewTex(int w, int h)
    {
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Point;
        t.wrapMode = TextureWrapMode.Clamp;
        var px = new Color32[w * h];
        for (int i = 0; i < px.Length; i++) px[i] = new Color32(0, 0, 0, 0);
        t.SetPixels32(px);
        return t;
    }

    static void Fill(Texture2D t, int x, int y, int w, int h, Color c)
    {
        for (int yy = y; yy < y + h; yy++)
        {
            if (yy < 0 || yy >= t.height) continue;
            for (int xx = x; xx < x + w; xx++)
            {
                if (xx < 0 || xx >= t.width) continue;
                t.SetPixel(xx, yy, c);
            }
        }
    }

    static void Disc(Texture2D t, float cx, float cy, float rx, float ry, Color c)
    {
        int x0 = Mathf.FloorToInt(cx - rx), x1 = Mathf.CeilToInt(cx + rx);
        int y0 = Mathf.FloorToInt(cy - ry), y1 = Mathf.CeilToInt(cy + ry);
        for (int y = y0; y <= y1; y++)
        {
            if (y < 0 || y >= t.height) continue;
            for (int x = x0; x <= x1; x++)
            {
                if (x < 0 || x >= t.width) continue;
                float dx = (x + 0.5f - cx) / rx;
                float dy = (y + 0.5f - cy) / ry;
                if (dx * dx + dy * dy <= 1f) t.SetPixel(x, y, c);
            }
        }
    }

    /// Desenha um contorno escuro de 1 pixel ao redor da silhueta.
    static void AddOutline(Texture2D t)
    {
        int w = t.width, h = t.height;
        var src = t.GetPixels32();
        var dst = (Color32[])src.Clone();
        var outline = (Color32)OutlineC;
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int i = y * w + x;
                if (src[i].a > 0) continue;
                bool near = false;
                if (x > 0 && src[i - 1].a > 0) near = true;
                else if (x < w - 1 && src[i + 1].a > 0) near = true;
                else if (y > 0 && src[i - w].a > 0) near = true;
                else if (y < h - 1 && src[i + w].a > 0) near = true;
                if (near) dst[i] = outline;
            }
        }
        t.SetPixels32(dst);
    }

    static Sprite Make(Texture2D t, float ppu, Vector2 pivot)
    {
        t.Apply(false, false);
        return Sprite.Create(t, new Rect(0f, 0f, t.width, t.height), pivot, ppu, 0, SpriteMeshType.FullRect);
    }

    // ------------------------------------------------------------------ personagem
    /// state 0 idle | 1 run | 2 jump | 3 fall | 4 climb
    static Sprite CharSprite(int state, int frame)
    {
        var t = NewTex(22, 22);

        int bob = 0;
        int legPhase = 0;
        bool tuck = false;
        int armUp = 0;

        switch (state)
        {
            case 0: bob = frame == 1 ? 1 : 0; break;
            case 1:
                int[] phases = new int[] { 1, 0, -1, 0 };
                legPhase = phases[frame % 4];
                break;
            case 2: tuck = true; armUp = 3; break;
            case 3: armUp = 1; break;
            case 4: armUp = 3; bob = frame % 2; break;
        }

        int torsoY = 8 + bob;
        int torsoH = 6;

        // pernas
        int lx = 7, rx = 13;
        int ly = 2, ry = 2;
        if (legPhase > 0) { lx = 6; ly = 3; }
        if (legPhase < 0) { rx = 14; ry = 3; }
        if (tuck) { ly = 4; ry = 5; }

        Fill(t, lx, ly, 3, torsoY - ly, PantsC);
        Fill(t, rx, ry, 3, torsoY - ry, PantsC);
        Fill(t, lx - 1, ly - 2, 5, 2, ShoeC);
        Fill(t, rx - 1, ry - 2, 5, 2, ShoeC);

        // tronco
        Fill(t, 7, torsoY, 9, torsoH, ShirtC);
        Fill(t, 7, torsoY, 2, torsoH, ShirtDarkC);
        Fill(t, 7, torsoY + torsoH - 1, 9, 1, ShirtDarkC);

        // bracos
        int ay = torsoY + 1;
        int handY = ay - 2;
        if (armUp > 0)
        {
            ay = torsoY + torsoH - 2 + armUp;
            handY = ay + 4;
        }
        Fill(t, 4, ay, 3, 5, ShirtC);
        Fill(t, 16, ay, 3, 5, ShirtC);
        Fill(t, 4, handY, 3, 2, SkinC);
        Fill(t, 16, handY, 3, 2, SkinC);

        // cabeca
        Disc(t, 11, 16 + bob, 4.6f, 4.4f, HairC);
        Disc(t, 11.3f, 15.4f + bob, 3.7f, 3.6f, SkinC);
        Fill(t, 6, 18 + bob, 6, 3, HairC);
        // olhos e boca (olhando para a direita)
        Fill(t, 12, 16 + bob, 1, 2, OutlineC);
        Fill(t, 14, 16 + bob, 1, 2, OutlineC);
        Fill(t, 12, 13 + bob, 3, 1, SkinDarkC);

        AddOutline(t);
        return Make(t, 22f, new Vector2(0.5f, 0.02f));
    }

    // ------------------------------------------------------------------ inimigo
    static Sprite EnemySprite(int frame)
    {
        var t = NewTex(22, 18);
        Color body = Hex("d9534f");
        Color bodyDark = Hex("b03f3c");
        Color bodyLight = Hex("ef6f6b");

        float squash = frame == 0 ? 0f : 1f;
        float ry = 6.4f - squash * 0.8f;
        float cy = 2f + ry;
        Disc(t, 11f, cy, 8f + squash * 0.7f, ry, body);
        Fill(t, 3, 0, 16, 2, bodyDark);
        Disc(t, 8f, cy + 2f, 2.2f, 1.6f, bodyLight);

        // olhos
        Fill(t, 7, Mathf.RoundToInt(cy), 2, 3, Color.white);
        Fill(t, 13, Mathf.RoundToInt(cy), 2, 3, Color.white);
        Fill(t, 8, Mathf.RoundToInt(cy), 1, 2, OutlineC);
        Fill(t, 14, Mathf.RoundToInt(cy), 1, 2, OutlineC);

        AddOutline(t);
        return Make(t, 20f, new Vector2(0.5f, 0.02f));
    }

    // ------------------------------------------------------------------ moeda
    static Sprite CoinSprite(int frame)
    {
        var t = NewTex(16, 16);
        Color gold = Hex("f4c542");
        Color goldDark = Hex("d99a2b");
        Color goldLight = Hex("ffe89a");

        float phase = frame / 8f * Mathf.PI * 2f;
        float rx = Mathf.Abs(Mathf.Cos(phase));
        rx = 1.6f + rx * 4.4f;

        Disc(t, 8f, 8f, rx, 6.2f, goldDark);
        Disc(t, 8f, 8f, rx * 0.82f, 5.2f, gold);
        if (rx > 3.2f) Disc(t, 8f - rx * 0.25f, 9.6f, rx * 0.28f, 1.5f, goldLight);

        AddOutline(t);
        return Make(t, 16f, new Vector2(0.5f, 0.5f));
    }

    // ------------------------------------------------------------------ tiles
    static Sprite TileSprite(bool grass)
    {
        var t = NewTex(16, 16);
        Color dirt = Hex("6b4a2f");
        Color dirt2 = Hex("5a3d26");
        Color dirt3 = Hex("7d5838");
        Color grassC = Hex("5fbf6a");
        Color grassD = Hex("4a9e57");
        Color grassL = Hex("7ed88a");

        Fill(t, 0, 0, 16, 16, dirt);
        Fill(t, 0, 3, 16, 1, dirt2);
        for (int i = 0; i < 12; i++)
        {
            int x = (i * 7 + 3) % 16;
            int y = (i * 5 + 2) % 12;
            Fill(t, x, y, 2, 1, i % 2 == 0 ? dirt2 : dirt3);
        }

        if (grass)
        {
            Fill(t, 0, 12, 16, 4, grassC);
            Fill(t, 0, 15, 16, 1, grassL);
            Fill(t, 0, 12, 16, 1, grassD);
            Fill(t, 2, 11, 2, 1, grassD);
            Fill(t, 9, 11, 3, 1, grassD);
        }

        return Make(t, 16f, new Vector2(0.5f, 0.5f));
    }

    static Sprite BrickSprite()
    {
        var t = NewTex(16, 16);
        Color stone = Hex("5f646c");
        Color stoneL = Hex("7c828c");
        Color stoneD = Hex("484d55");

        Fill(t, 0, 0, 16, 16, stone);
        Fill(t, 0, 14, 16, 2, stoneL);
        Fill(t, 0, 0, 16, 2, stoneD);
        Fill(t, 0, 7, 16, 1, stoneD);
        Fill(t, 8, 8, 1, 8, stoneD);
        Fill(t, 4, 0, 1, 8, stoneD);
        Fill(t, 12, 0, 1, 8, stoneD);
        Fill(t, 1, 9, 3, 1, stoneL);
        Fill(t, 10, 2, 3, 1, stoneL);

        return Make(t, 16f, new Vector2(0.5f, 0.5f));
    }

    static Sprite LadderSprite()
    {
        var t = NewTex(16, 16);
        Color wood = Hex("9a6a3c");
        Color woodD = Hex("7a512c");

        Fill(t, 3, 0, 2, 16, wood);
        Fill(t, 11, 0, 2, 16, wood);
        Fill(t, 3, 0, 1, 16, woodD);
        Fill(t, 11, 0, 1, 16, woodD);
        Fill(t, 4, 3, 8, 2, wood);
        Fill(t, 4, 11, 8, 2, wood);
        Fill(t, 4, 3, 8, 1, woodD);
        Fill(t, 4, 11, 8, 1, woodD);

        return Make(t, 16f, new Vector2(0.5f, 0.5f));
    }

    static Sprite SpikeSprite()
    {
        var t = NewTex(16, 9);
        Color metal = Hex("c9ced6");
        Color metalD = Hex("8f959e");
        Color baseC = Hex("4a4f57");

        Fill(t, 0, 0, 16, 2, baseC);
        for (int i = 0; i < 3; i++)
        {
            int cx = 2 + i * 5;
            for (int y = 1; y < 8; y++)
            {
                int half = Mathf.RoundToInt((8 - y) * 0.42f);
                Fill(t, cx - half, y, half * 2 + 1, 1, y > 4 ? metal : metalD);
            }
        }

        return Make(t, 16f, new Vector2(0.5f, 0.01f));
    }

    static Sprite FlagSprite()
    {
        var t = NewTex(18, 34);
        Color pole = Hex("d8d8e0");
        Color poleD = Hex("9a9aa6");
        Color red = Hex("e04b4b");
        Color redD = Hex("b33737");

        Fill(t, 6, 0, 2, 34, pole);
        Fill(t, 8, 0, 1, 34, poleD);
        Fill(t, 5, 33, 4, 2, Hex("f4c542"));

        for (int y = 18; y < 32; y++)
        {
            int w = Mathf.RoundToInt((32 - y) * 0.62f);
            Fill(t, 9, y, w, 1, y % 4 == 0 ? redD : red);
        }

        return Make(t, 18f, new Vector2(0.5f, 0.01f));
    }

    static Sprite SquareTex()
    {
        var t = NewTex(8, 8);
        Fill(t, 0, 0, 8, 8, Color.white);
        return Make(t, 8f, new Vector2(0.5f, 0.5f));
    }

    static Sprite SkySprite(int theme)
    {
        int size = 64;
        var t = new Texture2D(size, size, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Bilinear;
        t.wrapMode = TextureWrapMode.Clamp;

        Color top, bottom, hill, hill2;
        if (theme == 0)
        {
            top = Hex("6fb5ea"); bottom = Hex("d9f0ff");
            hill = Hex("9fd0e8"); hill2 = Hex("b8e0f2");
        }
        else if (theme == 1)
        {
            top = Hex("f08a5d"); bottom = Hex("ffe3bd");
            hill = Hex("e0a48c"); hill2 = Hex("f2c2a0");
        }
        else
        {
            top = Hex("4b3f7a"); bottom = Hex("c3a6d8");
            hill = Hex("6d5f9e"); hill2 = Hex("8677b3");
        }

        for (int y = 0; y < size; y++)
        {
            float f = y / (float)(size - 1);
            Color c = Color.Lerp(bottom, top, Mathf.SmoothStep(0f, 1f, f));
            for (int x = 0; x < size; x++) t.SetPixel(x, y, c);
        }

        // sol / lua
        Color sun = theme == 2 ? Hex("f6f2d0") : Hex("fff3c4");
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - (theme == 2 ? 46 : 48), dy = y - 44;
                if (dx * dx + dy * dy < 64f) t.SetPixel(x, y, sun);
            }
        }

        // morros
        for (int x = 0; x < size; x++)
        {
            float h1 = 12f + Mathf.Sin(x * 0.13f) * 4f + Mathf.Sin(x * 0.31f) * 1.6f;
            float h2 = 6f + Mathf.Sin(x * 0.09f + 1.7f) * 3f;
            for (int y = 0; y < size; y++)
            {
                if (y < h1) t.SetPixel(x, y, hill);
                if (y < h2) t.SetPixel(x, y, hill2);
            }
        }

        t.Apply(false, false);
        return Sprite.Create(t, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 1f, 0, SpriteMeshType.FullRect);
    }
}
