
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movimentação")]
    public float velocidade = 5f;
    public float forcaPulo = 10f;

    [Header("Verificação do Chão")]
    public LayerMask camadaChao;

    [Header("Som dos Passos")]
    public AudioClip somPassos;
    public float intervaloPassos = 0.20f;

    [Header("Som do Pulo")]
    public AudioClip somPulo;
    public float volumePulo = 0.7f;

    private Rigidbody2D rb;
    private BoxCollider2D colisor;
    private SpriteRenderer spriteRenderer;

    private AudioSource audioPassos;
    private AudioSource audioPulo;

    private float movimento;
    private float cronometroPassos;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        colisor = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // AudioSource dos passos
        audioPassos = GetComponent<AudioSource>();

        if (audioPassos == null)
            audioPassos = gameObject.AddComponent<AudioSource>();

        audioPassos.playOnAwake = false;
        audioPassos.loop = false;
        audioPassos.spatialBlend = 0f;

        // AudioSource exclusivo do pulo
        audioPulo = gameObject.AddComponent<AudioSource>();

        audioPulo.playOnAwake = false;
        audioPulo.loop = false;
        audioPulo.spatialBlend = 0f;
        audioPulo.volume = volumePulo;
    }

    void Update()
    {
        Keyboard teclado = Keyboard.current;

        if (teclado == null)
            return;

        movimento = 0f;

        if (teclado.aKey.isPressed ||
            teclado.leftArrowKey.isPressed)
        {
            movimento = -1f;
        }

        if (teclado.dKey.isPressed ||
            teclado.rightArrowKey.isPressed)
        {
            movimento = 1f;
        }

        // Virar o personagem
        if (movimento < 0)
            spriteRenderer.flipX = true;
        else if (movimento > 0)
            spriteRenderer.flipX = false;

        // Pulo e som do pulo
        if (teclado.spaceKey.wasPressedThisFrame && EstaNoChao())
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                forcaPulo
            );

            if (somPulo != null)
            {
                audioPulo.PlayOneShot(somPulo);
            }

            // Interromper os passos ao pular
            audioPassos.Stop();
            cronometroPassos = 0f;
        }

        ControlarPassos();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            movimento * velocidade,
            rb.linearVelocity.y
        );
    }

    void ControlarPassos()
    {
        bool andando = Mathf.Abs(movimento) > 0.01f;
        bool noChao = EstaNoChao() && rb.linearVelocity.y <= 0.01f;

        if (!andando || !noChao || somPassos == null)
        {
            audioPassos.Stop();
            cronometroPassos = 0f;
            return;
        }

        if (!audioPassos.isPlaying)
        {
            cronometroPassos += Time.deltaTime;

            if (cronometroPassos >= intervaloPassos)
            {
                audioPassos.PlayOneShot(somPassos);
                cronometroPassos = 0f;
            }
        }
    }

    bool EstaNoChao()
    {
        Bounds limites = colisor.bounds;

        Vector2 posicaoPes = new Vector2(
            limites.center.x,
            limites.min.y - 0.05f
        );

        return Physics2D.OverlapCircle(
            posicaoPes,
            0.12f,
            camadaChao
        ) != null;
    }
}
