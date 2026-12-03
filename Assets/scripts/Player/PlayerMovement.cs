using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(PlayerBoost), typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    
    [SerializeField, Min(0f)] public float moveSpeed = 30f;
    [SerializeField, Min(0f)] private float flySpeed = 25f;
    [SerializeField, Min(1f)] private float gravityMultiplier = 6f;
    [SerializeField, Min(1f)] private float knockbackRecovery = 60f;
    private Rigidbody body;
    private InputAction flyAction;
    private PlayerBoost boost;
    public float pushBackSpeed;
 
    
    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        boost = GetComponent<PlayerBoost>();
        body.freezeRotation = true;
        body.useGravity = true;
        
    }

    private void Start()
    {
        flyAction = GetComponent<PlayerInput>().actions.FindAction("Player/Fly", true); 
    }

    private void OnEnable()
    {
        flyAction?.Enable();
    }

    private void OnDisable()
    {
        flyAction?.Disable();
    }

    private void OnDestroy()
    {
        flyAction?.Dispose();
    }
    
    private void FixedUpdate()
    {
        Vector3 velocity = body.linearVelocity;
        velocity.x = moveSpeed + boost.GetSpeedBonus();

        if (pushBackSpeed > 0f)
        {
            velocity.x = -pushBackSpeed;
            pushBackSpeed = Mathf.MoveTowards(pushBackSpeed, 0f, knockbackRecovery * Time.fixedDeltaTime);
        }
        
        if (flyAction.IsPressed())
        {
            velocity.y = flySpeed;
        }

        body.linearVelocity = velocity;
        // Unity applies normal gravity, this only adds the extra acceleration for this player.
        body.AddForce(Physics.gravity * (gravityMultiplier - 1f), ForceMode.Acceleration);
    }
}
