using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class forkerEnemy : MonoBehaviour
{
    public GameObject player;
    private Tilemap tilemap, walls, redtm; public TileBase blank, red, black;
    private Vector3Int currplayerposition;
    public Vector3Int mystartingpos,myposnow; 
    public bool close;
    public int action;
    public int maxSearchRange = 30; 
     public GameObject lost;

    static readonly Vector3Int[] dirs =
        { Vector3Int.up, Vector3Int.down, Vector3Int.left, Vector3Int.right };

    void Awake()
    {   
        
        player = FindAnyObjectByType<PlayerMovement>().gameObject;
        tilemap = GameObject.Find("Grid").gameObject.transform.GetChild(0).GetComponent<Tilemap>();
        walls = GameObject.Find("Grid").gameObject.transform.GetChild(1).GetComponent<Tilemap>();
        redtm = GameObject.Find("Grid").gameObject.transform.GetChild(2).GetComponent<Tilemap>();
        lost = GameObject.Find("Canvas").gameObject.transform.GetChild(1).gameObject;
        transform.position = tilemap.GetCellCenterWorld(mystartingpos);
        myposnow = tilemap.WorldToCell(transform.position);
    }

    public void MoveorAttack()
    {
        
        
        currplayerposition = player.GetComponent<PlayerMovement>().currcell;

        close = Mathf.Abs(currplayerposition.x - myposnow.x) + Mathf.Abs(currplayerposition.y - myposnow.y) == 1;
        

        if(!close){
    Vector3Int? next = GetNextStep(myposnow, currplayerposition);
    if (!next.HasValue) return;             
    foreach (var d in dirs)redtm.SetTile(myposnow+d, null);
    walls.SetTile(myposnow, null);         
    transform.position = tilemap.GetCellCenterWorld(next.Value); myposnow= next.Value;
    walls.SetTile(myposnow, blank);      
    foreach (var d in dirs)redtm.SetTile(myposnow+d, red);
    close = Mathf.Abs(currplayerposition.x - myposnow.x) + Mathf.Abs(currplayerposition.y - myposnow.y) == 1;
    }
    if(close) {player.GetComponent<PlayerMovement>().Moveenabled = false;lost.SetActive(true);}

        }
    public void MoveorInattack()
    {
        currplayerposition = player.GetComponent<PlayerMovement>().currcell;
        foreach (var s in dirs) redtm.SetTile(s+myposnow,null);
    }

    Vector3Int? GetNextStep(Vector3Int start, Vector3Int goal)
    {
        var occupied = new HashSet<Vector3Int>();
        foreach (var e in FindObjectsByType<forkerEnemy>(FindObjectsSortMode.None))
            if (e != this) occupied.Add(tilemap.WorldToCell(e.transform.position));
        foreach (var e in FindObjectsByType<SmasherEnemy>(FindObjectsSortMode.None))
            occupied.Add(tilemap.WorldToCell(e.transform.position));
        var queue = new Queue<Vector3Int>();
        var cameFrom = new Dictionary<Vector3Int, Vector3Int>();
        queue.Enqueue(start);
        cameFrom[start] = start;

        while (queue.Count > 0)
        {
            Vector3Int cur = queue.Dequeue();
            if (cur == goal) break;

            foreach (var d in dirs)
            {
                Vector3Int next = cur + d;
                if (cameFrom.ContainsKey(next)) continue;
                if (Mathf.Abs(next.x - start.x) > maxSearchRange || Mathf.Abs(next.y - start.y) > maxSearchRange) continue;
                if (next != goal && (walls.HasTile(next) || occupied.Contains(next))) continue;

                cameFrom[next] = cur;
                queue.Enqueue(next);
            }
        }

        if (!cameFrom.ContainsKey(goal)) return null;

        Vector3Int stepCell = goal;
        while (cameFrom[stepCell] != start) stepCell = cameFrom[stepCell];
        return stepCell;
    }
}