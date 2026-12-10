
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movimentação")]
    public float velocidade = 5f;
    public float forcaPulo = 10f;

    [Header("Verificação do Chão")]
    public LayerMask camadaChao;
    public float larguraVerificacao = 0.90f;
    public float alturaVerificacao = 0.15f;
    public float distanciaPes = 0.02f;

    [Header("Pulo Responsivo")]
    public float tempoCoyote = 0.12f;
    public float tempoBufferPulo = 0.15f;

    [Header("Dash")]
    public float velocidadeDash = 14f;
    public float duracaoDash = 0.18f;
    public float intervaloDash = 0.15f;

    [Header("Animação")]
    private Animator animator;

    [Header("Som dos Passos")]
    public float intervaloPassos = 0.30f;

    private Rigidbody2D rb;
    private BoxCollider2D colisor;
    private SpriteRenderer spriteRenderer;

    private float movimento;
    private float cronometroPassos;

    private float ultimoTempoNoChao = -100f;
    private float ultimoPedidoPulo = -100f;

    private float direcaoOlhar = 1f;
    private float proximoDash;

    private bool fazendoDash;
    private bool estaPulando;

    private float direcaoDash;
    private float gravidadeOriginal;
    private float velocidadeYAntesDash;

    [Header("Repulsão")]
    private float tempoRepulsao;
    private float velocidadeRepulsao;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        colisor = GetComponent<BoxCollider2D>();

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();

        if (spriteRenderer != null && spriteRenderer.flipX)
            direcaoOlhar = -1f;

        gravidadeOriginal = rb.gravityScale;
    }

    void Update()
    {
        Keyboard teclado = Keyboard.current;

        movimento = 0f;

        if (teclado != null)
        {
            if (teclado.aKey.isPressed ||
                teclado.leftArrowKey.isPressed)
                movimento = -1f;

            if (teclado.dKey.isPressed ||
                teclado.rightArrowKey.isPressed)
                movimento = 1f;

            if (!fazendoDash)
            {
                if (movimento < 0)
                {
                    direcaoOlhar = -1f;

                    if (spriteRenderer != null)
                        spriteRenderer.flipX = true;
                }
                else if (movimento > 0)
                {
                    direcaoOlhar = 1f;

                    if (spriteRenderer != null)
                        spriteRenderer.flipX = false;
                }
            }

            if (teclado.spaceKey.wasPressedThisFrame)
                ultimoPedidoPulo = Time.time;

            if ((teclado.leftShiftKey.wasPressedThisFrame ||
                 teclado.rightShiftKey.wasPressedThisFrame)
                 && !fazendoDash
                 && EstaNoChao()
                 && rb.linearVelocity.y <= 0.05f
                 && Time.time >= proximoDash)
            {
                direcaoDash = movimento != 0
                    ? movimento
                    : direcaoOlhar;

                StartCoroutine(ExecutarDash());
            }
        }

        if (EstaNoChao() && rb.linearVelocity.y <= 0.05f)
            ultimoTempoNoChao = Time.time;

        AtualizarAnimacao();
        ControlarPassos();
    }

    void FixedUpdate()
    {
        if (fazendoDash)
        {
            rb.linearVelocity = new Vector2(
                direcaoDash * velocidadeDash,
                0f
            );

            return;
        }

        if (tempoRepulsao > 0f)
        {
            tempoRepulsao -= Time.fixedDeltaTime;

            rb.linearVelocity = new Vector2(
                velocidadeRepulsao,
                rb.linearVelocity.y
            );
        }
        else
        {
            rb.linearVelocity = new Vector2(
                movimento * velocidade,
                rb.linearVelocity.y
            );
        }

        bool pediuPulo =
            Time.time - ultimoPedidoPulo <= tempoBufferPulo;

        bool podePular =
            Time.time - ultimoTempoNoChao <= tempoCoyote;

        if (pediuPulo && podePular && !estaPulando)
        {
            estaPulando = true;

            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                forcaPulo
            );

            ultimoPedidoPulo = -100f;
            ultimoTempoNoChao = -100f;

            if (GerenciadorAudio.Instance != null)
                GerenciadorAudio.Instance.TocarPulo();

            if (GerenciadorAudio.Instance != null)
                GerenciadorAudio.Instance.PararPassos();

            cronometroPassos = 0f;

            if (animator != null)
                animator.SetBool("noChao", false);
        }

        if (estaPulando &&
            EstaNoChao() &&
            rb.linearVelocity.y <= 0.05f)
        {
            estaPulando = false;
            ultimoTempoNoChao = Time.time;
        }
    }

    public void AplicarRepulsao(float direcao, float forca, float duracao)
    {
        velocidadeRepulsao = direcao * forca;
        tempoRepulsao = duracao;
    }

    void AtualizarAnimacao()
    {
        if (animator == null)
            return;

        animator.SetFloat("velocidade", Mathf.Abs(movimento));

        bool noChao = !estaPulando &&
                      !fazendoDash &&
                      EstaNoChao() &&
                      rb.linearVelocity.y <= 0.05f;

        animator.SetBool("noChao", noChao);
    }

    IEnumerator ExecutarDash()
    {
        fazendoDash = true;

        proximoDash = Time.time +
                      duracaoDash +
                      intervaloDash;

        gravidadeOriginal = rb.gravityScale;
        velocidadeYAntesDash = rb.linearVelocity.y;

        rb.gravityScale = 0f;

        if (GerenciadorAudio.Instance != null)
        {
            GerenciadorAudio.Instance.PararPassos();
            GerenciadorAudio.Instance.TocarDash();
        }

        cronometroPassos = 0f;

        if (animator != null)
        {
            animator.ResetTrigger("Dash");
            animator.SetTrigger("Dash");
        }

        if (spriteRenderer != null)
            spriteRenderer.flipX = direcaoDash < 0;

        rb.linearVelocity = new Vector2(
            direcaoDash * velocidadeDash,
            0f
        );

        yield return new WaitForSeconds(duracaoDash);

        fazendoDash = false;
        rb.gravityScale = gravidadeOriginal;

        rb.linearVelocity = new Vector2(
            movimento * velocidade,
            velocidadeYAntesDash
        );
    }

    void ControlarPassos()
    {
        bool andando = Mathf.Abs(movimento) > 0.01f;

        bool noChao = EstaNoChao() &&
                      rb.linearVelocity.y <= 0.01f;

        if (fazendoDash || estaPulando || !andando || !noChao)
        {
            if (GerenciadorAudio.Instance != null)
                GerenciadorAudio.Instance.PararPassos();

            cronometroPassos = 0f;
            return;
        }

        cronometroPassos += Time.deltaTime;

        if (cronometroPassos >= intervaloPassos)
        {
            if (GerenciadorAudio.Instance != null)
                GerenciadorAudio.Instance.TocarPassos();

            cronometroPassos = 0f;
        }
    }

    bool EstaNoChao()
    {
        Bounds limites = colisor.bounds;

        Vector2 posicaoVerificacao = new Vector2(
            limites.center.x,
            limites.min.y - distanciaPes
        );

        Vector2 tamanhoVerificacao = new Vector2(
            limites.size.x * larguraVerificacao,
            alturaVerificacao
        );

        return Physics2D.OverlapBox(
            posicaoVerificacao,
            tamanhoVerificacao,
            0f,
            camadaChao
        ) != null;
    }

    void OnDrawGizmosSelected()
    {
        BoxCollider2D caixa = GetComponent<BoxCollider2D>();

        if (caixa == null)
            return;

        Bounds limites = caixa.bounds;

        Vector2 posicao = new Vector2(
            limites.center.x,
            limites.min.y - distanciaPes
        );

        Vector2 tamanho = new Vector2(
            limites.size.x * larguraVerificacao,
            alturaVerificacao
        );

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(posicao, tamanho);
    }
}
