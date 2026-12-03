
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Alvo")]
    public Transform jogador;

    [Header("Configuracao")]
    public float suavidade = 5f;
    public Vector3 deslocamento = new Vector3(0f, 1f, -10f);

    void LateUpdate()
    {
        if (jogador == null)
            return;

        Vector3 posicaoDesejada =
            jogador.position + deslocamento;

        transform.position = Vector3.Lerp(
            transform.position,
            posicaoDesejada,
            suavidade * Time.deltaTime
        );
    }
}
