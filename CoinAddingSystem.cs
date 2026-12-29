using TMPro;
using UnityEngine;

public class CoinAddingSystem : MonoBehaviour
{
    public int coins;

    void Update()
    {
        GetComponent<TextMeshProUGUI>().text = "Coins : " + coins;
    }
}
