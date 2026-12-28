using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MovePlanet : MonoBehaviour
{
    public int[] howmanyplanets; public Color[] color;
    public GameObject planet, newplanet; 
    public float distanceFromEachPlnaetx, yspaceforplanets;

    public int count,id = 0;
    private Planet[][] grid;         
    private int curX = 0, curY = 0;   

    public void Awake()
    {
        grid = new Planet[howmanyplanets.Length][];
        for (int i = 0; i < howmanyplanets.Length; i++)
        {
            grid[i] = new Planet[howmanyplanets[i]];
            for (int p = 0; p < howmanyplanets[i]; p++){
                newplanet = Instantiate(planet,
                 new Vector3(i * distanceFromEachPlnaetx, yspaceforplanets * (p + 0.5f) / howmanyplanets[i] - (yspaceforplanets / 4), 0),Quaternion.identity);
                newplanet.SetActive(true);
                Planet pl = newplanet.GetComponent<Planet>();
                count++;
                pl.id = count;
                pl.x = i;
                pl.y = p;
                grid[i][p] = pl;
                pl.GetComponent<SpriteRenderer>().color = color[count];
            }
        }
        transform.position = grid[0][0].transform.position;
        }
void Start()
{
    curX = Records.Instance.curx;
    curY = 0;
    transform.position = grid[curX][curY].transform.position;
    id = grid[curX][curY].id;
}
    public void Move(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        Vector2 input = context.ReadValue<Vector2>();
        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
        {if(Records.Instance.hardestxbeat < curX + (input.x > 0 ? 1 : -1)) return;
            int newX = curX + (input.x > 0 ? 1 : -1);
            if (newX < 0 || newX >= grid.Length) return;
            float currentHeight = grid[curX][curY].transform.position.y;
            int bestY = 0;
            float bestDist = float.MaxValue;
            for (int p = 0; p < grid[newX].Length; p++)
            {
                float d = Mathf.Abs(grid[newX][p].transform.position.y - currentHeight);
                if (d < bestDist) { bestDist = d; bestY = p; }
            }
            curX = newX;
            curY = bestY;
        }
        else if (Mathf.Abs(input.y) > 0f)
        {
            int newY = curY + (input.y > 0 ? 1 : -1);
            if (newY < 0 || newY >= grid[curX].Length) return;
            curY = newY;
        }
        else return;    

        
            transform.position = grid[curX][curY].transform.position;
        id = grid[curX][curY].id;
    }
    public void E(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        Records.Instance.curx = curX;
        SceneManager.LoadScene(id);
    }
    }