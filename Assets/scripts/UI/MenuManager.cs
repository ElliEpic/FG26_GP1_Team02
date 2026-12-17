using NUnit.Framework;
using TMPro;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] string sceneName;
    [SerializeField] Canvas mainMenu;
    [SerializeField] TMP_Dropdown resolutionDropDown;
    [SerializeField] TMP_Dropdown graphicsDropdown;
    [SerializeField] private GameObject settingsButton;
    [SerializeField] private GameObject playerButton; 
    [SerializeField] GameObject mainMenuButton;
    [SerializeField] Canvas playerCountMenu;
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private Slider loadingBar;
    [SerializeField] private SceneFade sceneFade;
    
    private List<Resolution> resolutions = new List<Resolution>();
    private AsyncOperation sceneLoad;
    private bool startingGame;
    
    void Start()
    {
        ResolutionDropDown();
        resolutionDropDown.onValueChanged.AddListener(SetResolution);

        QualitySettings.SetQualityLevel(PlayerPrefs.GetInt("quality", QualitySettings.GetQualityLevel()), true);

        graphicsDropdown.SetValueWithoutNotify(QualitySettings.GetQualityLevel());
        graphicsDropdown.onValueChanged.AddListener(index => QualitySettings.SetQualityLevel(index, true));
        
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            loadingPanel.SetActive(false);

            sceneLoad = SceneManager.LoadSceneAsync(sceneName);
            sceneLoad.allowSceneActivation = false;
        }
    }
    
    void ResolutionDropDown()
    {
        resolutions.Clear();
        List<string> options = new List<string>();

        foreach (Resolution res in Screen.resolutions) 
        {
            if (resolutions.Exists(r => r.width == res.width && r.height == res.height)) continue;

            resolutions.Add(res);
            options.Add(res.width + " x " + res.height);
        }

        resolutionDropDown.ClearOptions();
        resolutionDropDown.AddOptions(options);
    }

    public void SetResolution(int index)
    {
        Resolution res = resolutions[index];
        Screen.SetResolution(res.width, res.height, Screen.fullScreen);
        resolutionDropDown.value = index;

        PlayerPrefs.SetInt("resolution", index);
    }

    public void SetQuality(string levelName)
    {
        int index = System.Array.IndexOf(QualitySettings.names, levelName);
        if (index >= 0)
            QualitySettings.SetQualityLevel(index, true);
        else
            Debug.LogWarning("Balls");
    }

    public void StartGameWithPlayerCount(int playerCount)
    {
        if (ControllerAssignmentManager.Instance == null)
        {
            return;
        }

        if (!ControllerAssignmentManager.Instance.TryPrepareGame(playerCount))
        {
            return;
        }

        StartGame();
    }
    
   public void StartGame()
    {
        //UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        
        if (startingGame) return;

        startingGame = true;
        loadingPanel.SetActive(true);
        StartCoroutine(ShowLoading());
    } 

    private IEnumerator ShowLoading()
    {
        while (sceneLoad.progress < 0.9f)
        {
            loadingBar.value = sceneLoad.progress / 0.9f;
            yield return null;
        }

        loadingBar.value = 1f;
        yield return sceneFade.FadeOut();
        sceneLoad.allowSceneActivation = true;
        
    }

    public void Settings()
    {
        mainMenu.enabled = false;

        int resolutionIndex = PlayerPrefs.GetInt("resolution");

        SetResolution(resolutionIndex);
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(resolutionDropDown.gameObject);
    }

    public void Back()
    {
        mainMenu.gameObject.SetActive(true);
        mainMenu.enabled = true;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(mainMenuButton);

        PlayerPrefs.SetInt("quality", QualitySettings.GetQualityLevel());
        PlayerPrefs.Save();
    }

    public void PlayerSelection()
    {
        mainMenu.gameObject.SetActive(false);
        playerCountMenu.gameObject.SetActive(true);

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(playerButton);
    }

    public void Quit()
    {
        Application.Quit();
    }

   
}