using UnityEngine;

public class GameBehaviour : MonoBehaviour
{
    public static GameBehaviour Instance {get; private set;}

    [SerializeField]
    private float sensitivity = 10.0f;
    [SerializeField]
    private float cameraLerpSmoothness = 0.2f;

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

    public float getSensitivity()
    {
        return sensitivity;
    }

    public float getCameraLerpSmoothness()
    {
        return cameraLerpSmoothness;
    }
}
