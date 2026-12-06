using UnityEngine;

public class GameBehaviour : MonoBehaviour
{
    public static GameBehaviour Instance {get; private set;}

    private void Awake()
    {
        if(Instance != null && Instance != this) 
        {
            Destroy(gameObject);
            return;
        }
    
        Instance = this;

        DontDestroyOnLoad(gameObject);
    }
}
