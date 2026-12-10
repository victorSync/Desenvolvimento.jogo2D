using UnityEngine;

/// <summary>
/// Monta a fase no mundo a partir do desenho em texto (MapData).
/// # = chao | B = plataforma | H = escada | o = moeda | E = inimigo
/// ^ = espinho | P = inicio | F = chegada
/// </summary>
public static class LevelBuilder
{
    public struct LevelInfo
    {
        public Vector3 spawn;
        public float width;
        public float height;
        public int coins;
        public int enemies;
    }

    static PhysicsMaterial2D noFriction;

    static PhysicsMaterial2D NoFriction
    {
        get
        {
            if (noFriction == null)
            {
                noFriction = new PhysicsMaterial2D("SemAtrito");
                noFriction.friction = 0f;
                noFriction.bounciness = 0f;
            }
            return noFriction;
        }
    }

    public static LevelInfo Build(int index, Transform root)
    {
        index = Mathf.Clamp(index, 0, MapData.Maps.Length - 1);
        string[] map = MapData.Maps[index];
        int rows = map.Length;
        int cols = map[0].Length;

        LevelInfo info;
        info.spawn = new Vector3(2.5f, 2f, 0f);
        info.width = cols;
        info.height = rows;
        info.coins = 0;
        info.enemies = 0;

        Transform tiles = new GameObject("Cenario").transform;
        tiles.SetParent(root, false);

        for (int r = 0; r < rows; r++)
        {
            int c = 0;
            while (c < cols)
            {
                char ch = map[r][c];
                float y = rows - r - 1;
                float x = c + 0.5f;

                if (ch == '#' || ch == 'B')
                {
                    // desenha tile por tile, mas junta o colisor em um bloco so
                    int start = c;
                    while (c < cols && (map[r][c] == '#' || map[r][c] == 'B')) c++;

                    for (int cc = start; cc < c; cc++)
                    {
                        bool grass = map[r][cc] == '#' && (r == 0 || map[r - 1][cc] != '#');
                        Sprite sprite = map[r][cc] == '#' ? (grass ? Art.GroundGrass : Art.GroundDirt) : Art.Brick;
                        MakeSprite(tiles, "Tile", new Vector3(cc + 0.5f, y + 0.5f, 0f), sprite, map[r][cc] == '#' ? 0 : 1);
                    }

                    GameObject solid = new GameObject("Colisor");
                    solid.transform.SetParent(tiles, false);
                    solid.transform.position = new Vector3(start + (c - start) * 0.5f, y + 0.5f, 0f);
                    BoxCollider2D box = solid.AddComponent<BoxCollider2D>();
                    box.size = new Vector2(c - start, 1f);
                    box.sharedMaterial = NoFriction;
                    continue;
                }

                if (ch == 'H')
                {
                    GameObject lad = MakeSprite(root, "Escada", new Vector3(x, y + 0.5f, 0f), Art.LadderTile, 3);
                    BoxCollider2D lc = lad.AddComponent<BoxCollider2D>();
                    lc.isTrigger = true;
                    lc.size = new Vector2(0.95f, 1f);
                    lad.AddComponent<Ladder>();
                }
                else if (ch == 'o')
                {
                    GameObject coin = MakeSprite(root, "Moeda", new Vector3(x, y + 0.5f, 0f), Art.Coins[0], 5);
                    CircleCollider2D cc = coin.AddComponent<CircleCollider2D>();
                    cc.isTrigger = true;
                    cc.radius = 0.42f;
                    coin.AddComponent<Coin>();
                    info.coins++;
                }
                else if (ch == 'E')
                {
                    GameObject enemy = MakeSprite(root, "Inimigo", new Vector3(x, y, 0f), Art.EnemyWalk[0], 6);
                    BoxCollider2D ec = enemy.AddComponent<BoxCollider2D>();
                    ec.isTrigger = true;
                    ec.size = new Vector2(0.8f, 0.62f);
                    ec.offset = new Vector2(0f, 0.32f);
                    enemy.AddComponent<Enemy>();
                    info.enemies++;
                }
                else if (ch == '^')
                {
                    GameObject spike = MakeSprite(root, "Espinho", new Vector3(x, y, 0f), Art.Spike, 4);
                    BoxCollider2D sc = spike.AddComponent<BoxCollider2D>();
                    sc.isTrigger = true;
                    sc.size = new Vector2(0.85f, 0.35f);
                    sc.offset = new Vector2(0f, 0.18f);
                    spike.AddComponent<Hazard>();
                }
                else if (ch == 'F')
                {
                    GameObject flag = MakeSprite(root, "Chegada", new Vector3(x, y, 0f), Art.Flag, 4);
                    BoxCollider2D fc = flag.AddComponent<BoxCollider2D>();
                    fc.isTrigger = true;
                    fc.size = new Vector2(1f, 2f);
                    fc.offset = new Vector2(0f, 1f);
                    flag.AddComponent<Goal>();
                }
                else if (ch == 'P')
                {
                    info.spawn = new Vector3(x, y, 0f);
                }

                c++;
            }
        }

        return info;
    }

    static GameObject MakeSprite(Transform parent, string name, Vector3 pos, Sprite sprite, int order)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        return go;
    }
}
