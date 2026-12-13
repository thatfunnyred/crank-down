using UnityEngine;
using System.Collections;
using System.Collections.Generic;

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
    [SerializeField] private int totalTimeLeft = 22;
    
    [Header("References")]
    [SerializeField] private Transform[] LevelTarget;
    [SerializeField] private Transform roomTarget;
    [SerializeField] private Animator shadeAnimator;
    [SerializeField] private UserBehaviour userBehaviour;
    [SerializeField] private TMP_Text CRT;
    [SerializeField] private TMP_Text[] levelsText;
    [SerializeField] private TMP_Text timeLeft;
    [SerializeField] private Animator toolTipAnimator;
    [SerializeField] private TMP_Text toolTipText;
    [SerializeField] private TMP_Text countdownText;
    [SerializeField] private GameObject[] tutorialScreens;

    private int currentLevel = 1;
    private STATE currentState = STATE.RUNNING;
    private float levelStartTime;
    private int currentTimeSet;
    private bool toolTipEnabled = false;
    private bool levelRunning = false;
    private bool completingLevel = false;
    private Stack<string> toolTips = new Stack<string>();

    private void Awake()
    {
        if(Instance != null && Instance != this) 
        {
            Destroy(gameObject);
            return;
        }
    
        Instance = this;
    }

    private void Start()
    {
        currentLevel = PlayerPrefs.GetInt("levelReached", 1);
        PlayerPrefs.Save();

        SoundBehaviour.Instance.PlayMusic();

        setCurrentLevel(currentLevel);

        runGame();
        updateDisplay();

        if(currentLevel > 1) removeTutorialScreens();
    }

    private void FixedUpdate()
    {
        if(!levelRunning) return;

        float timeTaken = Time.time - levelStartTime;

        int countdown = currentTimeSet - (int)timeTaken;
        countdownText.text = countdown.ToString();

        if(timeTaken >= (float)currentTimeSet) loadRoom();
    }

    private IEnumerator loadLevelRoutine()
    {
        loadShade();

        yield return new WaitForSeconds(0.75f);

        Transform spawn = getLevelSpawn();
        userBehaviour.resetMomentum();
        userBehaviour.transform.position = spawn.position + new Vector3(0f, 1f, 0f);
        userBehaviour.setCameraX(spawn.eulerAngles.y);

        yield return new WaitForSeconds(0.4f);
        
        unloadShade();
        
        levelStartTime = Time.time;
        levelRunning = true;
    }

    private IEnumerator loadRoomRoutine()
    {
        loadShade();

        yield return new WaitForSeconds(0.75f);

        countdownText.text = "";

        userBehaviour.resetMomentum();
        userBehaviour.transform.position = roomTarget.position + new Vector3(0f, 1f, 0f);

        userBehaviour.setCameraX(roomTarget.eulerAngles.y);

        yield return new WaitForSeconds(0.4f);

        unloadShade();

        completingLevel = false;
    }

    private IEnumerator displayToolTipRoutine()
    {
        toolTipEnabled = true;

        toolTipAnimator.SetBool("display", true);

        toolTipText.text = toolTips.Peek();
        toolTips.Pop();

        yield return new WaitForSeconds(3f);

        toolTipAnimator.SetBool("display", false);

        yield return new WaitForSeconds(0.5f);

        if(toolTips.Count > 0) 
        {
            StartCoroutine(displayToolTipRoutine());
        }else{
            toolTipEnabled = false;
        }
    }

    private void removeTutorialScreens()
    {
        for(int i = 0; i < tutorialScreens.Length; i++)
        {
            Destroy(tutorialScreens[i]);
        }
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
        updateDisplay();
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
        if(getTotalTimeLeft() < currentTimeSet) {
            //TELL THE PLAYER THAT THE TIME IS SET HIGHER THEN HE/SHE HAS LEFT
            addToolTip("The set time limit for this level exceeds your balance.");
            return;
        }

        StartCoroutine(loadLevelRoutine());
    }

    public void completeLevel(int completedLevel)
    {
        if(completingLevel) return;

        completingLevel = true;

        if(completedLevel < LevelTarget.Length && getLevelReached() < completedLevel + 1)
        {
            updateLevelReached(completedLevel + 1);

            if(completedLevel == 1) removeTutorialScreens();
        }

        PlayerPrefs.SetInt("set-time-" + completedLevel, currentTimeSet);
        PlayerPrefs.Save();

        float timeTaken = Time.time - levelStartTime;
        PlayerPrefs.SetFloat("level-" + completedLevel, timeTaken);
        LeaderBoardBehaviour.Instance.SubmitScore(completedLevel, timeTaken);

        addToolTip("You completed level " + completedLevel + " in " + ((int)(timeTaken * 100f) / 100f) + " seconds.");

        loadRoom();
    }

    public void loadRoom()
    {
        levelRunning = false;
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

    public int getTotalTimeLeft()
    {
        int usedTime = 0;
        for(int i = 1; i < 6; i++)
        {
            if(i != getCurrentLevel()) 
            {
                if(!PlayerPrefs.HasKey("set-time-" + i)) break;

                usedTime += PlayerPrefs.GetInt("set-time-" + i);
            }
        }

        return totalTimeLeft - usedTime;
    }

    public void setCurrentTimeSet(int value)
    {
        currentTimeSet = value;
    }

    public void updateDisplay()
    {
        for(int i = 0; i < 5; i++)
        {
            string timeSpent = PlayerPrefs.HasKey("set-time-" + (i + 1)) ? PlayerPrefs.GetInt("set-time-" + (i + 1)) + " seconds" : " — ";
            levelsText[i].text = "Level - " + (i + 1) + " | " + timeSpent;
        }

        timeLeft.text = "Time left: " + getTotalTimeLeft() + " seconds";
    }

    public void addToolTip(string message)
    {
        if(toolTips.Count >= 2) return;

        toolTips.Push(message);

        if(!toolTipEnabled) StartCoroutine(displayToolTipRoutine());
    }

    public bool isRunning()
    {
        return currentState == STATE.RUNNING;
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
