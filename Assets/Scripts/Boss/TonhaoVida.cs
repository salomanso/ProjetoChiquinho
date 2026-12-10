
using UnityEngine;
using UnityEngine.SceneManagement;

public class TonhaoVida : MonoBehaviour
{
    [Header("Vida do Boss")]
    public int vidaMaxima = 10;
    public int vidaAtual = 10;

    [Header("Repulsão do pisão")]
    public float forcaPulo = 10f;
    public float forcaRepulsaoLateral = 8f;
    public float duracaoRepulsao = 0.25f;

    private bool morto = false;

    public bool EstaMorto => morto;

    private void Start()
    {
        vidaAtual = vidaMaxima;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (morto) return;

        if (!collision.gameObject.CompareTag("Player"))
            return;

        Rigidbody2D rbPlayer =
            collision.gameObject.GetComponent<Rigidbody2D>();

        Collider2D colisorPlayer = collision.collider;
        Collider2D colisorBoss = GetComponent<Collider2D>();

        if (rbPlayer == null || colisorPlayer == null || colisorBoss == null)
            return;

        bool pisouNaCabeca =
            colisorPlayer.bounds.min.y >
            colisorBoss.bounds.center.y;

        bool jogadorCaindo =
            rbPlayer.linearVelocity.y <= 0.1f;

        if (pisouNaCabeca && jogadorCaindo)
        {
            ReceberPisao();

            float direcao =
                collision.transform.position.x >= transform.position.x
                ? 1f
                : -1f;

            rbPlayer.linearVelocity = new Vector2(
                rbPlayer.linearVelocity.x,
                forcaPulo
            );

            PlayerMovement movimento =
                collision.gameObject.GetComponent<PlayerMovement>();

            if (movimento == null)
                movimento = collision.gameObject.GetComponentInParent<PlayerMovement>();

            if (movimento != null)
            {
                movimento.AplicarRepulsao(
                    direcao,
                    forcaRepulsaoLateral,
                    duracaoRepulsao
                );
            }

            Debug.Log("JOGADOR REPULSADO!");
        }
    }

    public void ReceberPisao()
    {
        if (morto) return;

        vidaAtual--;

        Debug.Log("Tonhão recebeu um pisão! Vida: " + vidaAtual);

        // Som de pisão no Boss
        if (GerenciadorAudio.Instance != null)
            GerenciadorAudio.Instance.TocarPisaoInimigo();

        if (vidaAtual <= 0)
            Morrer();
    }

    private void Morrer()
    {
        morto = true;

        Debug.Log("TONHÃO DERROTADO! VOCÊ VENCEU!");

        SceneManager.LoadScene("Vitoria_Final");
    }
}
