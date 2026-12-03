using System;
using UnityEngine;

public class Obstacles : MonoBehaviour
{
    [SerializeField] private float invisibilityDuration = 1f;
    [SerializeField] private float invisibilityTimer = 2f;
    [SerializeField] private float pushBackStrength = 10f;
    [SerializeField] private MeshRenderer playerMesh;
    [SerializeField] private Collider playerCollider;
    [SerializeField] private GameObject player;

    [SerializeField] private float blinkInterval = 0.15f;
    private float _blinkTimer;

    private PlayerMovement _movement;
    
    private bool _isInvisible;
    private bool _isVisible = true;

    private void Start()
    {
        _movement = player.GetComponent<PlayerMovement>();
    }
    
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
        if (collision.gameObject == player)
        {
            _movement.pushBackSpeed = pushBackStrength;

            StartImmunity();
            //gameObject.GetComponent<Collider>().enabled = false;
        }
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
