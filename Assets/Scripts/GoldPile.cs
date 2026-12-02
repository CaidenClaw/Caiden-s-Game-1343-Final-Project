using TMPro;
using UnityEngine;

public class GoldPile : MonoBehaviour
{
    public int goldPile = 50;
    public TextMeshProUGUI PileAmount;

    private void Update()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        PileAmount.text = goldPile.ToString();
    }
}
