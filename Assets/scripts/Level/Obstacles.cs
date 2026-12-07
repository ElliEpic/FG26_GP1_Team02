using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Obstacles : MonoBehaviour
{
    [SerializeField] private float invisibilityDuration = 1f;
    [SerializeField] private float invisibilityTimer = 2f;
    [SerializeField] private float pushBackStrength = 45;
    private MeshRenderer playerMesh; 
    private GameObject player;
    [SerializeField] private float blinkInterval = 0.15f;
    private float _blinkTimer;

    private PlayerMovement _movement;
    
    private bool _isInvisible;
    private bool _isVisible = true;

  
    
    private void Update()
    {
        // Invisibility timer
        if (_isInvisible)
        {
            invisibilityTimer -= Time.deltaTime;
            _blinkTimer -= Time.deltaTime;

            if (_blinkTimer <= 0f)
            {
                _isVisible = !_isVisible;
                playerMesh.enabled = _isVisible;

                _blinkTimer = blinkInterval;
            }

            if (invisibilityTimer <= 0f)
            {
                EndImmunity();
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        PlayerMovement movement = collision.gameObject.GetComponent<PlayerMovement>();
        

       if (movement == null)
        {
            return;
        }
  
        _movement = movement;
        player = movement.gameObject;
        playerMesh = player.GetComponentInChildren<MeshRenderer>();

        Rigidbody body = player.GetComponent<Rigidbody>();
        
        body.AddForce(Vector3.left * (body.linearVelocity.x + pushBackStrength) * body.mass, ForceMode.Impulse);
        StartImmunity();
        
        

    }

    // Start immunity while invisible
    void StartImmunity()
    {
        _isInvisible = true;
        invisibilityTimer = invisibilityDuration;
        _blinkTimer = blinkInterval;

        // Visible
        _isVisible = true;
        playerMesh.enabled = true;
        
    }

    void EndImmunity()
    {
        _isInvisible = false;
        invisibilityTimer = 0f;

        // The player is visible again
        _isVisible = true;
        playerMesh.enabled = true;
    }
    
}
