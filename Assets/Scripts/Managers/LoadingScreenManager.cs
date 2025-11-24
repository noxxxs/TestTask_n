using UnityEngine;
using UnityEngine.UI;

public class LoadingScreenManager : MonoBehaviour
{
    public static LoadingScreenManager instance;
    [SerializeField] private Slider _slider;
    private Coroutine _sliderCoroutine;
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }

    public void SetSliderValue(float value)
    {
        _slider.value = Mathf.Clamp01(value);
    }
}
