using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class PlayerMovement : MonoBehaviour
{
    
    public Tilemap space, walls, flag,redtm; public TileBase spacetilebase;
    public Moves moves; public Fastmoves fastmoves; public int movesdone=0; public bool done, Moveenabled;  public Records records; public float mouseY, maxCam,Mincam;
    public Vector3Int currcell = new Vector3Int(0,0,0);
     Vector2Int previousSigns; public GameObject winScreen;public CinemachineCamera cam;public LensSettings lens;

public int powerup;
    void Awake()
    {
        powerup = 1;
        transform.position= space.GetCellCenterWorld(currcell);
        mouseY=lens.FieldOfView = mouseY;
       
    }

public void Move(InputAction.CallbackContext context)
{
    if(!Moveenabled) return;
    if (!context.performed) { previousSigns = Vector2Int.zero; return; }
    Vector2 input = context.ReadValue<Vector2>();
    Vector2Int signs = new Vector2Int(SignOf(input.x), SignOf(input.y));
    Vector3Int direction = GetNewDirection(signs);
    previousSigns = signs;

    if (direction == Vector3Int.zero) return;

    movesdone++;
    done = TryMove(direction);
    if (movesdone % 2 == 0) doEnemyactions();
    else doEnemyInactions();
    RedrawDanger();
    }


void RedrawDanger()
{
    redtm.ClearAllTiles();
    foreach (var enemy in FindObjectsByType<SmasherEnemy>(FindObjectsSortMode.None))
        enemy.DrawDanger();
    foreach (var enemy in FindObjectsByType<forkerEnemy>(FindObjectsSortMode.None))
        enemy.DrawDanger();
}
    
    bool TryMove(Vector3Int direction)
    {
        if(moves != null){moves.movesleft--;moves.settext();}

        currcell = space.WorldToCell(transform.position);
         var occupied = new HashSet<Vector3Int>();
        foreach (var e in FindObjectsByType<forkerEnemy>(FindObjectsSortMode.None))
            if (e != this) occupied.Add(space.WorldToCell(e.transform.position));
        foreach (var e in FindObjectsByType<SmasherEnemy>(FindObjectsSortMode.None))
            occupied.Add(space.WorldToCell(e.transform.position));
        if (walls.HasTile(currcell + direction*powerup) || occupied.Contains(currcell + direction*powerup)) return false;
        currcell += direction*powerup;
        transform.position = space.GetCellCenterWorld(currcell);
                if(fastmoves != null) fastmoves.timeleft = fastmoves.resettime;
        if(flag.HasTile(flag.WorldToCell(transform.position))) {winScreen.SetActive(true);Moveenabled=false;var records = Records.Instance; if(records.hardestxbeat<=records.curx)records.hardestxbeat = records.curx+1;}
        return true;
    }
void doEnemyactions()
    {
        
         foreach (var enemy in FindObjectsByType<SmasherEnemy>(FindObjectsSortMode.None)){
        if(!enemy.flipped) enemy.MoveorAttack();
        else  enemy.MoveorInattack();
         }
         foreach (var enemy in FindObjectsByType<forkerEnemy>(FindObjectsSortMode.None))
        enemy.MoveorAttack();
    }
    void doEnemyInactions()
    {
         foreach (var enemy in FindObjectsByType<forkerEnemy>(FindObjectsSortMode.None))
        enemy.MoveorInattack();
         foreach (var enemy in FindObjectsByType<SmasherEnemy>(FindObjectsSortMode.None)){
        if(!enemy.flipped) enemy.MoveorInattack();
        else enemy.MoveorAttack();
         }
        
    }
int SignOf(float v) => v > 0.01f ? 1 : v < -0.01f ? -1 : 0;
Vector3Int GetNewDirection(Vector2Int signs)
{
    bool newX = signs.x != 0 && signs.x != previousSigns.x;
    bool newY = signs.y != 0 && signs.y != previousSigns.y;
    if (newY) return new Vector3Int(0, signs.y, 0);
    if (newX) return new Vector3Int(signs.x, 0, 0);
    return Vector3Int.zero;
}
public void scroll(InputAction.CallbackContext context){
     
     float input = -context.ReadValue<float>();
     if(mouseY+input<maxCam && mouseY+input>Mincam){
     mouseY+=input;
    lens = cam.Lens;
    lens.OrthographicSize = mouseY;
    cam.Lens = lens;
    }
} 

}


