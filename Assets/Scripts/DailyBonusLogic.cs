using PrimeTween;
using System;
using TMPro;
using UnityEngine;

public class DailyBonusLogic : MonoBehaviour
{
    [SerializeField] private Transform _wheel;
    [SerializeField] private float _spinTime;
    [SerializeField] private float _cycles;

    [SerializeField] private TextMeshProUGUI _prizeText;
    [SerializeField] private TextMeshProUGUI _coolDownText;
    [SerializeField] private WheelPrizeSO _wheelPrizeSO;

    private long _lastSpinTicks;
    private TimeSpan _timeToWait = TimeSpan.FromMinutes(5);
    private TimeSpan _reminingTime;
    private DateTime _lastSpinTime;

    private bool _isSpinning = false;
    private bool _isOnCoolDown = false;

    [SerializeField] private float _minutesToNextSpin;

    private void Awake()
    {
        _timeToWait = TimeSpan.FromMinutes(_minutesToNextSpin);

        if (PlayerPrefs.HasKey("LastSpinTime"))
        {
            _lastSpinTicks = long.Parse(PlayerPrefs.GetString("LastSpinTime"));
            _lastSpinTime = new DateTime(_lastSpinTicks);
        }
    }

    private void Update()
    {
        UpdateTimerText(); 
    }

    public void OnSpinButton()
    {
        if (_isSpinning || _isOnCoolDown)
            return;

        Spin();
        SaveSpinTime();
    }

    public void OnExitDailyButton()
    {
        if (_isSpinning)
            return;

        gameObject.SetActive(false);
    }

    private void Spin()
    {
        _isSpinning = true;
        _isOnCoolDown = true;

        int sectors = _wheelPrizeSO.prizes.Length;
        float sectorAngle = 360 / sectors;
        float halfSectorAngle = sectorAngle / 2;
        float angle = UnityEngine.Random.Range(0, sectors) * sectorAngle;
        
        Tween.EulerAngles(
           _wheel,
           startValue: _wheel.eulerAngles,
           endValue: new Vector3(0, 0, 360f * _cycles + angle),
           duration: _spinTime,
           ease: Ease.OutQuart
       ).OnComplete(() =>
       {
           ValidateSpin(sectorAngle, angle, halfSectorAngle);
       });     
    }

    private void ValidateSpin(float sectorAngle, float wheelAngle, float halfSectorAngle)
    {
        int indexSector;
        // Handle on first sector case
        if (wheelAngle > (360f - halfSectorAngle) || wheelAngle < halfSectorAngle)
        {
            indexSector = 0;
        } else
        {
            indexSector = Mathf.FloorToInt(wheelAngle / sectorAngle);
        }

        // Get prize to the balance or just show for example
        UIManager.instance.ShowPrize(_prizeText, _wheelPrizeSO.prizes[indexSector]);

        _isSpinning = false;
    }

    private void SaveSpinTime()
    {
        _lastSpinTime = DateTime.Now;
        _lastSpinTicks = _lastSpinTime.Ticks;

        PlayerPrefs.SetString("LastSpinTime", _lastSpinTicks.ToString());
        PlayerPrefs.Save();
    }

    private TimeSpan GetRemainingTime()
    {
        TimeSpan remaining = _timeToWait - (DateTime.Now - _lastSpinTime);

        if (remaining <= TimeSpan.Zero)
        {
            _isOnCoolDown = false;
            return TimeSpan.Zero;
        }

        _isOnCoolDown = true;
        return remaining;
    }

    private void UpdateTimerText()
    {
        _reminingTime = GetRemainingTime();

        if (_isOnCoolDown)
        {
            _coolDownText.SetText($"{_reminingTime:hh\\:mm\\:ss}");
        }
        else
        {
            _coolDownText.SetText("Ready!");
        }
    }

}
