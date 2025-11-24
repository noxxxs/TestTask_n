using PrimeTween;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    private void Awake()
    {
        if (instance != this && instance != null)
        {
            Destroy(gameObject);
        } else
        {
            instance = this;
        }
    }

    public void ShowPrize(TextMeshProUGUI TextMeshPro,int prizeValue)
    {
        TextMeshPro.SetText($"Prize: {prizeValue}");

        // Show/hide animation
        Tween.Scale(TextMeshPro.transform, 1f, 0.2f, Ease.InSine).OnComplete(() =>
        {
            Tween.Delay(0.6f).OnComplete(() =>
            {
                Tween.Scale(TextMeshPro.transform, 0f, 0.5f, Ease.InOutSine);
            });
        });
    }

    public void AnimateWrongAnswerButton(Image btnImg)
    {
        Color startColor = Color.white;
        Color endColor = Color.softRed;

        Tween.Custom(
            startValue: startColor,
            endValue: endColor,
            duration: 0.1f,
            onValueChange: newVal =>
            {
                btnImg.color = newVal;
            },
            Ease.OutElastic,
            cycles: 2,                
            cycleMode: CycleMode.Yoyo
        );
    }

    public void UpdateText(TextMeshProUGUI TextMeshPro , string text)
    {
        TextMeshPro.SetText(text);
        Tween.PunchScale(TextMeshPro.transform, Vector3.one * 0.6f, 0.35f, easeBetweenShakes: Ease.InOutSine);
    }

    public void OnCompleteLevelAnimation(GameObject panelGO)
    {
        panelGO.SetActive(true);
    }
}
