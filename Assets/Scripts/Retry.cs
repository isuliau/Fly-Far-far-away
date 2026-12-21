using UnityEngine;
using UnityEngine.SceneManagement;

public class Retry : MonoBehaviour
{
    public PlayerMovement playerMovement;
    public void RetryScene()
    {
        playerMovement.Moveenabled = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void Home()
    {
        playerMovement.Moveenabled = true;
        SceneManager.LoadScene(0);
    }
}
