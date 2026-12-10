
using UnityEngine;

public class TonhaoAudio : MonoBehaviour
{
    private bool musicaIniciada = false;

    public void IniciarMusicaBoss()
    {
        if (musicaIniciada) return;

        musicaIniciada = true;

        if (GerenciadorAudio.Instance == null)
        {
            Debug.LogWarning("GerenciadorAudio não encontrado!");
            return;
        }

        GerenciadorAudio.Instance.TocarMusicaBoss();

        Debug.Log("Música do Boss iniciada!");
    }
}
