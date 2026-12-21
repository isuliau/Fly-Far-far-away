
using UnityEngine;

public class MovePlayerAround : MonoBehaviour
{
    public Transform B;
    public float smooth = 1f, distanceUp;
    Vector3 currentVelocity;

    void Update()
    {
       Vector3 dist = B.position - transform.position;
        if (dist.x > 0.05f || dist.x < -0.05f || dist.y+distanceUp < -0.05f || dist.y+distanceUp > 0.05f)
        {
            transform.position = Vector3.SmoothDamp(transform.position, B.position+ new Vector3(0f,distanceUp,0f), ref currentVelocity, smooth);
        }
        else transform.position=B.position+ new Vector3(0f,distanceUp,0f);
      
    }
}
