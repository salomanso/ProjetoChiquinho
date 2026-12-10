using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Efeito dos botões: cresce ao passar o mouse (ou selecionar com
/// teclado/controle), afunda ao clicar e, opcionalmente, pulsa parado.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class BotaoPixel2D : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler,
    ISelectHandler, IDeselectHandler
{
    [Header("Escalas")]
    [SerializeField] private float escalaHover = 1.06f;
    [SerializeField] private float escalaPressionado = 0.94f;

    [Tooltip("Velocidade da transição entre as escalas.")]
    [SerializeField] private float velocidade = 18f;

    [Header("Pulso quando parado")]
    [SerializeField] private bool pulsarParado = false;
    [SerializeField] private float amplitudePulso = 0.025f;
    [SerializeField] private float velocidadePulso = 0.8f;

    private bool _sobre;
    private bool _selecionado;
    private bool _pressionado;
    private float _escala = 1f;

    private void OnEnable()
    {
        _escala = 1f;
        transform.localScale = Vector3.one;
    }

    private void Update()
    {
        float alvo = 1f;

        if (_pressionado)
        {
            alvo = escalaPressionado;
        }
        else if (_sobre || _selecionado)
        {
            alvo = escalaHover;
        }
        else if (pulsarParado)
        {
            alvo = 1f + Mathf.Sin(Time.unscaledTime * velocidadePulso * Mathf.PI * 2f) * amplitudePulso;
        }

        _escala = Mathf.Lerp(_escala, alvo, 1f - Mathf.Exp(-velocidade * Time.unscaledDeltaTime));
        transform.localScale = Vector3.one * _escala;
    }

    public void OnPointerEnter(PointerEventData eventData) { _sobre = true; }
    public void OnPointerExit(PointerEventData eventData) { _sobre = false; _pressionado = false; }
    public void OnPointerDown(PointerEventData eventData) { _pressionado = true; }
    public void OnPointerUp(PointerEventData eventData) { _pressionado = false; }
    public void OnSelect(BaseEventData eventData) { _selecionado = true; }
    public void OnDeselect(BaseEventData eventData) { _selecionado = false; }
}
