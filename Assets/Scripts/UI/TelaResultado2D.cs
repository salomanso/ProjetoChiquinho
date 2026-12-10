using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Controla os botões das telas Vitoria, Vitoria_Final e Derrota.
/// </summary>
public class TelaResultado2D : MonoBehaviour
{
    // Bloqueia cliques repetidos durante uma transição.
    private bool _carregandoCena;

    /// <summary>
    /// Botão PRÓXIMA FASE: abre a fase seguinte à que acabou de ser vencida.
    /// </summary>
    public void ProximaFase()
    {
        int proxima = ProgressoJogo2D.FaseAtual + 1;

        if (proxima > ProgressoJogo2D.TotalFases)
        {
            // Segurança: depois da última fase só existe o menu.
            VoltarAoMenu();
            return;
        }

        ProgressoJogo2D.DefinirFaseAtual(proxima);
        CarregarCena(ProgressoJogo2D.NomeCenaFase(proxima));
    }

    /// <summary>
    /// Botão TENTAR NOVAMENTE: repete a fase em que o jogador perdeu.
    /// </summary>
    public void TentarNovamente()
    {
        CarregarCena(ProgressoJogo2D.NomeCenaFase(ProgressoJogo2D.FaseAtual));
    }

    /// <summary>
    /// Reinicia o jogo desde a primeira fase.
    /// </summary>
    public void JogarNovamente()
    {
        ProgressoJogo2D.DefinirFaseAtual(1);
        CarregarCena(ProgressoJogo2D.NomeCenaFase(1));
    }

    /// <summary>
    /// Botão MENU PRINCIPAL.
    /// </summary>
    public void VoltarAoMenu()
    {
        ProgressoJogo2D.DefinirFaseAtual(1);
        CarregarCena(ProgressoJogo2D.CenaMenu);
    }

    /// <summary>
    /// Verifica e carrega uma cena pelo nome.
    /// </summary>
    private void CarregarCena(string nomeCena)
    {
        if (_carregandoCena)
        {
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(nomeCena))
        {
            Debug.LogError(
                "TelaResultado2D: a cena '" + nomeCena
                + "' não foi encontrada. Confira o nome e o Build Profile."
            );

            return;
        }

        _carregandoCena = true;
        SceneManager.LoadScene(nomeCena, LoadSceneMode.Single);
    }
}
