
// This script contains the information for a trivia question

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Question", menuName = "ScriptableObjects/Question", order = 1)]
public class QuestionData : ScriptableObject
{
    [SerializeField] private string _question;
    [Tooltip("The correct answer should always be listed first, they are ranzomized later")]
    [SerializeField] private string[] _answers;
}
