
using UnityEngine;
using UnityEngine.SceneManagement;

public class TrocarFase : MonoBehaviour
{
    [Header("Próxima fase")]
    public string nomeProximaFase;

    [Header("Requisito")]
    public int quantidadeNecessaria = 1;

    private bool carregando = false;

    private GerenciadorColeta gerenciador;

    private void Start()
    {
        gerenciador = FindFirstObjectByType<GerenciadorColeta>();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (carregando || !other.CompareTag("Player"))
            return;

        // Verifica se existe um gerenciador de coleta.
        if (gerenciador == null)
        {
            Debug.LogError("GerenciadorColeta não encontrado na fase!");
            return;
        }

        // Verifica se o jogador coletou os itens necessários.
        if (gerenciador.totalItens < quantidadeNecessaria)
        {
            return;
        }

        // Confere o nome da próxima fase.
        if (string.IsNullOrWhiteSpace(nomeProximaFase))
        {
            Debug.LogError("Defina o nome da próxima cena!", this);
            return;
        }

        // Libera a passagem.
        carregando = true;

        SceneManager.LoadScene(nomeProximaFase);
    }
}
