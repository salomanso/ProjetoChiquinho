using UnityEngine;

/// <summary>
/// Faz um elemento da interface flutuar para cima e para baixo
/// (usado nos títulos). O movimento anda em passos de pixel.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class FlutuarUI2D : MonoBehaviour
{
    [Tooltip("Distância máxima do movimento, em unidades do Canvas.")]
    [SerializeField] private float amplitude = 12f;

    [Tooltip("Quantas oscilações por segundo.")]
    [SerializeField] private float velocidade = 0.6f;

    [Tooltip("Atraso inicial da oscilação, em segundos.")]
    [SerializeField] private float atraso = 0f;

    [Tooltip("O movimento anda em múltiplos deste valor (4 = um pixel da arte).")]
    [SerializeField] private float passoPixel = 4f;

    private RectTransform _rect;
    private Vector2 _origem;

    private void Awake()
    {
        _rect = (RectTransform)transform;
        _origem = _rect.anchoredPosition;
    }

    private void OnDisable()
    {
        if (_rect != null)
        {
            _rect.anchoredPosition = _origem;
        }
    }

    private void Update()
    {
        float t = Time.unscaledTime + atraso;
        float deslocamento = Mathf.Sin(t * velocidade * Mathf.PI * 2f) * amplitude;

        if (passoPixel > 0f)
        {
            deslocamento = Mathf.Round(deslocamento / passoPixel) * passoPixel;
        }

        _rect.anchoredPosition = _origem + new Vector2(0f, deslocamento);
    }
}
