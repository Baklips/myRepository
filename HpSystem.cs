using UnityEngine;

public class HpSystem : MonoBehaviour
{
    public static int damageTaken;

    public GameObject[] hearts;

    public AudioListener listener;
    void Update()
    {
        Debug.Log("Damage" + damageTaken);          

        CalculateHealth(damageTaken);
    }
    void CalculateHealth(int damage)
    {
        switch(damage)
        {
            case 1:
                hearts[0].SetActive(false);
                break;
            
            case 2:
                hearts[1].SetActive(false);
                break;

            case 3:
                hearts[2].SetActive(false);

                Time.timeScale = 0;
                listener.enabled = false;
                Debug.Log("You died :(");
                break;

            default:
                break;
        }
    }
}
