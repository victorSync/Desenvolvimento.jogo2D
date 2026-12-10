using UnityEngine;

/// <summary>
/// Camera que segue o jogador e respeita os limites da fase.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothTime = 0.12f;
    public Vector2 boundsMin;
    public Vector2 boundsMax;
    public bool hasBounds;

    Vector3 velocity;

    public void SetBounds(float width, float height, float orthoSize, float aspect)
    {
        float halfH = orthoSize;
        float halfW = orthoSize * aspect;
        boundsMin = new Vector2(halfW, halfH);
        boundsMax = new Vector2(Mathf.Max(halfW, width - halfW), Mathf.Max(halfH, height - halfH));
        hasBounds = true;
    }

    Vector3 Desired()
    {
        if (target == null) return transform.position;
        Vector3 want = new Vector3(target.position.x, target.position.y + 1.8f, -10f);
        if (hasBounds)
        {
            want.x = Mathf.Clamp(want.x, boundsMin.x, boundsMax.x);
            want.y = Mathf.Clamp(want.y, boundsMin.y, boundsMax.y);
        }
        return want;
    }

    public void SnapToTarget()
    {
        transform.position = Desired();
        velocity = Vector3.zero;
    }

    void LateUpdate()
    {
        if (target == null) return;
        transform.position = Vector3.SmoothDamp(transform.position, Desired(), ref velocity, smoothTime);
    }
}
