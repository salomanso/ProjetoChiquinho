
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicaPorFase : MonoBehaviour
{
    private void OnEnable()
    {
        SceneManager.sceneLoaded += AoCarregarCena;
    }

    private void Start()
    {
        TocarMusicaDaCena(
            SceneManager.GetActiveScene().name
        );
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= AoCarregarCena;
    }

    private void AoCarregarCena(Scene cena, LoadSceneMode modo)
    {
        TocarMusicaDaCena(cena.name);
    }

    private void TocarMusicaDaCena(string nomeCena)
    {
        if (GerenciadorAudio.Instance == null)
        {
            Debug.LogWarning("GerenciadorAudio não encontrado!");
            return;
        }

        switch (nomeCena)
        {
            case "Fase1_tileMap":
                GerenciadorAudio.Instance.TocarMusicaFase1();
                Debug.Log("Música da Fase 1 iniciada!");
                break;

            case "Fase2_tileMap":
                GerenciadorAudio.Instance.TocarMusicaFase2();
                Debug.Log("Música da Fase 2 iniciada!");
                break;

            case "Fase3_tileMap":
                GerenciadorAudio.Instance.TocarMusicaFase3();
                Debug.Log("Música da Fase 3 iniciada!");
                break;
        }
    }
}
