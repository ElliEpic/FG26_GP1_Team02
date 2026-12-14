using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Game.Accessibility
{
    public class AccessibilityManager : MonoBehaviour
    {
        [SerializeField] private Volume grayscaleVolume;
        [SerializeField] private Toggle highContrastToggle;
        public static AccessibilityManager Instance { get; private set; }
        
        public bool HighContrast { get; private set; }

        private void Awake()
        {
            Instance = this;
            LoadSettings();
        }
        
        private void Start()
        {
            highContrastToggle.isOn = HighContrast;
        }

        public void SetHighContrast(bool enabled)
        {
            HighContrast = enabled;

            if (HighContrast)
            {
                grayscaleVolume.weight = 1f;
            }
            else
            {
                grayscaleVolume.weight = 0f;
            }
            
            SaveSettings();
        }
        
        private void LoadSettings()
        {
            SetHighContrast(PlayerPrefs.GetInt("Accessibility.HighContrast", 0) == 1);
        }

        private void SaveSettings()
        {
            PlayerPrefs.SetInt("Accessibility.HighContrast", System.Convert.ToInt32(HighContrast));
            PlayerPrefs.Save();
        }
    }
}