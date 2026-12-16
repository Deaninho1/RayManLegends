using UnityEngine;

public class Cage : MonoBehaviour
{
    [SerializeField] private Transform[] waypoints;
    private float speed = 3f;
    private int currentWayPoint;
    [SerializeField] ParticleSystem[] ps;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        Transform target = waypoints[currentWayPoint];
        Vector3 dir = (target.position - transform.position).normalized;
        transform.position += dir * speed * Time.deltaTime;
        if (Vector3.Distance(transform.position, target.position) < 0.05f)
        {
            currentWayPoint++;
        }

        if (currentWayPoint == waypoints.Length)
        {
            currentWayPoint = 0;
        } 
    }

    public void CageBreak()
    {
        Destroy(transform.parent.gameObject);
    }

}
