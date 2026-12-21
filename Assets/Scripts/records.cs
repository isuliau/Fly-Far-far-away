using UnityEngine;


public class Records : MonoBehaviour
{
    public static Records Instance { get; private set; }

    public int hardestxbeat;
    public int curx;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
