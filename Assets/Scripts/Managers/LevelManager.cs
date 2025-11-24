using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;
    [Header("UI Elements")]
    [SerializeField] private Button _menuReturnButton;
    [SerializeField] private Button _onLevelCompleteReturnButton;
    [SerializeField] private TextMeshProUGUI[] _answerBtnText;
    [SerializeField] private TextMeshProUGUI _questionText;
    [SerializeField] private TextMeshProUGUI _requiredAnswerText;
    [SerializeField] private GameObject _onCompleteLevelGO;

    [Header("Question List")]
    [SerializeField] private List<QuestionSO> _questionList;

    private UnityEngine.Events.UnityAction _onMenuReturnButtonDelegate;
    private UnityEngine.Events.UnityAction _onLevelCompleteDelegate;
    public event Action<TextMeshProUGUI, string> OnRequiredTextChanged;
    public event Action<GameObject> OnCompleteLevel;

    private int _currentQuestionID = 0;
    private int _answeredQuestionCount;

    private void Awake()
    {
        if (instance != null && instance !=this)
        {
            Destroy(gameObject);
        } else
        {
            instance = this;
        }
    }

    private void Start()
    {
        // Update Text
        _requiredAnswerText.SetText($"{_answeredQuestionCount}/{DataBase.instance.Data.AnswersCount}");
        SetNextQuestion();
    }

    private void SetNextQuestion()
    {
        // SetUp Question
        _questionText.SetText(_questionList[_currentQuestionID].Question);

        // SetUp Answers
        for (int i = 0; i < _answerBtnText.Length; i++)
        {
            _answerBtnText[i].SetText(_questionList[_currentQuestionID].Answers[i]);
        }

    }

    public void OnValidateAnswer(int answerID)
    {
        if (_questionList[_currentQuestionID].CorrectAnswer == answerID)
        {
            HandleCorrectAnswer();
        } else
        {
            HandleWrongAnswer(answerID);
        }
    }

    private void HandleWrongAnswer(int selectedButtonID)
    {
        UIManager.instance.AnimateWrongAnswerButton(_answerBtnText[selectedButtonID-1].transform.parent.GetComponent<Image>());
    }

    private void HandleCorrectAnswer()
    {
        _answeredQuestionCount++;
        _currentQuestionID++;

        // Raise event to Update Text
        OnRequiredTextChanged?.Invoke(_requiredAnswerText, $"{_answeredQuestionCount}/{DataBase.instance.Data.AnswersCount}");

        if (_answeredQuestionCount >= DataBase.instance.Data.AnswersCount)
        {
            Debug.Log("LEVEL IS COMPLETED");
            OnCompleteLevel?.Invoke(_onCompleteLevelGO);
            return;
        }

        // Make sure we always have next question to Show (even we need to repeat question list for example)
        if (_currentQuestionID >= _questionList.Count)
            _currentQuestionID = 0;
        SetNextQuestion();
    }

    private void OnEnable()
    {
        _onMenuReturnButtonDelegate = () => SceneHandler.instance.LoadNextScene(1);
        _onLevelCompleteDelegate = () => SceneHandler.instance.LoadNextScene(1); // Similar behaviour because we have no additional logic when complete level

        _menuReturnButton.onClick.AddListener(_onMenuReturnButtonDelegate);
        _onLevelCompleteReturnButton.onClick.AddListener(_onLevelCompleteDelegate);
        OnRequiredTextChanged += UIManager.instance.UpdateText;
        OnCompleteLevel += UIManager.instance.OnCompleteLevelAnimation;
    }

    private void OnDisable()
    {
        _menuReturnButton.onClick.RemoveListener(_onMenuReturnButtonDelegate);
        _onLevelCompleteReturnButton.onClick.RemoveListener(_onLevelCompleteDelegate);

        OnRequiredTextChanged -= UIManager.instance.UpdateText;
        OnCompleteLevel -= UIManager.instance.OnCompleteLevelAnimation;
    }
}
