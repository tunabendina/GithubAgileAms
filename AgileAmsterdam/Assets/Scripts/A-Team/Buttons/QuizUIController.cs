using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class QuizUIController : MonoBehaviour
{
    public QuestionSetupJSON questionSetupScript;
    public List<AnswerButton> answerButtonScripts;

    private void Awake()
    {
        // Get the UIDocument on this layout
        var uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;

        // 1. Link the Question Text
        // Ensure you named your label "QuestionText" inside UI Builder
        var questionLabel = root.Q<Label>("QuestionLabel");
        if (questionSetupScript != null && questionLabel != null)
        {
            questionSetupScript.Initialize(questionLabel);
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

        for (int i = 0; i < answerButtonScripts.Count && i < uiButtons.Count; i++)
        {
            if (answerButtonScripts[i] != null && uiButtons[i] != null)
            {
                answerButtonScripts[i].Initialize(uiButtons[i]);
            }
        }
    }
}
