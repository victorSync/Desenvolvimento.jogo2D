using UnityEngine;

/// <summary>
/// Cola um fundo (ceu em degrade) na camera, cobrindo a tela.
/// </summary>
public class BackgroundFitter : MonoBehaviour
{
    Camera cam;
    SpriteRenderer sr;
    Transform view;

    public void Setup(Camera c)
    {
        cam = c;
        GameObject go = new GameObject("Ceu");
        go.transform.SetParent(transform, false);
        sr = go.AddComponent<SpriteRenderer>();
        sr.sortingOrder = -1000;
        view = go.transform;
        SetTheme(0);
    }

    public void SetTheme(int index)
    {
        if (sr == null || Art.Skies == null) return;
        sr.sprite = Art.Skies[Mathf.Clamp(index, 0, Art.Skies.Length - 1)];
    }

    void LateUpdate()
    {
        if (cam == null || sr == null || sr.sprite == null || view == null) return;

        view.localPosition = new Vector3(0f, 0f, 25f);

        float h = cam.orthographicSize * 2f;
        float w = h * cam.aspect + 1.5f;
        Vector2 size = sr.sprite.bounds.size;
        view.localScale = new Vector3(w / size.x, h / size.y, 1f);
    }
}
