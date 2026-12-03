using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Controla os botões das telas de vitória e derrota.
/// </summary>
public class TelaResultado2D : MonoBehaviour
{
    [Header("Cenas")]

    [SerializeField]
    [Tooltip("Fase carregada pelos botões Jogar novamente ou Tentar novamente.")]
    private string primeiraFase = "TITULO DA FASE";

    [SerializeField]
    [Tooltip("Cena carregada pelo botão Voltar ao menu.")]
    private string cenaMenu = "Menu_Principal";

    // Bloqueia cliques repetidos durante uma transição.
    private bool _carregandoCena;

    /// <summary>
    /// Reinicia o jogo desde a primeira fase.
    /// </summary>
    public void JogarNovamente()
    {
        CarregarCena(primeiraFase);
    }

    /// <summary>
    /// Retorna ao menu principal.
    /// </summary>
    public void VoltarAoMenu()
    {
        CarregarCena(cenaMenu);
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

        if (string.IsNullOrWhiteSpace(nomeCena))
        {
            Debug.LogError("TelaResultado2D: o nome da cena está vazio.");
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
