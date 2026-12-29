using TMPro;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public float degrees;

    public CoinAddingSystem system; 
    public AudioSource CoinAudio;
    void Update()
    {
        Animation();
    }

    void Animation()
    {
        transform.Rotate(Vector3.up , degrees);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.transform.CompareTag("Player"))
        {
            system.coins++;
            CoinAudio.Play();
            Destroy(gameObject); 
        }
    }
}
