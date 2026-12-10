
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

    [Header("Ataque Dash")]
    public float tempoPreparacao = 0.5f;
    public float velocidadeDash = 12.2f;
    public float duracaoDash = 0.3f;
    public float intervaloEntreDash = 3f;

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

    private bool esperando;
    private bool morto = false;

    private bool preparandoDash;
    private bool executandoDash;
    private bool aguardandoProximoDash;

    private float direcaoDash;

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

        if (aguardandoProximoDash)
        {
            if (distancia > alcanceDeteccao)
            {
                aguardandoProximoDash = false;
                EscolherDestino();
                return;
            }

            PerseguirJogador();
            return;
        }

        if (distancia <= alcanceDeteccao &&
            !preparandoDash &&
            !executandoDash &&
            !esperando)
        {
            StartCoroutine(CicloDeAtaque());
            return;
        }

        if (distancia > alcanceDeteccao &&
            !preparandoDash &&
            !executandoDash &&
            !esperando)
        {
            if (Mathf.Abs(transform.position.x - destinoX) < 0.1f)
            {
                StartCoroutine(AguardarEEscolherDestino());
            }
        }
    }

    IEnumerator CicloDeAtaque()
    {
        while (!morto && jogador != null)
        {
            float distancia = Vector2.Distance(
                transform.position,
                jogador.position
            );

            if (distancia > alcanceDeteccao)
                break;

            preparandoDash = true;

            rb.linearVelocity = new Vector2(
                0f,
                rb.linearVelocity.y
            );

            float diferencaX =
                jogador.position.x - transform.position.x;

            direcaoDash = Mathf.Sign(diferencaX);

            if (direcaoDash == 0)
                direcaoDash = spriteRenderer.flipX ? -1f : 1f;

            spriteRenderer.flipX = direcaoDash < 0;

            yield return new WaitForSeconds(tempoPreparacao);

            if (morto || jogador == null)
                yield break;

            distancia = Vector2.Distance(
                transform.position,
                jogador.position
            );

            if (distancia > alcanceDeteccao)
                break;

            preparandoDash = false;
            executandoDash = true;

            rb.linearVelocity = new Vector2(
                direcaoDash * velocidadeDash,
                rb.linearVelocity.y
            );

            yield return new WaitForSeconds(duracaoDash);

            if (morto)
                yield break;

            executandoDash = false;

            rb.linearVelocity = new Vector2(
                0f,
                rb.linearVelocity.y
            );

            aguardandoProximoDash = true;

            yield return new WaitForSeconds(intervaloEntreDash);

            if (jogador == null)
                break;

            distancia = Vector2.Distance(
                transform.position,
                jogador.position
            );

            if (distancia > alcanceDeteccao)
            {
                aguardandoProximoDash = false;
                break;
            }

            aguardandoProximoDash = false;
        }

        preparandoDash = false;
        executandoDash = false;
        aguardandoProximoDash = false;

        if (!morto)
            EscolherDestino();
    }

    void PerseguirJogador()
    {
        if (jogador == null)
            return;

        float diferencaX =
            jogador.position.x - transform.position.x;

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

    void Movimentar()
    {
        if (preparandoDash)
        {
            rb.linearVelocity = new Vector2(
                0f,
                rb.linearVelocity.y
            );

            return;
        }

        if (executandoDash)
            return;

        if (aguardandoProximoDash)
            return;

        if (!esperando)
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

        bool estaAndando =
            Mathf.Abs(rb.linearVelocity.x) > 0.1f;

        if (!estaAndando)
        {
            frameAtual = 0;
            temporizadorAnimacao = 0f;
            spriteRenderer.sprite = frames[0];
            return;
        }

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

        Collider2D colisorPlayer = collision.collider;
        Collider2D colisorInimigo = GetComponent<Collider2D>();

        if (rbPlayer == null ||
            colisorPlayer == null ||
            colisorInimigo == null)
            return;

        bool pisouNaCabeca =
            colisorPlayer.bounds.min.y >
            colisorInimigo.bounds.center.y;

        if (pisouNaCabeca && rbPlayer.linearVelocity.y <= 0.1f)
        {
            DerrotarInimigo(rbPlayer);
            return;
        }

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

        StopAllCoroutines();

        rb.linearVelocity = Vector2.zero;

        // SOM DO PISÃO
        if (GerenciadorAudio.Instance != null)
            GerenciadorAudio.Instance.TocarPisaoInimigo();

        rbPlayer.linearVelocity = new Vector2(
            rbPlayer.linearVelocity.x,
            forcaPuloAoDerrotar
        );

        Destroy(gameObject);
    }

    private void OnDisable()
    {
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }
}
