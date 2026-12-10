
using UnityEngine;
using System.Collections;

public class TonhaoBoss : MonoBehaviour
{
    [Header("Detecção do jogador")]
    public Transform jogador;
    public float alcanceDeteccao = 10f;

    [Header("Referências")]
    public TonhaoAudio audioBoss;
    public TonhaoAtaques ataques;

    private bool batalhaIniciada = false;

    private void Update()
    {
        if (batalhaIniciada) return;

        if (jogador == null) return;

        float distancia = Vector2.Distance(
            transform.position,
            jogador.position
        );

        if (distancia <= alcanceDeteccao)
        {
            IniciarBatalha();
        }
    }

    private void IniciarBatalha()
    {
        batalhaIniciada = true;

        Debug.Log("A BATALHA CONTRA TONHÃO COMEÇOU!");

        // Inicia a música do Boss
        if (audioBoss != null)
        {
            Debug.Log("Chamando música do Tonhão!");
            audioBoss.IniciarMusicaBoss();
        }
        else
        {
            Debug.LogError("TonhaoAudio não está configurado no Inspector!");
        }

        // Inicia os ataques
        if (ataques != null)
        {
            ataques.IniciarAtaques();
        }
        else
        {
            Debug.LogError("TonhaoAtaques não está configurado no Inspector!");
        }
    }
}
