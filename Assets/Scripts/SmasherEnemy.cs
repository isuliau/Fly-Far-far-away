using UnityEngine;
using UnityEngine.Tilemaps;

public class SmasherEnemy : MonoBehaviour
{
     public PlayerMovement player;
    private Tilemap tilemap, redtm; public TileBase red;
    private Vector3Int currplayerposition;
    public Vector3Int mystartingpos; 
    public bool close, flipped;
     public GameObject lost;

    static readonly Vector3Int[] dirs =
        { Vector3Int.up, Vector3Int.down, Vector3Int.left, Vector3Int.right, new Vector3Int(1,1,0), new Vector3Int(1,-1,0), new Vector3Int(-1,1,0), new Vector3Int(-1,-1,0),Vector3Int.up*2, Vector3Int.down*2, Vector3Int.left*2, Vector3Int.right*2  };

    void Awake()
    {   
        
        player = FindAnyObjectByType<PlayerMovement>();
        tilemap = GameObject.Find("Grid").gameObject.transform.GetChild(0).GetComponent<Tilemap>();
        redtm = GameObject.Find("Grid").gameObject.transform.GetChild(2).GetComponent<Tilemap>();
        lost = GameObject.Find("Canvas").gameObject.transform.GetChild(1).gameObject;
        transform.position = tilemap.GetCellCenterWorld(mystartingpos);
    }

    public void MoveorAttack()
    {
        currplayerposition = player.currcell;

        close = Mathf.Abs(currplayerposition.x - mystartingpos.x) + Mathf.Abs(currplayerposition.y - mystartingpos.y) <= 2;
        foreach (var s in dirs) redtm.SetTile(s+mystartingpos,red);
        if(close){ player.GetComponent<PlayerMovement>().Moveenabled = false;lost.SetActive(true);}
        
    }
    public void MoveorInattack()
    {
        currplayerposition = player.currcell;
        foreach (var s in dirs) redtm.SetTile(s+mystartingpos,null);
    }
    
}