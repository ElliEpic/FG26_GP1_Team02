using UnityEngine;
using UnityEngine.InputSystem;

public class LevelProgressBarUI : MonoBehaviour
{
    [SerializeField] private int playerIndex; // "0 = Player 1" | "1 = Player 2"
    [SerializeField] private Transform startPoint;
    [SerializeField] private UnityEngine.UI.Slider slider;

    private Transform finishPoint;
    private Transform player;
    
    private void Start()
    {
        FinishPoint finish = FindAnyObjectByType<FinishPoint>();
        if (finish != null)
        {
            finishPoint = finish.transform;
        }

        if (startPoint == null || finishPoint == null || slider == null || slider.handleRect == null)
        {
            Debug.Log("Assign start, slider and its handle. Ensure the scene has a object with FinishPoint script on it.", this);
            enabled = false;
            return;
        }

        slider.value = 0f;
        slider.handleRect.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (player == null)
        {
            PlayerInput input = PlayerInput.GetPlayerByIndex(playerIndex);

            if (input == null)
            {
                return;
            }

            player = input.transform;
            slider.handleRect.gameObject.SetActive(true);
        }
        
        slider.value = Mathf.InverseLerp(startPoint.position.x, finishPoint.position.x, player.position.x);
    }
}
