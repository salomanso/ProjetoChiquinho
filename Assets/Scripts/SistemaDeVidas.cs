
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SistemaDeVidas : MonoBehaviour
{
    [Header("Configuração das Vidas")]
    public int vidasMaximas = 3;
    private int vidasAtuais;

    [Header("HUD de Corações")]
    public GameObject[] coracoes;

    [Header("Respawn")]
    public float tempoRespawn = 1f;
    public Vector2 distanciaRespawn = new Vector2(0f, 1.5f);

    [Header("Game Over")]
    public GameObject painelGameOver;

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

        if (painelGameOver != null)
            painelGameOver.SetActive(false);

        AtualizarHUD();
    }

    public void ReceberDano()
    {
        if (processandoMorte) return;

        StartCoroutine(PerderVida());
    }

    IEnumerator PerderVida()
    {
        processandoMorte = true;

        Vector3 posicaoMorte = transform.position;

        vidasAtuais--;

        Debug.Log("Vidas restantes: " + vidasAtuais);

        // SOM DE DANO
        if (GerenciadorAudio.Instance != null)
            GerenciadorAudio.Instance.TocarDano();

        AtualizarHUD();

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

        if (vidasAtuais <= 0)
        {
            GameOver();
            yield break;
        }

        yield return new WaitForSeconds(tempoRespawn);

        transform.position = posicaoMorte +
            new Vector3(distanciaRespawn.x, distanciaRespawn.y, 0f);

        if (rb != null)
            rb.simulated = true;

        if (colisor != null)
            colisor.enabled = true;

        if (movimento != null)
            movimento.enabled = true;

        if (ataque != null)
            ataque.enabled = true;

        processandoMorte = false;
    }

    void AtualizarHUD()
    {
        if (coracoes == null) return;

        for (int i = 0; i < coracoes.Length; i++)
        {
            if (coracoes[i] != null)
                coracoes[i].SetActive(i < vidasAtuais);
        }
    }

    void GameOver()
    {
        Debug.Log("GAME OVER!");

        if (painelGameOver != null)
            painelGameOver.SetActive(true);

        Time.timeScale = 0f;
    }

    public void ReiniciarFase()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public int ConsultarVidas()
    {
        return vidasAtuais;
    }
}
