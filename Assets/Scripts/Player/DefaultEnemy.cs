using UnityEngine;

public class DefaultEnemy : MonoBehaviour
{
    private float lastHit = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time-0.25 > lastHit)
        {
            GetComponent<SpriteRenderer>().color = Color.white;
        }
    }

    public void PlayerHit()
    {
        lastHit = Time.time;
        GetComponent<SpriteRenderer>().color = Color.red;
    }
}
