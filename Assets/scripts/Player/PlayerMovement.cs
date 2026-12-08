using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(Rigidbody), typeof(PlayerBoost), typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField, Min(0f)] public float moveSpeed = 30f;
    [SerializeField, Min(0f)] private float flySpeed = 25f;
    [SerializeField, Min(1f)] private float gravityMultiplier = 6f;
    [SerializeField, Min(1f)] private float knockbackRecovery = 60f;
    [SerializeField] private float collisionBounceBack = 1f;

    private Coroutine sabotageRoutine;

    private float speedMultiplier;
    private float jumppMultiplier;
    private Rigidbody body;
    private InputAction flyAction;
    private PlayerBoost boost;
 
    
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

        speedMultiplier = 1f;
        jumppMultiplier = 1f;
    }

    private void FixedUpdate()
    {
        Vector3 velocity = body.linearVelocity;
        velocity.x = Mathf.MoveTowards(velocity.x, (moveSpeed + boost.GetSpeedBonus()) * speedMultiplier,
            knockbackRecovery * Time.fixedDeltaTime);
        
        if (flyAction.IsPressed())
        {
            velocity.y = flySpeed * jumppMultiplier;
        }

        body.linearVelocity = velocity;
        // Unity applies normal gravity, this only adds the extra acceleration for this player.
        body.AddForce(Physics.gravity * (gravityMultiplier - 1f), ForceMode.Acceleration);
    }

    public void OnCollisionEnter(Collision collision)
    {
        
        if (!collision.gameObject.CompareTag("Player")) // Checks whether the other object, aka the other player, had the tag "Player" assigned to it
        {
            return; 
        }

        if (body == null)
        {
            return;
        }

        Vector3 pushDirection = (transform.position - collision.transform.position).normalized;
        if (body != null)
        {
            body.AddForce(pushDirection * collisionBounceBack, ForceMode.Impulse);
        }
        
        body.AddForce(pushDirection * collisionBounceBack, ForceMode.Impulse);
    }

    public void Sabotage()
    {
        if (sabotageRoutine != null) 
            StopCoroutine(sabotageRoutine);

        sabotageRoutine = StartCoroutine(Sabotaged());
    }

    public IEnumerator Sabotaged()
    {
        speedMultiplier = 0.75f;
        jumppMultiplier = 0.75f;

        yield return new WaitForSeconds(3f);

        speedMultiplier = 1f;
        jumppMultiplier = 1f;
        
        
    }
}
