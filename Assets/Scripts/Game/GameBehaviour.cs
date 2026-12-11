using UnityEngine;
using System.Collections;

public class GameBehaviour : MonoBehaviour
{
    public enum STATE {
        RUNNING,
        PAUSED
    }

    public static GameBehaviour Instance {get; private set;}
    private int currentLevel = 1;
    private STATE currentState = STATE.RUNNING;

    [SerializeField] private float sensitivity = 10.0f;
    [SerializeField] private float cameraLerpSmoothness = 0.2f;
    
    [Header("References")]
    [SerializeField] Transform[] LevelTarget;
    [SerializeField] Animator shadeAnimator;
    [SerializeField] UserBehaviour userBehaviour;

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

    private IEnumerator loadLevelRoutine()
    {
        loadShade();
        userBehaviour.resetMomentum();

        yield return new WaitForSeconds(0.75f);

        Transform spawn = getLevelSpawn();
        userBehaviour.transform.position = spawn.position + new Vector3(0f, 1f, 0f);

        unloadShade();
    }

    public float getSensitivity()
    {
        return sensitivity;
    }

    public float getCameraLerpSmoothness()
    {
        return cameraLerpSmoothness;
    }

    public int getCurrentLevel()
    {
        return currentLevel;
    }

    public void setCurrentLevel(int value)
    {
        currentLevel = value;
    }

    public Transform getLevelSpawn()
    {
        return LevelTarget[currentLevel - 1];
    }

    public void loadLevel()
    {
        StartCoroutine(loadLevelRoutine());
    }

    public void loadShade()
    {
        shadeAnimator.SetBool("isLoading", true);
    }

    public void unloadShade()
    {
        shadeAnimator.SetBool("isLoading", false);
    }

    public STATE getCurrentState()
    {
        return currentState;
    }

    public void pauseGame()
    {
        currentState = STATE.PAUSED;
    }

    public void runGame()
    {
        currentState = STATE.RUNNING;
    }
}
