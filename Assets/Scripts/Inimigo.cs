
using UnityEngine;
using System.Collections;

public class Inimigo : MonoBehaviour
{
    [Header("Movimentacao")]
    public float velocidade = 2f;
    public float distanciaPatrulha = 3f;
    public float tempoEspera = 1.5f;

    [Header("Perseguicao")]
    public float alcanceDeteccao = 5f;

    [Header("Ataque por contato")]
    public float intervaloDano = 1.5f;

    [Header("Animacao")]
    public Sprite[] frames;
    public float velocidadeAnimacao = 0.15f;

    [Header("Pulo ao derrotar")]
    public float forcaPuloAoDerrotar = 7f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Transform jogador;

    private Vector2 pontoInicial;
    private float destinoX;

    private float proximoDano;
    private float temporizadorAnimacao;

    private int frameAtual;

    private bool perseguindo;
    private bool esperando;
    private bool morto = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (rb == null || spriteRenderer == null)
        {
            Debug.LogError(
                "O inimigo precisa de Rigidbody2D e SpriteRenderer!",
                this
            );

            enabled = false;
            return;
        }

        pontoInicial = rb.position;

        EscolherDestino();

        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player != null)
            jogador = player.transform;
        else
            Debug.LogWarning("Jogador com Tag Player nao encontrado!");
    }

    void Update()
    {
        if (morto)
            return;

        AtualizarComportamento();
        AtualizarAnimacao();
    }

    void FixedUpdate()
    {
        if (morto)
            return;

        Movimentar();
    }

    void AtualizarComportamento()
    {
        if (jogador == null)
            return;

        float distancia = Vector2.Distance(
            transform.position,
            jogador.position
        );

        perseguindo = distancia <= alcanceDeteccao;

        if (!perseguindo && !esperando)
        {
            if (Mathf.Abs(transform.position.x - destinoX) < 0.1f)
            {
                StartCoroutine(AguardarEEscolherDestino());
            }
        }
    }

    void Movimentar()
    {
        if (perseguindo && jogador != null)
        {
            float diferencaX =
                jogador.position.x - transform.position.x;

            float direcao = Mathf.Sign(diferencaX);

            if (Mathf.Abs(diferencaX) > 0.1f)
            {
                rb.linearVelocity = new Vector2(
                    direcao * velocidade,
                    rb.linearVelocity.y
                );

                spriteRenderer.flipX = direcao < 0;
            }
            else
            {
                rb.linearVelocity = new Vector2(
                    0f,
                    rb.linearVelocity.y
                );
            }
        }
        else if (!esperando)
        {
            float diferencaX =
                destinoX - transform.position.x;

            if (Mathf.Abs(diferencaX) > 0.1f)
            {
                float direcao = Mathf.Sign(diferencaX);

                rb.linearVelocity = new Vector2(
                    direcao * velocidade,
                    rb.linearVelocity.y
                );

                spriteRenderer.flipX = direcao < 0;
            }
            else
            {
                rb.linearVelocity = new Vector2(
                    0f,
                    rb.linearVelocity.y
                );
            }
        }
        else
        {
            rb.linearVelocity = new Vector2(
                0f,
                rb.linearVelocity.y
            );
        }
    }

    void EscolherDestino()
    {
        destinoX = pontoInicial.x + Random.Range(
            -distanciaPatrulha,
            distanciaPatrulha
        );
    }

    IEnumerator AguardarEEscolherDestino()
    {
        esperando = true;

        yield return new WaitForSeconds(tempoEspera);

        if (!morto)
            EscolherDestino();

        esperando = false;
    }

    void AtualizarAnimacao()
    {
        if (frames == null || frames.Length == 0)
            return;

        // Verifica se o inimigo esta andando.
        bool estaAndando = Mathf.Abs(rb.linearVelocity.x) > 0.1f;

        // Se estiver parado, mostra o primeiro frame.
        if (!estaAndando)
        {
            frameAtual = 0;
            temporizadorAnimacao = 0f;
            spriteRenderer.sprite = frames[0];
            return;
        }

        // Se estiver andando, reproduz a animacao.
        temporizadorAnimacao += Time.deltaTime;

        if (temporizadorAnimacao >= velocidadeAnimacao)
        {
            temporizadorAnimacao = 0f;

            frameAtual++;

            if (frameAtual >= frames.Length)
                frameAtual = 0;

            spriteRenderer.sprite = frames[frameAtual];
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (morto)
            return;

        if (!collision.gameObject.CompareTag("Player"))
            return;

        Rigidbody2D rbPlayer =
            collision.gameObject.GetComponent<Rigidbody2D>();

        Collider2D colisorPlayer =
            collision.collider;

        Collider2D colisorInimigo =
            GetComponent<Collider2D>();

        if (rbPlayer == null ||
            colisorPlayer == null ||
            colisorInimigo == null)
            return;

        // Verifica se o jogador esta acima da cabeca do inimigo.
        bool pisouNaCabeca =
            colisorPlayer.bounds.min.y >
            colisorInimigo.bounds.center.y;

        // Se estiver caindo sobre o inimigo, derrota-o.
        if (pisouNaCabeca && rbPlayer.linearVelocity.y <= 0.1f)
        {
            DerrotarInimigo(rbPlayer);
            return;
        }

        // Contato lateral: jogador recebe dano.
        if (Time.time < proximoDano)
            return;

        SistemaDeVidas vidas =
            collision.gameObject.GetComponent<SistemaDeVidas>();

        if (vidas != null)
        {
            vidas.ReceberDano();

            proximoDano = Time.time + intervaloDano;
        }
    }

    void DerrotarInimigo(Rigidbody2D rbPlayer)
    {
        if (morto)
            return;

        morto = true;

        // Para a movimentacao do inimigo.
        rb.linearVelocity = Vector2.zero;

        // Impulsiona o jogador para cima.
        rbPlayer.linearVelocity = new Vector2(
            rbPlayer.linearVelocity.x,
            forcaPuloAoDerrotar
        );

        // Remove o inimigo.
        Destroy(gameObject);
    }

    private void OnDisable()
    {
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }
}
