using UnityEngine;

public class Parallax : MonoBehaviour
{
    private Vector3 originalPosition;
    private Camera camera;
    public float speed = 2.0f;
    
    void Start()
    {
        originalPosition = transform.position;
        camera = Camera.main;
    }

    void Update()
    {
        transform.position = originalPosition + camera.transform.position * speed;
        
        //i//f (Input.GetKey(KeyCode.A))
        //{//
        //    transform.position += -Vector3.right * speed * Time.deltaTime;
//
        //}
        //if (Input.GetKey(KeyCode.D))
        //{
        //    transform.position += Vector3.right * speed * Time.deltaTime;
        //}
    }
}
