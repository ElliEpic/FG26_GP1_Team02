using NUnit.Framework;
using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class MenuManager : MonoBehaviour
{
    [SerializeField] string sceneName;
    [SerializeField] Canvas mainMenu;
    [SerializeField] TMP_Dropdown resolutionDropDown;
    private List<Resolution> resolutions = new List<Resolution>();

    void Start()
    {
        ResolutionDropDown();
        resolutionDropDown.onValueChanged.AddListener(SetResolution);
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

    public void StartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }

    public void Settings()
    {
        mainMenu.enabled = false;

        int resolutionIndex = PlayerPrefs.GetInt("resolution");

        SetResolution(resolutionIndex);
    }

    public void Back()
    {
        mainMenu.enabled = true;
    }

    public void Quit()
    {
        Application.Quit();
    }
}