using UnityEngine;

/// <summary>
/// Controle do personagem: andar, correr, pular e escalar.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 6.2f;
    public float runSpeed = 9.8f;
    public float jumpSpeed = 15f;
    public float climbSpeed = 4.6f;
    public float gravityScale = 3.2f;

    Rigidbody2D rb;
    BoxCollider2D box;
    SpriteRenderer sr;
    Ladder ladder;

    Vector3 spawn = Vector3.zero;
    float inputX;
    bool running;
    bool grounded;
    bool climbing;
    bool facingRight = true;
    bool dead;
    float coyote;
    float jumpBuffer;
    float invuln;
    float animT;

    static readonly Collider2D[] hits = new Collider2D[12];

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
        sr = GetComponent<SpriteRenderer>();

        spawn = transform.position;
        rb.gravityScale = gravityScale;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        if (sr != null)
        {
            sr.sortingOrder = 10;
            sr.sprite = Art.Idle[0];
        }
    }

    void Update()
    {
        GameManager gm = GameManager.I;
        UpdateBlink();

        if (gm == null || !gm.IsPlaying || dead)
        {
            inputX = 0f;
            Animate(0f);
            return;
        }

        inputX = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) inputX -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) inputX += 1f;
        running = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        if (Input.GetKeyDown(KeyCode.Space)) jumpBuffer = 0.14f;

        if (inputX > 0.01f) facingRight = true;
        else if (inputX < -0.01f) facingRight = false;
        if (sr != null) sr.flipX = !facingRight;

        if (transform.position.y < -5f) Hurt();

        Animate(inputX);
    }

    void FixedUpdate()
    {
        GameManager gm = GameManager.I;
        if (gm == null || !gm.IsPlaying || dead)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        Vector2 pos = rb.position;
        grounded = CheckGround(pos);

        bool up = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
        bool down = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);

        if (ladder != null && up) climbing = true;
        if (ladder == null) climbing = false;

        float vx = rb.velocity.x;
        float vy = rb.velocity.y;
        float dt = Time.fixedDeltaTime;

        if (climbing)
        {
            rb.gravityScale = 0f;
            float v = (up ? 1f : 0f) - (down ? 1f : 0f);
            vy = v * climbSpeed;
            vx = Mathf.MoveTowards(vx, inputX * 3.4f, 45f * dt);

            if (grounded && v < 0f)
            {
                climbing = false;
                rb.gravityScale = gravityScale;
            }

            if (jumpBuffer > 0f)
            {
                climbing = false;
                rb.gravityScale = gravityScale;
                vy = jumpSpeed * 0.9f;
                jumpBuffer = 0f;
                Sfx.Play(Sfx.Jump, 0.8f);
            }
        }
        else
        {
            rb.gravityScale = gravityScale;

            if (grounded) coyote = 0.12f;
            else coyote -= dt;

            if (jumpBuffer > 0f && coyote > 0f)
            {
                vy = jumpSpeed;
                jumpBuffer = 0f;
                coyote = 0f;
                Sfx.Play(Sfx.Jump, 0.85f);
            }
            else
            {
                jumpBuffer = Mathf.Max(0f, jumpBuffer - dt);
            }

            float target = inputX * (running ? runSpeed : walkSpeed);
            float accel = grounded ? 75f : 40f;
            vx = Mathf.MoveTowards(vx, target, accel * dt);

            // soltou o pulo antes da hora: sobe menos (pulo variavel)
            if (vy > 0.5f && !Input.GetKey(KeyCode.Space)) vy *= 0.86f;
        }

        rb.velocity = new Vector2(vx, vy);
    }

    bool CheckGround(Vector2 pos)
    {
        int n = Physics2D.OverlapBoxNonAlloc(new Vector2(pos.x, pos.y - 0.02f), new Vector2(0.5f, 0.14f), 0f, hits);
        for (int i = 0; i < n; i++)
        {
            Collider2D c = hits[i];
            if (c == null || c == box || c.isTrigger) continue;
            if (c.attachedRigidbody == rb) continue;
            return true;
        }
        return false;
    }

    void Animate(float h)
    {
        if (sr == null) return;

        if (climbing)
        {
            Play(Art.Climb, 9f);
            return;
        }
        if (!grounded && rb.velocity.y > 0.6f)
        {
            sr.sprite = Art.Jump[0];
            return;
        }
        if (!grounded && rb.velocity.y < -0.6f)
        {
            sr.sprite = Art.Fall[0];
            return;
        }
        bool moving = Mathf.Abs(h) > 0.05f && Mathf.Abs(rb.velocity.x) > 0.5f;
        if (moving) Play(Art.Run, running ? 15f : 11f);
        else Play(Art.Idle, 2.6f);
    }

    void Play(Sprite[] frames, float fps)
    {
        animT += Time.deltaTime * fps;
        int idx = Mathf.Abs(Mathf.FloorToInt(animT)) % frames.Length;
        sr.sprite = frames[idx];
    }

    void UpdateBlink()
    {
        if (sr == null) return;
        if (invuln > 0f)
        {
            invuln -= Time.deltaTime;
            sr.enabled = Mathf.Repeat(invuln, 0.18f) > 0.09f;
            if (invuln <= 0f) sr.enabled = true;
        }
    }

    public void SetLadder(Ladder l)
    {
        ladder = l;
    }

    public void ClearLadder(Ladder l)
    {
        if (ladder != l) return;
        ladder = null;
        climbing = false;
        if (rb != null) rb.gravityScale = gravityScale;
    }

    public void Hurt()
    {
        if (dead || invuln > 0f) return;
        GameManager gm = GameManager.I;
        if (gm == null || !gm.IsPlaying) return;

        gm.LoseLife();
        if (gm.Lives <= 0)
        {
            dead = true;
            rb.velocity = Vector2.zero;
            return;
        }
        Respawn();
    }

    public void Respawn()
    {
        rb.velocity = Vector2.zero;
        rb.position = spawn;
        transform.position = spawn;
        climbing = false;
        rb.gravityScale = gravityScale;
        invuln = 1.6f;
        jumpBuffer = 0f;
        coyote = 0f;
    }
}
