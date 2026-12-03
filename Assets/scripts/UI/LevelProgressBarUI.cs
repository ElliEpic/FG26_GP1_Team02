using UnityEngine;

public class LevelProgressBarUI : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform finishPoint;
    [SerializeField] private UnityEngine.UI.Slider slider;

    private void Awake()
    {
        if (player == null || startPoint == null || finishPoint == null || slider == null)
        {
            Debug.Log("Assign the player, start point, finish point and slider.");
            enabled = false;
        }
    }

    private void Update()
    {
        slider.value = Mathf.InverseLerp(startPoint.position.x, finishPoint.position.x, player.position.x);
    }
}
