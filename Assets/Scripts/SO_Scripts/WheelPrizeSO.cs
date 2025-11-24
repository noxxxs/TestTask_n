using UnityEngine;

[CreateAssetMenu(fileName = "WheelPrizes", menuName = "ScriptableObjects/WheelPrize")]
public class WheelPrizeSO : ScriptableObject
{
    [SerializeField] public int[] prizes;
}

