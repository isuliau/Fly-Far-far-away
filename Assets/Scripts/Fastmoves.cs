using UnityEngine;
using TMPro;
public class Fastmoves : MonoBehaviour
{
   
    public float timeleft, resettime;
    public TextMeshProUGUI movestext;
    public GameObject loss, player;
    public GameObject win;
    void Awake()
    {
        resettime = timeleft;
    }
    void Update()
    {
        timeleft-=Time.deltaTime;
        movestext.text = "Time left: " + timeleft.ToString("F2");
       
        if(timeleft<=0 && !win.activeInHierarchy)
        {
            loss.SetActive(true);
             player.GetComponent<PlayerMovement>().Moveenabled = false;
        }
    }    

}
