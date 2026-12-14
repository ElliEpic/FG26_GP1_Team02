using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Obstacles : MonoBehaviour
{
    [SerializeField] private float invisibilityDuration = 1f;
    [SerializeField] private float invisibilityTimer = 2f;
    [SerializeField] private float pushBackStrength = 45;
    [SerializeField] private float blinkInterval = 0.15f;
    private PlayerMovement _movement;
    private MeshRenderer playerMesh; 
    private GameObject player;
    private float _blinkTimer;

    
    private bool _isInvisible;
    private bool _isVisible = true;

    private void Awake()
    {
        foreach (Transform child in GetComponentsInChildren<Transform>(true)) // Assigns the "Obstacle" as the layer on the GameObject root and its children on runtime.
        {
            child.gameObject.layer = LayerMask.NameToLayer("Obstacle");
        }
        
        foreach (MeshRenderer meshRenderer in GetComponentsInChildren<MeshRenderer>(true)) // Assigns the "Default" and "HC_Obstacle" as the rendering layer on the GameObjects root MeshRenderer and its children MeshRenderer on runtime.
        {
            meshRenderer.renderingLayerMask = RenderingLayerMask.GetMask("Default", "HC_Obstacle");
        }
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
    
    public void ApplyHit(PlayerMovement movement)
    {
        _movement = movement;
        player = movement.gameObject;
        playerMesh = player.GetComponentInChildren<MeshRenderer>();

        Rigidbody body = player.GetComponent<Rigidbody>();

        body.AddForce(
            Vector3.left *
            (body.linearVelocity.x + pushBackStrength) *
            body.mass,
            ForceMode.Impulse
        );
        AudioManager.Instance.PlayRandomPitchSFX("Collision");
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
