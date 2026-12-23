using UnityEngine;
using TMPro;
public class Moves : MonoBehaviour
{
   
    public int movesleft;
    public TextMeshProUGUI movestext;
    public GameObject loss, player;
    public GameObject win;
    void Awake()
    {
        settext();
    }
    public void settext()
    {
        if(movesleft > 0) movestext.text = "Moves left: " + movesleft;
        else if(!win.activeInHierarchy){loss.SetActive(true); player.GetComponent<PlayerMovement>().Moveenabled = false;}
    }
}
