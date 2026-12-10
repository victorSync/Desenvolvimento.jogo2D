using UnityEngine;

/// <summary>
/// Pequenas particulas de feedback visual (moeda coletada, inimigo derrotado).
/// </summary>
public class Pop : MonoBehaviour
{
    SpriteRenderer sr;
    Vector2 vel;
    float life = 0.5f;
    float t;

    public static void Burst(Vector3 pos, Color color, int count)
    {
        if (Art.SquareSprite == null) return;
        for (int i = 0; i < count; i++)
        {
            GameObject go = new GameObject("Pop");
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * 0.3f;

            SpriteRenderer r = go.AddComponent<SpriteRenderer>();
            r.sprite = Art.SquareSprite;
            r.color = color;
            r.sortingOrder = 30;

            Pop p = go.AddComponent<Pop>();
            p.sr = r;

            float a = (i / (float)count) * Mathf.PI * 2f;
            p.vel = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 3.6f + Vector2.up * 2.2f;
        }
    }

    void Update()
    {
        t += Time.deltaTime;
        if (t >= life)
        {
            Destroy(gameObject);
            return;
        }

        transform.position += (Vector3)(vel * Time.deltaTime);
        vel += Vector2.down * 13f * Time.deltaTime;
        transform.localScale = Vector3.one * (0.3f * (1f - (t / life) * 0.7f));

        if (sr != null)
        {
            Color c = sr.color;
            c.a = 1f - t / life;
            sr.color = c;
        }
    }
}
