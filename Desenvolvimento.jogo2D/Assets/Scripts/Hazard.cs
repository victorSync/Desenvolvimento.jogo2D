using UnityEngine;

/// <summary>
/// Espinhos: tiram uma vida ao encostar.
/// </summary>
public class Hazard : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        Touch(other);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        Touch(other);
    }

    void Touch(Collider2D other)
    {
        PlayerController p = other.GetComponent<PlayerController>();
        if (p != null) p.Hurt();
    }
}
