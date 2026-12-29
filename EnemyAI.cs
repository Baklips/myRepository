using Unity.VisualScripting;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float defaultStart;
    public float defaultEnd;

    public float start;
    public float end;

    public float lerpedValue;
    public float duration;
    public float timeElapsed;

    public int change;
    void Start()
    {
        defaultStart = transform.position.x;
        defaultEnd = transform.position.x + 1;

        start = defaultStart;
        end = defaultEnd;
    }
    void Update()
    {
        Move();
        Change();
    }

    void Move()
    {   
        if(timeElapsed < duration)
        {
            float t = timeElapsed / duration;
            lerpedValue = Mathf.Lerp(start, end, t);
            timeElapsed += Time.deltaTime;
        }
        else
        {
            lerpedValue = end;

            timeElapsed = 0;

            change++;
        }

        transform.position = new Vector2(lerpedValue,transform.position.y);
    }
    void Change()
    {
        if(change == 1)
        {
            start = defaultEnd;
            end = defaultStart;
        }
        else if(change == 2)
        {
            start = defaultStart;
            end = defaultEnd;

            change = 0;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.transform.CompareTag("Player"))
        {
            HpSystem.damageTaken++;
        }
    }
}
