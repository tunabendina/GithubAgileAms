using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class MenuPopUpManager : MonoBehaviour
{
    private VisualElement _root;
    private VisualElement _menuPopUp;

    private void Awake()
    {
        _root = GetComponent<UIDocument>().rootVisualElement;
        _menuPopUp = _root.Q<VisualElement>("PlayPopup");

        _menuPopUp.style.display = DisplayStyle.None;
    }

    public void ShowPopup()
    {
        _menuPopUp.style.display = DisplayStyle.Flex;
    }

    public void HidePopup()
    {
        _menuPopUp.style.display = DisplayStyle.None;
    }
}

