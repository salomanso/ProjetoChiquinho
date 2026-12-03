using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Controla reinício, progressão, vitória e derrota.
///
/// O objetivo final continua chamando VencerFase().
/// Inimigos e zonas de morte continuam chamando DerrotarJogador().
/// </summary>
public class GerenciadorJogo2D : MonoBehaviour
{
    /// <summary>
    /// Referência global para a única instância ativa na cena.
    /// </summary>
    public static GerenciadorJogo2D Instancia { get; private set; }

    [Header("Fluxo entre cenas")]

    [SerializeField]
    [Tooltip("Cena carregada ao concluir esta fase. Deixe vazio na última fase para abrir a tela de vitória.")]
    private string proximaCena;

    [SerializeField]
    [Tooltip("Cena aberta quando a última fase é concluída.")]
    private string cenaVitoria = "Vitoria";

    [SerializeField]
    [Tooltip("Cena aberta quando o jogador é derrotado.")]
    private string cenaDerrota = "Derrota";

    // Impede que vitória e derrota sejam processadas mais de uma vez.
    private bool _faseFinalizada;

    // Impede duas solicitações de carregamento no mesmo momento.
    private bool _carregandoCena;

    /// <summary>
    /// Mantém apenas um gerenciador ativo na cena.
    /// </summary>
    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
    }

    /// <summary>
    /// Escuta a ação Reiniciar do Input System.
    /// </summary>
    private void OnEnable()
    {
        InputHandlerPlataforma2D.OnReiniciar += ReiniciarFase;
    }

    /// <summary>
    /// Remove a inscrição quando o componente é desativado.
    /// </summary>
    private void OnDisable()
    {
        InputHandlerPlataforma2D.OnReiniciar -= ReiniciarFase;
    }

    /// <summary>
    /// Recarrega a cena que está ativa no momento.
    /// </summary>
    public void ReiniciarFase()
    {
        string cenaAtual = SceneManager.GetActiveScene().name;
        CarregarCena(cenaAtual);
    }

    /// <summary>
    /// Abre a cena de derrota, se a fase ainda não terminou.
    /// </summary>
    public void DerrotarJogador()
    {
        if (_faseFinalizada)
        {
            return;
        }

        if (CarregarCena(cenaDerrota))
        {
            _faseFinalizada = true;
        }
    }

    /// <summary>
    /// Abre a próxima fase. Se Proxima Cena estiver vazia,
    /// abre a cena de vitória.
    /// </summary>
    public void VencerFase()
    {
        if (_faseFinalizada)
        {
            return;
        }

        string destino = string.IsNullOrWhiteSpace(proximaCena)
            ? cenaVitoria
            : proximaCena;

        if (CarregarCena(destino))
        {
            _faseFinalizada = true;
        }
    }

    /// <summary>
    /// Valida e solicita o carregamento de uma cena pelo nome.
    /// </summary>
    /// <param name="nomeCena">Nome sem a extensão .unity.</param>
    /// <returns>True quando a solicitação de carregamento foi aceita.</returns>
    private bool CarregarCena(string nomeCena)
    {
        if (_carregandoCena)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(nomeCena))
        {
            Debug.LogError("GerenciadorJogo2D: o nome da cena está vazio.");
            return false;
        }

        if (!Application.CanStreamedLevelBeLoaded(nomeCena))
        {
            Debug.LogError(
                "GerenciadorJogo2D: a cena '" + nomeCena
                + "' não foi encontrada. Confira o nome e o Build Profile."
            );

            return false;
        }

        _carregandoCena = true;

        // Single substitui a cena atual pela nova cena.
        SceneManager.LoadScene(nomeCena, LoadSceneMode.Single);

        return true;
    }
}
