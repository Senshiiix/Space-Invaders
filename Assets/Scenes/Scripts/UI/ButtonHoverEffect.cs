using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float zoom = 1.1f;
    private Vector3 tailleNormale;

    private void Start()
    {
        tailleNormale = transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale = tailleNormale * zoom;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = tailleNormale;
    }

    private void OnDisable()
    {
        transform.localScale = tailleNormale;
    }
}