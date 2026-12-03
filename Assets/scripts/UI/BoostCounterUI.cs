using UnityEngine;
using TMPro;

public class BoostCounterUI : MonoBehaviour
{
    [SerializeField] private PlayerBoost playerBoost;
    [SerializeField] private TMP_Text boostText;

    private void Update()
    {
        boostText.text = $"Boosts: {playerBoost.GetBoostCount()}";
    }
}
