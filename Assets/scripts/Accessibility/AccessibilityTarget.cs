using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Accessibility
{
    public class AccessibilityTarget : MonoBehaviour
    {
        [SerializeField] private RenderingLayerMask player1Layer;
        [SerializeField] private RenderingLayerMask player2Layer;
        [SerializeField] private RenderingLayerMask obstacleLayer;

        private void Start()
        {
            PlayerInput player = GetComponent<PlayerInput>();

            RenderingLayerMask renderingLayer = obstacleLayer;

            if (player != null)
            {
                if (player.playerIndex == 0)
                {
                    renderingLayer = player1Layer;
                }
                else if (player.playerIndex == 1)
                {
                    renderingLayer = player2Layer;
                }
            }

            foreach (MeshRenderer meshRenderer in GetComponentsInChildren<MeshRenderer>(true))
            {
                meshRenderer.renderingLayerMask = renderingLayer.value;
            }
        }
    }
}