using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class QuizUIController : MonoBehaviour
{
    [SerializeField] private QuestionSetupJSON _questionSetupScript;
    [SerializeField] private List<AnswerButton> _answerButtonScripts;

    private void Awake()
    {
        // Get the UIDocument on this layout
        var uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;

        // 1. Link the Question Text
        // Ensure you named your label "QuestionText" inside UI Builder
        var questionLabel = root.Q<Label>("QuestionLabel");
        if (_questionSetupScript != null && questionLabel != null)
        {
            _questionSetupScript.Initialize(questionLabel);
        }

        // 2. Link the 4 Buttons
        List<Button> uiButtons = new List<Button>
        {
            root.Q<Button>("AButton"),
            root.Q<Button>("BButton"),
            root.Q<Button>("CButton"),
            root.Q<Button>("DButton"),
            root.Q<Button>("EButton")
        };

        for (int i = 0; i < _answerButtonScripts.Count && i < uiButtons.Count; i++)
        {
            if (_answerButtonScripts[i] != null && uiButtons[i] != null)
            {
                _answerButtonScripts[i].Initialize(uiButtons[i]);
            }
        }
    }
}
