using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBoost : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField, Min(0)] private int boostsRemaining = 3;
    [SerializeField, Min(0f)] private float boostSpeed = 10f;
    [SerializeField, Min(0f)] private float boostDuration = 0.5f;
    [SerializeField, Min(0f)] private float cooldown = 5f;
    private InputAction boostAction;
    private float boostEndTime;
    private float nextBoostTime;

    internal float GetSpeedBonus()
    {
        if (isActiveAndEnabled && Time.time < boostEndTime)
        {
            return boostSpeed;
        }

        return 0f;
    }

    private void Awake()
    {
        if (inputActions == null || inputActions.FindAction("Player/Boost") == null)
        {
            Debug.Log("Assign the input action asset containing Player/Boost.");
            enabled = false;
            return;
        }

        boostAction = inputActions.FindAction("Player/Boost", true).Clone();
    }

    private void OnEnable()
    {
        boostAction?.Enable();
    }

    private void OnDisable()
    {
        boostAction?.Disable();
        boostEndTime = 0f;
    }

    private void OnDestroy()
    {
        boostAction?.Dispose();
    }

    private void Update()
    {
        if (boostAction.WasPressedThisFrame() && boostsRemaining > 0 && Time.time >= nextBoostTime)
        {
            boostsRemaining--;
            boostEndTime = Time.time + boostDuration;
            nextBoostTime = Time.time + cooldown;
        }
    }

    public void AddBoost()
    {
        boostsRemaining++;
    }
    
    public int GetBoostCount()
    {
        return boostsRemaining;
    }
}
