using Unity.Mathematics;
using UnityEngine;

public class FoliageWind : MonoBehaviour
{
    public float windSpeed = 2f;
    public float windStrength = 0.05f;
    void Update()
    {
        transform.rotation = quaternion.Euler(0,0,math.sin(Time.time*windSpeed+(transform.position.x*10))*windStrength);
    }
}
