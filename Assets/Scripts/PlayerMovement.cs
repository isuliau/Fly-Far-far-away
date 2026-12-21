using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class PlayerMovement : MonoBehaviour
{
    
    public Tilemap space, walls, redtm, flag; public TileBase spacetilebase;
    public Moves moves; public int movesdone=0; public bool done, Moveenabled;  public Records records;
    public Vector3Int currcell = new Vector3Int(0,0,0);
     Vector2Int previousSigns; public GameObject winScreen;
    void Awake()
    {
        transform.position= space.GetCellCenterWorld(currcell);
    }

public void Move(InputAction.CallbackContext context)
{
    if(!Moveenabled) return;
    if (!context.performed) { previousSigns = Vector2Int.zero; return; }
    movesdone++;
    Vector2 input = context.ReadValue<Vector2>();
    Vector2Int signs = new Vector2Int(SignOf(input.x), SignOf(input.y));
    Vector3Int direction = GetNewDirection(signs);
    previousSigns = signs;
     
    if (direction != Vector3Int.zero) done = TryMove(direction);

    if(!done && movesdone%2==0)doEnemyactions();
}
    
    bool TryMove(Vector3Int direction)
    {
       
        for (int x = -8; x < 8; x++)for (int y = -5; y < 5; y++)space.SetTile(new Vector3Int(currcell.x + x, currcell.y + y, 0), spacetilebase);
        for (int x = -8; x < 8; x++)for (int y = -5; y < 5; y++)redtm.SetTile(new Vector3Int(currcell.x + x, currcell.y + y, 0), null);
        moves.movesleft--;moves.settext();
        currcell = space.WorldToCell(transform.position);
        if (walls.HasTile(currcell + direction)) return false;
        currcell += direction;
        transform.position = space.GetCellCenterWorld(currcell);
        if(flag.HasTile(flag.WorldToCell(transform.position))) {winScreen.SetActive(true);Moveenabled=false;var records = Records.Instance; if(records.hardestxbeat<=records.curx)records.hardestxbeat = records.curx+1;}
       if(movesdone%2==0)doEnemyactions();
        return true;
    }
void doEnemyactions()
    {
        foreach (var enemy in FindObjectsByType<forkerEnemy>(FindObjectsSortMode.None))
        enemy.MoveorAttack();
         foreach (var enemy in FindObjectsByType<SmasherEnemy>(FindObjectsSortMode.None))
        enemy.MoveorAttack();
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
}


