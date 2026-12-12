using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;

public class MainMenuBehaviour : MonoBehaviour
{

    [SerializeField] private Animator shadeAnimator;
    [SerializeField] private ScriptableRendererData rendererData;

    private ScriptableRendererFeature fullScreenPass;

    private void Awake()
    {
        fullScreenPass = rendererData.rendererFeatures
            .Find(feature => feature is FullScreenPassRendererFeature);

        if (fullScreenPass == null)
            Debug.LogError("Full Screen Pass not found!");
    }
    private void Start()
    {
        fullScreenPass.SetActive(false);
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
