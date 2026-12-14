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
    [SerializeField] private float collisionBounceBack = 10f;
    private float groundCheckDistance = 2.5f;

    private Collider collider;

    private Animator animator;

    private Coroutine sabotageRoutine;
    private Coroutine stunRoutine;

    private float speedMultiplier;
    private float jumpMultiplier;
    private float speedIncreaseMultiplier;
    private Rigidbody body;
    private InputAction flyAction;
    private PlayerBoost boost;
    
    
    [SerializeField, Min(0f)]
    private float obstacleHitCooldown = 1f; 
    private float nextObstacleHitTime;
    public float cooldownTime = 1f;
    private bool inCoolDown;
    
    private IEnumerator CoolDown()
    {
        inCoolDown = true;
        AudioManager.Instance.PlaySFX("Wing_Flap");
        yield return new WaitForSeconds(cooldownTime);
        inCoolDown = false;
    }

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        boost = GetComponent<PlayerBoost>();
        animator = GetComponent<Animator>();
        collider = GetComponent<Collider>();
        body.freezeRotation = true;
        body.useGravity = true;
    }

    private void Start()
    {
        flyAction = GetComponent<PlayerInput>().actions.FindAction("Player/Fly", true);

        speedMultiplier = 1f;
        jumpMultiplier = 1f;
        speedIncreaseMultiplier = 1f;
    }

    private void FixedUpdate()
    {
        Vector3 velocity = body.linearVelocity;
        velocity.x = Mathf.MoveTowards(velocity.x, (moveSpeed + boost.GetSpeedBonus()) * speedMultiplier * speedIncreaseMultiplier, knockbackRecovery * Time.fixedDeltaTime);
        
        animator.SetBool("isFlight", flyAction.IsPressed());
        if (flyAction.IsPressed())
        {
            velocity.y = flySpeed * jumpMultiplier;
            if (!inCoolDown)
            {
                StartCoroutine(CoolDown());
            }
        }

        body.linearVelocity = velocity;
        // Unity applies normal gravity, this only adds the extra acceleration for this player.
        body.AddForce(Physics.gravity * (gravityMultiplier - 1f), ForceMode.Acceleration);

        if (IsGrounded())
            gravityMultiplier = 1f;
        else
            gravityMultiplier = 27.5f;
    }

    private void Update()
    {
        // Increases players speed over time, resets when the player hits an obstacle.
        speedIncreaseMultiplier = Mathf.Clamp(speedIncreaseMultiplier + Time.deltaTime * 0.1f, 1f, 5f);
    }

    private bool IsGrounded()
    {
        float distance = collider.bounds.extents.y + groundCheckDistance;
        return Physics.Raycast(transform.position, Vector3.down, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }

    public void OnCollisionEnter(Collision collision)
    {
        Obstacles obstacle = collision.collider.GetComponentInParent<Obstacles>();

        if (obstacle != null)
        {
            if (Time.time >= nextObstacleHitTime)
            {
                speedIncreaseMultiplier = 1f;

                // Block additional hits immediately, including this physics step.
                nextObstacleHitTime = Time.time + obstacleHitCooldown;
                obstacle.ApplyHit(this);
            }

            return;
        }
        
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
    }

    
    public void Sabotage()
    {
        if (sabotageRoutine != null)
        {
            StopCoroutine(sabotageRoutine);
        }

        sabotageRoutine = StartCoroutine(Sabotaged());
    }

    private IEnumerator Sabotaged()
    {
        speedMultiplier = 0.75f;
        jumpMultiplier = 0.75f;

        yield return new WaitForSeconds(3f);

        speedMultiplier = 1f;
        jumpMultiplier = 1f;
    }

    public void Stun()
    {
        if (stunRoutine != null) // If the player is already stunned, nothing happens
        {
            return;
        }

        stunRoutine = StartCoroutine(Stunned());
    }

    private IEnumerator Stunned()
    {
        var previous = body.constraints;
        body.constraints |= RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionY;

        yield return new WaitForSeconds(1.5f);

        speedIncreaseMultiplier = 1f;

        body.constraints = previous;

        stunRoutine = null;
    }
}
