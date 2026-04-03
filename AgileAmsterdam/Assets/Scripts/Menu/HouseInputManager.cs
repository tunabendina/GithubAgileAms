using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class HouseInputManager : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GameObject _textboxQuad;

    private void Start() => DeactivateHouse();

    public void OnPointerClick(PointerEventData eventData)
    {
        //TODO: click events
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ActivateHouse();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        DeactivateHouse();
    }

    private void ActivateHouse() => _textboxQuad.SetActive(true);
    private void DeactivateHouse() => _textboxQuad.SetActive(false);
}
