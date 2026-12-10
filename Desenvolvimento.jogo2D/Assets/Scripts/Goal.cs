using UnityEngine;

/// <summary>
/// Bandeira de chegada: conclui a fase.
/// </summary>
public class Goal : MonoBehaviour
{
    bool done;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (done) return;
        if (other.GetComponent<PlayerController>() == null) return;

        done = true;
        if (GameManager.I != null) GameManager.I.CompleteLevel();
    }
}
