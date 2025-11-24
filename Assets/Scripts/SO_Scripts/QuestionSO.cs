using UnityEngine;

[CreateAssetMenu(fileName = "Question", menuName = "ScriptableObjects/Question")]
public class QuestionSO : ScriptableObject
{
    public string Question;

    public string[] Answers = new string[4];
    public int CorrectAnswer;
}
