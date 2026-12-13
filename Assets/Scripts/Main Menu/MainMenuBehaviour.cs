using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;

public class MainMenuBehaviour : MonoBehaviour
{

    [SerializeField] private Animator shadeAnimator;
    [SerializeField] private ScriptableRendererData rendererData;
    [SerializeField] private Transform[] buttons;
    [SerializeField] private float[] rotations;
    [SerializeField] private Transform knob;

    private ScriptableRendererFeature fullScreenPass;
    private float updateTime;
    private int currentIndex;
    private bool selectedButton;

    private void Awake()
    {
        fullScreenPass = rendererData.rendererFeatures.Find(feature => feature is FullScreenPassRendererFeature);
    }
    private void Start()
    {
        fullScreenPass.SetActive(false);
    }

    private void FixedUpdate()
    {
        if(!selectedButton && InputBehaviour.Instance.getEnterPressed()) 
        {
            selectedButton = true;

            switch(currentIndex)
            {
                case 0:
                    handlePlay();
                    break;
                case 1:
                    break;
                case 2:
                    break;
                case 3:
                    handleExit();
                    break;
            }
        } 

        if(updateTime >= 0.08f)
        {
            updateTime = 0f;

            Vector2 dir = InputBehaviour.Instance.getInputMoveVector2();
            int Y = -(int)dir.y;

            buttons[currentIndex].localScale = 1f * Vector3.one;

            currentIndex += Y;
            if(currentIndex < 0) currentIndex = 3;
            currentIndex = Mathf.Max(currentIndex % 4, 0);

            buttons[currentIndex].localScale = 1.05f * Vector3.one;

            knob.localEulerAngles = new Vector3(0f, 0f, rotations[currentIndex]);
        }

        updateTime += Time.fixedDeltaTime;
    }

    private IEnumerator loadGameRoutine()
    {
        shadeAnimator.SetBool("isLoading", true);

        yield return new WaitForSeconds(0.75f);

        
        SceneManager.LoadScene("GameScene");
        fullScreenPass.SetActive(true);
        
    }

    public void handlePlay()
    {
        StartCoroutine(loadGameRoutine());
    }

    public void handleSettings()
    {

    }

    public void handleCredits()
    {

    }

    public void handleExit()
    {
        Application.Quit();
    }
}
