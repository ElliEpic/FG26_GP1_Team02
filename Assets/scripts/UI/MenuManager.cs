using NUnit.Framework;
using TMPro;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class MenuManager : MonoBehaviour
{
    [SerializeField] string sceneName;
    [SerializeField] Canvas mainMenu;
    [SerializeField] TMP_Dropdown resolutionDropDown;
    [SerializeField] TMP_Dropdown graphicsDropdown;
    [SerializeField] private GameObject settingsButton;
    [SerializeField] private GameObject playerButton; 
    [SerializeField] Canvas playerCountMenu;
    private List<Resolution> resolutions = new List<Resolution>();

    void Start()
    {
        ResolutionDropDown();
        resolutionDropDown.onValueChanged.AddListener(SetResolution);

        graphicsDropdown.SetValueWithoutNotify(QualitySettings.GetQualityLevel());
        graphicsDropdown.onValueChanged.AddListener(index => QualitySettings.SetQualityLevel(index, true));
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
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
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
        mainMenu.enabled = true;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(settingsButton);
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