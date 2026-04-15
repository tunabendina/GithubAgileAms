using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class HouseInputManager : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GameObject _textboxQuad;
    [SerializeField] private MenuPopUpManager _menuPopUpManager;

    private void Start() => DeactivateHouse();

    public void OnPointerClick(PointerEventData eventData)
    {
        //TODO: make pop up show up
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
