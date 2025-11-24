using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public static MenuManager instance;

    [SerializeField] private Button _loadLevelButton;
    [SerializeField] private Button _dailyBonusButton;
    [SerializeField] private GameObject _dailyBonusPanel;

    [SerializeField] private DailyBonusLogic _dailyBonusLogic;

    
    private UnityEngine.Events.UnityAction _loadLevelDelegate;
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        } else
        {
            instance = this;
        }
    }

    private void OnEnable()
    {
        // Onsubscribe button methods
        _loadLevelDelegate = () => SceneHandler.instance.LoadNextScene(3);
        _loadLevelButton.onClick.AddListener(_loadLevelDelegate);// Load Level; Could be any sceneIndex, scalable
    }


    private void OnDisable()
    {
        _loadLevelButton.onClick.RemoveListener(_loadLevelDelegate);
    }
}
