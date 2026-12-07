using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class LevelProgressBarUI : MonoBehaviour
{
    [SerializeField] private int playerIndex; // "0 = Player 1" | "1 = Player 2"
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform finishPoint;
    [SerializeField] private UnityEngine.UI.Slider slider;

    private Transform _player;
    
    private void Awake()
    {
        if (startPoint == null || finishPoint == null || slider == null || slider.handleRect == null)
        {
            Debug.Log("Assign start, finish, slider and its handle.", this);
            enabled = false;
            return;
        }

        slider.value = 0f;
        slider.handleRect.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (_player == null)
        {
            PlayerInput input = PlayerInput.GetPlayerByIndex(playerIndex);

            if (input == null)
            {
                return;
            }

            _player = input.transform;
            slider.handleRect.gameObject.SetActive(true);
        }
        
        slider.value = Mathf.InverseLerp(startPoint.position.x, finishPoint.position.x, _player.position.x);
    }
}
