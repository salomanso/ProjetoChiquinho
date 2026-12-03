
using UnityEngine;

public class Flutuar : MonoBehaviour
{
    [Header("Configuracao da flutuacao")]
    public float amplitude = 0.25f;
    public float velocidade = 2f;

    private Vector3 posicaoInicial;

    void Start()
    {
        posicaoInicial = transform.position;
    }

    void Update()
    {
        float movimento = Mathf.Sin(
            Time.time * velocidade
        ) * amplitude;

        transform.position = new Vector3(
            posicaoInicial.x,
            posicaoInicial.y + movimento,
            posicaoInicial.z
        );
    }
}
