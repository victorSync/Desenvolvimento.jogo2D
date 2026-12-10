using UnityEngine;

/// <summary>
/// Escada: avisa o jogador que ele pode escalar enquanto estiver dentro da area.
/// </summary>
public class Ladder : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController p = other.GetComponent<PlayerController>();
        if (p != null) p.SetLadder(this);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        PlayerController p = other.GetComponent<PlayerController>();
        if (p != null) p.ClearLadder(this);
    }
}
