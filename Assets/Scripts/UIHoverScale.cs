
using UnityEngine;
using UnityEngine.EventSystems;

public class UIHoverScale : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    public float escalaNormal = 1f;
    public float escalaHover = 1.12f;
    public float velocidade = 10f;

    private RectTransform rectTransform;
    private bool mouseSobre;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        rectTransform.localScale = Vector3.one * escalaNormal;
    }

    void Update()
    {
        float escalaDesejada = mouseSobre
            ? escalaHover
            : escalaNormal;

        Vector3 escalaFinal =
            Vector3.one * escalaDesejada;

        rectTransform.localScale = Vector3.Lerp(
            rectTransform.localScale,
            escalaFinal,
            velocidade * Time.unscaledDeltaTime
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        mouseSobre = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        mouseSobre = false;
    }
}
