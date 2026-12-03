
using UnityEngine;

public class SerraMovimento : MonoBehaviour
{
    [Header("Pontos de movimento")]
    public Transform pontoA;
    public Transform pontoB;

    [Header("Movimento")]
    public float velocidade = 2f;

    [Header("Animacao")]
    public Sprite[] frames;
    public float framesPorSegundo = 10f;

    private Transform destino;
    private float alturaInicial;

    private SpriteRenderer spriteRenderer;
    private int frameAtual = 0;
    private float contadorAnimacao = 0f;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (pontoA == null || pontoB == null)
        {
            Debug.LogError("Configure os pontos A e B da serra!", this);
            enabled = false;
            return;
        }

        // Guarda a altura original
        alturaInicial = transform.position.y;

        // Comeca no ponto A, sem alterar a altura
        transform.position = new Vector3(
            pontoA.position.x,
            alturaInicial,
            transform.position.z
        );

        destino = pontoB;

        // Comeca a animacao
        if (frames != null && frames.Length > 0 && spriteRenderer != null)
        {
            spriteRenderer.sprite = frames[0];
        }
    }

    void Update()
    {
        MoverSerra();
        AnimarSerra();
    }

    void MoverSerra()
    {
        Vector3 posicaoAtual = transform.position;

        float novoX = Mathf.MoveTowards(
            posicaoAtual.x,
            destino.position.x,
            velocidade * Time.deltaTime
        );

        // Mantem a altura sempre igual
        transform.position = new Vector3(
            novoX,
            alturaInicial,
            posicaoAtual.z
        );

        // Inverte a direcao ao chegar no destino
        if (Mathf.Abs(novoX - destino.position.x) < 0.05f)
        {
            destino = destino == pontoA ? pontoB : pontoA;
        }
    }

    void AnimarSerra()
    {
        if (frames == null || frames.Length == 0 || spriteRenderer == null)
            return;

        contadorAnimacao += Time.deltaTime;

        float intervalo = 1f / Mathf.Max(1f, framesPorSegundo);

        if (contadorAnimacao >= intervalo)
        {
            contadorAnimacao -= intervalo;

            frameAtual++;

            if (frameAtual >= frames.Length)
                frameAtual = 0;

            spriteRenderer.sprite = frames[frameAtual];
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            SistemaDeVidas vidas =
                other.GetComponent<SistemaDeVidas>();

            if (vidas == null)
                vidas = other.GetComponentInParent<SistemaDeVidas>();

            if (vidas != null)
            {
                vidas.ReceberDano();
            }
        }
    }
}
