using System.Collections;
using UnityEngine;

/// <summary>
/// Cuida do fluxo do jogo: vidas, pontos, troca de fase, vitoria e derrota.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager I;

    public enum GameState { Playing, Busy, Over }

    GameState state = GameState.Busy;

    public int Score { get; private set; }
    public int Lives { get; private set; }
    public int LevelIndex { get; private set; }
    public int CoinsInLevel { get; private set; }
    public int CoinsTotal { get; private set; }

    public bool IsPlaying { get { return state == GameState.Playing; } }
    public int LevelCount { get { return MapData.Maps.Length; } }

    Transform levelRoot;
    GameObject playerGO;
    Camera cam;
    CameraFollow follow;
    Hud hud;
    AudioSource music;

    void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }
        I = this;

        Physics2D.queriesHitTriggers = false;
        Art.EnsureBuilt();
        Sfx.EnsureBuilt();

        SetupCamera();
        hud = Hud.Create();
        CreateMusic();

        Lives = 3;
        Score = 0;
        StartLevel(0);
    }

    void SetupCamera()
    {
        cam = Camera.main;
        if (cam == null)
        {
            GameObject go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            cam = go.AddComponent<Camera>();
        }

        cam.orthographic = true;
        cam.orthographicSize = 6.5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.12f, 0.13f, 0.2f);
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 120f;
        cam.transform.position = new Vector3(0f, 6.5f, -10f);

        if (cam.GetComponent<AudioListener>() == null) cam.gameObject.AddComponent<AudioListener>();

        follow = cam.GetComponent<CameraFollow>();
        if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow>();

        BackgroundFitter bg = cam.GetComponent<BackgroundFitter>();
        if (bg == null) bg = cam.gameObject.AddComponent<BackgroundFitter>();
        bg.Setup(cam);
    }

    void CreateMusic()
    {
        music = gameObject.AddComponent<AudioSource>();
        music.clip = Sfx.Music;
        music.loop = true;
        music.playOnAwake = false;
        music.volume = 0.28f;
        music.Play();
    }

    public void StartLevel(int index)
    {
        StopAllCoroutines();
        LevelIndex = Mathf.Clamp(index, 0, LevelCount - 1);

        if (levelRoot != null) Destroy(levelRoot.gameObject);
        if (playerGO != null) Destroy(playerGO);

        levelRoot = new GameObject("Fase " + (LevelIndex + 1)).transform;
        LevelBuilder.LevelInfo info = LevelBuilder.Build(LevelIndex, levelRoot);

        CoinsInLevel = 0;
        CoinsTotal = info.coins;

        CreatePlayer(info.spawn);

        BackgroundFitter bg = cam.GetComponent<BackgroundFitter>();
        if (bg != null) bg.SetTheme(LevelIndex);

        if (follow != null)
        {
            follow.target = playerGO.transform;
            follow.SetBounds(info.width, info.height, cam.orthographicSize, cam.aspect);
            follow.SnapToTarget();
        }

        state = GameState.Playing;

        hud.SetLevel(LevelIndex, LevelCount);
        hud.SetScore(Score);
        hud.SetLives(Lives);
        hud.SetCoins(0, CoinsTotal);
        hud.Message("FASE " + (LevelIndex + 1), 1.1f);
    }

    void CreatePlayer(Vector3 spawn)
    {
        playerGO = new GameObject("Jogador");
        playerGO.transform.position = spawn;

        SpriteRenderer sr = playerGO.AddComponent<SpriteRenderer>();
        sr.sprite = Art.Idle[0];
        sr.sortingOrder = 10;

        Rigidbody2D rb = playerGO.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3.2f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        BoxCollider2D col = playerGO.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.6f, 0.92f);
        col.offset = new Vector2(0f, 0.46f);
        col.sharedMaterial = LevelBuilderPlayerMaterial();

        playerGO.AddComponent<PlayerController>();
    }

    static PhysicsMaterial2D LevelBuilderPlayerMaterial()
    {
        PhysicsMaterial2D m = new PhysicsMaterial2D("JogadorSemAtrito");
        m.friction = 0f;
        m.bounciness = 0f;
        return m;
    }

    public void CollectCoin()
    {
        CoinsInLevel++;
        AddScore(10);
        if (hud != null) hud.SetCoins(CoinsInLevel, CoinsTotal);
    }

    public void AddScore(int value)
    {
        Score += value;
        if (hud != null) hud.SetScore(Score);
    }

    public void LoseLife()
    {
        if (state != GameState.Playing) return;

        Lives--;
        Sfx.Play(Sfx.Hurt, 0.8f);
        if (hud != null) hud.SetLives(Lives);

        if (Lives <= 0) StartCoroutine(GameOverRoutine());
    }

    public void CompleteLevel()
    {
        if (state != GameState.Playing) return;

        state = GameState.Busy;
        AddScore(100);
        Sfx.Play(Sfx.Win, 0.85f);
        if (hud != null) hud.Message("FASE CONCLUIDA!", 1.5f);
        StartCoroutine(NextRoutine());
    }

    IEnumerator NextRoutine()
    {
        yield return new WaitForSeconds(1.9f);

        if (LevelIndex + 1 >= LevelCount)
        {
            state = GameState.Over;
            if (hud != null) hud.Message("VOCE VENCEU!\nPONTOS: " + Score + "\nR para jogar de novo", 30f);
        }
        else
        {
            StartLevel(LevelIndex + 1);
        }
    }

    IEnumerator GameOverRoutine()
    {
        state = GameState.Over;
        Sfx.Play(Sfx.Lose, 0.85f);
        if (hud != null) hud.Message("FIM DE JOGO\nR para tentar de novo", 30f);

        yield return new WaitForSeconds(3.5f);
        RestartAll();
    }

    public void RestartAll()
    {
        StopAllCoroutines();
        Score = 0;
        Lives = 3;
        StartLevel(0);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) RestartAll();
        if (Input.GetKeyDown(KeyCode.Escape)) Application.Quit();
    }
}
