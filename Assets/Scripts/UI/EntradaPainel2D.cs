using UnityEngine;

/// <summary>
/// Animação curta de entrada: o conteúdo cresce com um leve "pulinho"
/// quando a tela abre.
/// </summary>
public class EntradaPainel2D : MonoBehaviour
{
    [Tooltip("Duração da animação, em segundos.")]
    [SerializeField] private float duracao = 0.45f;

    [Tooltip("Escala em que a animação começa.")]
    [SerializeField] private float escalaInicial = 0.6f;

    private float _inicio;

    private void OnEnable()
    {
        _inicio = Time.unscaledTime;
        transform.localScale = Vector3.one * escalaInicial;
    }

    private void Update()
    {
        float p = Mathf.Clamp01((Time.unscaledTime - _inicio) / duracao);

        // Ease-out-back: passa um pouco do tamanho final e assenta.
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float e = 1f + c3 * Mathf.Pow(p - 1f, 3f) + c1 * Mathf.Pow(p - 1f, 2f);

        float escala = Mathf.LerpUnclamped(escalaInicial, 1f, e);
        transform.localScale = Vector3.one * escala;

        if (p >= 1f)
        {
            transform.localScale = Vector3.one;
            enabled = false;
        }
    }
}
