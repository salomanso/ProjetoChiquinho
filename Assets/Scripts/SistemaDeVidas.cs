
using System.Collections;
using UnityEngine;

public class SistemaDeVidas : MonoBehaviour
{
    [Header("Configuração")]
    public int vidasMaximas = 3;

    private int vidasAtuais;

    [Header("Respawn")]
    public float tempoRespawn = 1f;

    public Vector2 distanciaRespawn = new Vector2(0f, 1.5f);

    private bool processandoMorte = false;

    private Rigidbody2D rb;
    private BoxCollider2D colisor;
    private PlayerMovement movimento;
    private AtaqueDoPlayer ataque;

    void Start()
    {
        vidasAtuais = vidasMaximas;

        rb = GetComponent<Rigidbody2D>();
        colisor = GetComponent<BoxCollider2D>();
        movimento = GetComponent<PlayerMovement>();
        ataque = GetComponent<AtaqueDoPlayer>();

        Debug.Log("Vidas iniciais: " + vidasAtuais);
    }

    public void ReceberDano()
    {
        if (processandoMorte)
            return;

        StartCoroutine(PerderVida());
    }

    IEnumerator PerderVida()
    {
        processandoMorte = true;

        // Guarda a posição onde o jogador morreu.
        Vector3 posicaoMorte = transform.position;

        // Remove uma vida.
        vidasAtuais--;

        Debug.Log("Vidas restantes: " + vidasAtuais);

        // Para o personagem.
        if (movimento != null)
            movimento.enabled = false;

        if (ataque != null)
            ataque.enabled = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        if (colisor != null)
            colisor.enabled = false;

        // Verifica se acabaram as vidas.
        if (vidasAtuais <= 0)
        {
            GameOver();
            yield break;
        }

        Debug.Log("Respawn em andamento...");

        // Aguarda antes de reaparecer.
        yield return new WaitForSeconds(tempoRespawn);

        // Reaparece próximo de onde morreu.
        transform.position = posicaoMorte +
            new Vector3(
                distanciaRespawn.x,
                distanciaRespawn.y,
                0f
            );

        // Reativa a física e o colisor.
        if (rb != null)
            rb.simulated = true;

        if (colisor != null)
            colisor.enabled = true;

        // Devolve o controle ao jogador.
        if (movimento != null)
            movimento.enabled = true;

        if (ataque != null)
            ataque.enabled = true;

        Debug.Log("Jogador renasceu! Vidas: " + vidasAtuais);

        processandoMorte = false;
    }

    void GameOver()
    {
        Debug.Log("GAME OVER!");

        // O jogador não poderá mais se movimentar.
        // Posteriormente adicionaremos a tela de Game Over.
    }

    public int ConsultarVidas()
    {
        return vidasAtuais;
    }
}
