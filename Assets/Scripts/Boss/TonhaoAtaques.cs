
using UnityEngine;
using System.Collections;

public class TonhaoAtaques : MonoBehaviour
{
    [Header("Referência")]
    public Transform jogador;

    [Header("Corrida / Caminhada")]
    public float velocidadeCorrida = 2.5f;
    public float duracaoCorrida = 1.5f;

    [Header("Barrigada")]
    public float velocidadeBarrigada = 16f;
    public float duracaoBarrigada = 0.35f;
    public float tempoPreparacaoBarrigada = 0.8f;

    [Header("Intervalos")]
    public float tempoEntreAtaques = 1.5f;
    public float tempoEntreCorridaEBarrigada = 0.5f;

    [Header("Passos do Tonhão")]
    public float intervaloPassosTonhao = 0.45f;

    [Header("Área da barrigada")]
    public TonhaoBarrigada areaBarrigada;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    private bool batalhaAtiva;
    private bool atacando;

    private float direcao;
    private float cronometroPassos;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();
    }

    public void IniciarAtaques()
    {
        if (batalhaAtiva) return;

        if (jogador == null)
        {
            Debug.LogError("Configure o jogador no TonhaoAtaques!");
            return;
        }

        batalhaAtiva = true;

        StartCoroutine(CicloDeAtaques());
    }

    private IEnumerator CicloDeAtaques()
    {
        while (batalhaAtiva)
        {
            yield return new WaitForSeconds(tempoEntreAtaques);

            yield return StartCoroutine(ExecutarCorrida());

            yield return new WaitForSeconds(tempoEntreCorridaEBarrigada);

            yield return StartCoroutine(ExecutarBarrigada());
        }
    }

    private void DefinirDirecao()
    {
        direcao = jogador.position.x >= transform.position.x ? 1f : -1f;

        if (spriteRenderer != null)
            spriteRenderer.flipX = direcao < 0;
    }

    private IEnumerator ExecutarCorrida()
    {
        atacando = true;
        cronometroPassos = 0f;

        Debug.Log("Tonhão está andando!");

        DefinirDirecao();

        if (animator != null)
            animator.SetBool("Correndo", true);

        float tempo = 0f;

        while (tempo < duracaoCorrida)
        {
            rb.linearVelocity = new Vector2(
                direcao * velocidadeCorrida,
                rb.linearVelocity.y
            );

            cronometroPassos += Time.deltaTime;

            if (cronometroPassos >= intervaloPassosTonhao)
            {
                if (GerenciadorAudio.Instance != null)
                    GerenciadorAudio.Instance.TocarPassosTonhao();

                cronometroPassos = 0f;
            }

            tempo += Time.deltaTime;
            yield return null;
        }

        PararMovimento();

        // Para o som dos passos ao terminar a corrida
        if (GerenciadorAudio.Instance != null)
            GerenciadorAudio.Instance.PararPassosTonhao();

        if (animator != null)
            animator.SetBool("Correndo", false);

        atacando = false;
    }

    private IEnumerator ExecutarBarrigada()
    {
        atacando = true;

        // Garante que os passos parem antes da preparação
        if (GerenciadorAudio.Instance != null)
            GerenciadorAudio.Instance.PararPassosTonhao();

        Debug.Log("Tonhão está preparando a barrigada!");

        PararMovimento();

        if (animator != null)
            animator.SetBool("Correndo", false);

        yield return new WaitForSeconds(tempoPreparacaoBarrigada);

        DefinirDirecao();

        Debug.Log("TONHÃO DEU UMA BARRIGADA!");

        if (animator != null)
            animator.SetTrigger("Barrigada");

        // Som da barrigada
        if (GerenciadorAudio.Instance != null)
            GerenciadorAudio.Instance.TocarBarrigada();

        if (areaBarrigada != null)
            areaBarrigada.AtivarAtaque();

        float tempo = 0f;

        while (tempo < duracaoBarrigada)
        {
            rb.linearVelocity = new Vector2(
                direcao * velocidadeBarrigada,
                rb.linearVelocity.y
            );

            tempo += Time.deltaTime;
            yield return null;
        }

        PararMovimento();

        if (areaBarrigada != null)
            areaBarrigada.DesativarAtaque();

        atacando = false;
    }

    private void PararMovimento()
    {
        rb.linearVelocity = new Vector2(
            0f,
            rb.linearVelocity.y
        );
    }

    private void OnDisable()
    {
        batalhaAtiva = false;

        if (GerenciadorAudio.Instance != null)
            GerenciadorAudio.Instance.PararPassosTonhao();

        if (areaBarrigada != null)
            areaBarrigada.DesativarAtaque();

        if (rb != null)
            PararMovimento();
    }
}
