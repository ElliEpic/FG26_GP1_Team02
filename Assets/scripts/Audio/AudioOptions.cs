using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

[RequireComponent(typeof(Slider))]
public class AudioOptions : MonoBehaviour
{
    public enum SliderType
    {
        Music,
        SFX
    }

    [SerializeField] private SliderType sliderType;
    private Slider slider;

    private void Awake() 
    {
        slider = GetComponent<Slider>();

    }

    private void OnEnable()
    {

        SyncFromAudioManager();
        slider.onValueChanged.AddListener(OnSliderValueChanged);
    }

    private void Start()
    {
        SyncFromAudioManager();
    }

    private void OnDisable()
    {
        if (slider != null)
            slider.onValueChanged.RemoveListener(OnSliderValueChanged);
    }

    private void SyncFromAudioManager()
    {
        if (AudioManager.Instance == null) return;

        switch (sliderType)
        {
            case SliderType.Music:
                slider.SetValueWithoutNotify(AudioManager.Instance.GetMusicVolume());
                break;
            case SliderType.SFX:
                slider.SetValueWithoutNotify(AudioManager.Instance.GetSFXVolume());
                break;
        }
    }


    private void OnSliderValueChanged(float value)
    {
        if (AudioManager.Instance == null) return;

        switch (sliderType)
        {
            case SliderType.Music:
                AudioManager.Instance.SetMusicVolume(value);
                break;
            case SliderType.SFX:
                AudioManager.Instance.SetSFXVolume(value);
                break;
        }
    }
}
