using UnityEngine;
using UnityEngine.Tilemaps;


public class Powerups : MonoBehaviour
{
 private bool triggered = false;   public Vector3 spawn; public Tilemap tm; public int boostammount = 1;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(triggered)return;
        triggered = true;
        if(collision.GetComponent<PlayerMovement>()==null) return;
        collision.GetComponent<PlayerMovement>().powerup+=boostammount;
        Destroy(gameObject);
    }
    void Awake()
    {
        transform.position = spawn*6.5f+ new Vector3(3.25f,3.25f,0);
    }
}