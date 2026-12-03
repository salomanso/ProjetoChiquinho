
using UnityEngine;
using UnityEngine.EventSystems;

public class EfeitoBotaoUI : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler
{
    public float escalaMouse = 1.08f;
    public float escalaClique = 0.95f;
    public float suavidade = 12f;

    private Vector3 escalaOriginal;
    private Vector3 escalaAlvo;

    void Start()
    {
        escalaOriginal = transform.localScale;
        escalaAlvo = escalaOriginal;
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            escalaAlvo,
            suavidade * Time.unscaledDeltaTime
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        escalaAlvo = escalaOriginal * escalaMouse;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        escalaAlvo = escalaOriginal;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        escalaAlvo = escalaOriginal * escalaClique;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        escalaAlvo = escalaOriginal * escalaMouse;
    }
}
