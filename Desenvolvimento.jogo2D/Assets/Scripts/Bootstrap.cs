using UnityEngine;

/// <summary>
/// Ponto de entrada: ao apertar Play, monta o jogo do zero.
/// Assim a cena pode estar vazia, sem prefabs nem referencias arrastadas.
/// </summary>
public static class Bootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (Object.FindObjectOfType<GameManager>() != null) return;
        GameObject go = new GameObject("Jogo");
        go.AddComponent<GameManager>();
    }
}
