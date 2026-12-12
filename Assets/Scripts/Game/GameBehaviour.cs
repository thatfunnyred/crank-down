using UnityEngine;
using System.Collections;

using TMPro;

public class GameBehaviour : MonoBehaviour
{
    public enum STATE {
        RUNNING,
        PAUSED
    }

    public static GameBehaviour Instance {get; private set;}

    [SerializeField] private float sensitivity = 10.0f;
    [SerializeField] private float cameraLerpSmoothness = 0.2f;
    
    [Header("References")]
    [SerializeField] private Transform[] LevelTarget;
    [SerializeField] private Transform roomTarget;
    [SerializeField] private Animator shadeAnimator;
    [SerializeField] private UserBehaviour userBehaviour;
    [SerializeField] private TMP_Text CRT;

    private int currentLevel = 1;
    private STATE currentState = STATE.RUNNING;
    private float levelStartTime;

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

    private void Start()
    {
        currentLevel = PlayerPrefs.GetInt("levelReached", 1);
        PlayerPrefs.Save();

        SoundBehaviour.Instance.PlayMusic();

        setCurrentLevel(currentLevel);
    }

    private IEnumerator loadLevelRoutine()
    {
        loadShade();
        userBehaviour.resetMomentum();

        yield return new WaitForSeconds(0.75f);

        Transform spawn = getLevelSpawn();
        userBehaviour.transform.position = spawn.position + new Vector3(0f, 1f, 0f);
        userBehaviour.transform.forward = spawn.forward;
        
        unloadShade();
        
        levelStartTime = Time.time;
    }

    private IEnumerator loadRoomRoutine()
    {
        loadShade();
        userBehaviour.resetMomentum();

        yield return new WaitForSeconds(0.75f);

        userBehaviour.transform.position = roomTarget.position + new Vector3(0f, 1f, 0f);
        userBehaviour.transform.forward = roomTarget.forward;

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
        int levelReached = getLevelReached();
        if(value > levelReached || value <= 0) return;

        CRT.text = value.ToString();

        currentLevel = value;
    }

    public void updateLevelReached(int value)
    {
        PlayerPrefs.SetInt("levelReached", value);
        PlayerPrefs.Save();

        setCurrentLevel(value);
    }

    public int getLevelReached()
    {
        int levelReached = PlayerPrefs.GetInt("levelReached", 1);
        return levelReached;
    }

    public Transform getLevelSpawn()
    {
        return LevelTarget[currentLevel - 1];
    }

    public void loadLevel()
    {
        StartCoroutine(loadLevelRoutine());
    }

    public void completeLevel(int completedLevel)
    {
        if(completedLevel < 5)
        {
            updateLevelReached(completedLevel + 1);
        }

        float timeTaken = Time.time - levelStartTime;
        PlayerPrefs.SetFloat("level-" + completedLevel, timeTaken);
        LeaderBoardBehaviour.Instance.SubmitScore(completedLevel, timeTaken);

        loadRoom();
    }

    public void loadRoom()
    {
        StartCoroutine(loadRoomRoutine());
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
