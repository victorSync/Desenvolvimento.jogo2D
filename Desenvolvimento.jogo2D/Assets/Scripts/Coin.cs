using UnityEngine;

/// <summary>
/// Moeda coletavel: gira, flutua e da pontos ao tocar no jogador.
/// </summary>
public class Coin : MonoBehaviour
{
    SpriteRenderer sr;
    Vector3 basePos;
    float t;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.sortingOrder = 5;
        basePos = transform.position;
        t = Random.value * 2f;
    }

    void Update()
    {
        t += Time.deltaTime;
        if (sr != null && Art.Coins != null)
        {
            int idx = Mathf.Abs(Mathf.FloorToInt(t * 9f)) % Art.Coins.Length;
            sr.sprite = Art.Coins[idx];
        }
        transform.position = basePos + new Vector3(0f, Mathf.Sin(t * 3f) * 0.07f, 0f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null) return;
        if (GameManager.I == null) return;

        GameManager.I.CollectCoin();
        Sfx.Play(Sfx.Coin, 0.75f);
        Pop.Burst(transform.position, Art.Hex("f4c542"), 6);
        Destroy(gameObject);
    }
}
