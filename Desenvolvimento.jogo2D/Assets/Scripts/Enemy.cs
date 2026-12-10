using UnityEngine;

/// <summary>
/// Inimigo que patrulha a plataforma e inverte ao encontrar parede ou fim do chao.
/// Pode ser derrotado pulando em cima.
/// </summary>
public class Enemy : MonoBehaviour
{
    public float speed = 1.7f;

    SpriteRenderer sr;
    int dir = 1;
    float animT;
    bool dead;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sortingOrder = 6;
            sr.sprite = Art.EnemyWalk[0];
        }
        dir = Random.value > 0.5f ? 1 : -1;
    }

    void Update()
    {
        GameManager gm = GameManager.I;
        if (gm == null || !gm.IsPlaying) return;

        transform.position += new Vector3(dir * speed * Time.deltaTime, 0f, 0f);

        Vector3 p = transform.position;
        bool wall = Physics2D.Raycast(new Vector2(p.x, p.y + 0.42f), Vector2.right * dir, 0.5f).collider != null;
        bool floor = Physics2D.Raycast(new Vector2(p.x + dir * 0.46f, p.y + 0.22f), Vector2.down, 0.55f).collider != null;

        if (wall || !floor) dir = -dir;

        if (sr != null)
        {
            animT += Time.deltaTime * 5f;
            sr.sprite = Art.EnemyWalk[Mathf.Abs(Mathf.FloorToInt(animT)) % Art.EnemyWalk.Length];
            sr.flipX = dir > 0;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController p = other.GetComponent<PlayerController>();
        if (p == null || dead) return;

        Rigidbody2D body = other.attachedRigidbody;
        bool fromAbove = body != null && body.velocity.y < -0.5f && other.transform.position.y > transform.position.y + 0.45f;

        if (fromAbove)
        {
            dead = true;
            if (GameManager.I != null) GameManager.I.AddScore(50);
            Sfx.Play(Sfx.Stomp, 0.9f);
            Pop.Burst(transform.position + Vector3.up * 0.4f, Art.Hex("d9534f"), 8);
            if (body != null) body.velocity = new Vector2(body.velocity.x, 9.5f);
            Destroy(gameObject);
        }
        else
        {
            p.Hurt();
        }
    }
}
