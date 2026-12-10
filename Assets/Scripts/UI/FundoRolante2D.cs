using UnityEngine;

/// <summary>
/// Faz o fundo (imagem em modo Tiled) deslizar em loop sem emendas.
/// O movimento é "travado" em passos de pixel para manter o visual pixelado.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class FundoRolante2D : MonoBehaviour
{
    [Tooltip("Velocidade do deslize em unidades do Canvas por segundo.")]
    [SerializeField] private Vector2 velocidade = new Vector2(24f, 12f);

    [Tooltip("Tamanho de uma repetição do sprite de fundo (largura e altura).")]
    [SerializeField] private Vector2 tamanhoTile = new Vector2(1920f, 1080f);

    [Tooltip("O movimento anda em múltiplos deste valor (4 = um pixel da arte).")]
    [SerializeField] private float passoPixel = 4f;

    private RectTransform _rect;
    private Vector2 _origem;

    private void Awake()
    {
        _rect = (RectTransform)transform;
        _origem = _rect.anchoredPosition;
    }

    private void Update()
    {
        float t = Time.unscaledTime;

        float x = Mathf.Repeat(t * velocidade.x, tamanhoTile.x);
        float y = Mathf.Repeat(t * velocidade.y, tamanhoTile.y);

        if (passoPixel > 0f)
        {
            x = Mathf.Floor(x / passoPixel) * passoPixel;
            y = Mathf.Floor(y / passoPixel) * passoPixel;
        }

        _rect.anchoredPosition = _origem + new Vector2(x, y);
    }
}
