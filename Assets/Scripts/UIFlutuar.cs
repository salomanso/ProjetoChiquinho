
using UnityEngine;

public class UIFlutuar : MonoBehaviour
{
    public float altura = 8f;
    public float velocidade = 2f;

    private RectTransform rectTransform;
    private Vector2 posicaoInicial;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        posicaoInicial = rectTransform.anchoredPosition;
    }

    void Update()
    {
        float deslocamento =
            Mathf.Sin(Time.unscaledTime * velocidade) * altura;

        rectTransform.anchoredPosition =
            posicaoInicial + Vector2.up * deslocamento;
    }
}
