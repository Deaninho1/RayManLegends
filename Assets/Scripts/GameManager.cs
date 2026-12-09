using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject TopRightUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            TopRightUI.GetComponent<Animator>().SetTrigger("playUIAnim");
            //TopRightUI.GetComponent<Animator>().Play();
        }
    }

    public void PlayUIAnimation()
    {
        
    }
}
