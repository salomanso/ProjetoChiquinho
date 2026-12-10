using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Controla reinício, progressão, vitória e derrota de uma fase.
///
/// Coloque este componente em um objeto de cada fase (TITULO_DA_FASE_1 a _4).
/// O objetivo final continua chamando VencerFase().
/// Inimigos e zonas de morte continuam chamando DerrotarJogador().
///
/// Fluxo ao vencer:
///   fases 1 a 3 -> cena Vitoria (botão PRÓXIMA FASE)
///   fase 4      -> cena Vitoria_Final (somente o botão MENU PRINCIPAL)
/// </summary>
public class GerenciadorJogo2D : MonoBehaviour
{
    /// <summary>
    /// Referência global para a única instância ativa na cena.
    /// </summary>
    public static GerenciadorJogo2D Instancia { get; private set; }

    // Impede que vitória e derrota sejam processadas mais de uma vez.
    private bool _faseFinalizada;

    // Impede duas solicitações de carregamento no mesmo momento.
    private bool _carregandoCena;

    /// <summary>
    /// Mantém apenas um gerenciador ativo na cena e descobre
    /// o número da fase pelo nome da cena (TITULO_DA_FASE_N).
    /// </summary>
    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        ProgressoJogo2D.AtualizarPelaCena(SceneManager.GetActiveScene().name);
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

        if (CarregarCena(ProgressoJogo2D.CenaDerrota))
        {
            _faseFinalizada = true;
        }
    }

    /// <summary>
    /// Abre a tela de vitória. Na última fase abre a Vitoria_Final.
    /// </summary>
    public void VencerFase()
    {
        if (_faseFinalizada)
        {
            return;
        }

        string destino = ProgressoJogo2D.EhUltimaFase
            ? ProgressoJogo2D.CenaVitoriaFinal
            : ProgressoJogo2D.CenaVitoria;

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
