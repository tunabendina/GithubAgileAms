using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class HouseInputManager : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GameObject _textboxQuad;
    [SerializeField] private MenuPopUpManager _menuPopUpManager;
    [SerializeField] private string _levelName;
    private Vector3 _startPosition;
    private Vector3 _targetPosition;

    private void Start()
    {
        DeactivateHouseTextbox();
        _startPosition = transform.localPosition;
        _targetPosition = _startPosition;
    }

        private void Update()
    {
        //TODO: make pop up show up
        HandlePress();

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            Release();
        }
    }

    private void HandlePress()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (!Physics.Raycast(ray, out RaycastHit hit))
            return;

        if (hit.collider.gameObject != gameObject)
            return;

        Press();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ActivateHouseTextbox();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        DeactivateHouseTextbox();
    }
    private void Press()
    {
        SceneManager.LoadScene(_levelName);
    }

    private void Release()
    {
        _targetPosition = _startPosition;
    }

    private void ActivateHouseTextbox() => _textboxQuad.SetActive(true);
    private void DeactivateHouseTextbox() => _textboxQuad.SetActive(false);
}





