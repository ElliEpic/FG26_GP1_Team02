using UnityEngine;
using UnityEngine.Serialization;

public class SplitScreenManager : MonoBehaviour
{
    [Header("Players")]
    [SerializeField] private Transform player1;
    [SerializeField] private Transform player2;
    
    [Header("Cameras")]
    [SerializeField] private Camera sharedCamera;
    [SerializeField] private Camera player1Camera;
    [SerializeField] private Camera player2Camera;

    [Header("Canvas")]
    [SerializeField] private Canvas canvas1;
    [SerializeField] private Canvas canvas2;

    [Header("Switching distances")]
    [SerializeField] private float splitDistance = 100f;
    [SerializeField] private float mergeDistance = 90f;

    [Header("Shared camera")]
    [SerializeField] private Vector3 sharedOffset = new Vector3(12f, 0f, 5f);
    [SerializeField] private float followSpeed = 5f;
    
    [Header("Individual cameras")]
    [SerializeField] private Vector3 individualOffset = new Vector3(10f, 0f, 5f);

    [Header("Progress UI")]
    [SerializeField] private RectTransform progressBarGroup;
    [SerializeField] private float sharedBarOffsetY = -40f;
    
    [Header("Transition")]
    [SerializeField] private float transitionDuration = 0.5f;

    private float _splitBlend;
    
    public bool isSplit; // Target state, the visual transition MAY still be in progress tho.
    
    private void Start()
    {
        sharedCamera.rect = new Rect(0f, 0f, 1f, 1f);
        player1Camera.rect = new Rect(0f, 0.5f, 1f, 0.5f);
        player2Camera.rect = new Rect(0f, 0f, 1f, 0.5f);

        sharedCamera.transform.localPosition = GetSharedPosition();
        //SetSplit(false);
        //UpdateSplitVisuals(0f);
        
        var controllerManager = ControllerAssignmentManager.Instance;
        SetSplit(controllerManager != null && controllerManager.SelectedPlayerCount == 2);

        _splitBlend = isSplit ? 1f : 0f;
        UpdateSplitVisuals(_splitBlend);
    }

    private void LateUpdate()
    {
        //CheckSplitDistance();
        
        float blend = 1f - Mathf.Exp(-followSpeed * Time.deltaTime);

        sharedCamera.transform.localPosition = Vector3.Lerp(sharedCamera.transform.localPosition, GetSharedPosition(), blend);

        // Move toward shared (0) or split (1).
        _splitBlend = Mathf.MoveTowards(_splitBlend, isSplit ? 1f : 0f, Time.deltaTime / Mathf.Max(transitionDuration, 0.01f));

        float transition = Mathf.SmoothStep(0f, 1f, _splitBlend); // Ease the start and end of the transition.

        UpdatePlayerCamera(player1Camera, player1, transition);
        UpdatePlayerCamera(player2Camera, player2, transition);
        
        UpdateSplitVisuals(transition);
    }

    private void CheckSplitDistance()
    {
        if (player1 == null || player2 == null)
        {
            SetSplit(false);
            return;
        }

        
        float playerDistance = Mathf.Abs(player1.localPosition.x - player2.localPosition.x);
        bool shouldSplit = isSplit ? playerDistance >= mergeDistance : playerDistance > splitDistance; // Separate split and merge distances prevent repeated switching near the boundary.
        SetSplit(shouldSplit);
    }
    
    private void UpdatePlayerCamera(Camera playerCamera, Transform player, float transition)
    {
        if (player != null && playerCamera != null)
        {
            Vector3 target = new Vector3(player.localPosition.x + individualOffset.x, individualOffset.y, individualOffset.z);
            playerCamera.transform.localPosition = Vector3.Lerp(sharedCamera.transform.localPosition, target, transition);
        }
    }
    
    public void SetPlayer(Transform player, int playerIndex)
    {
        if (playerIndex == 0)
        {
            player1 = player;
        }
        else if (playerIndex == 1)
        {
            player2 = player;
        }
    }
    
    private Vector3 GetSharedPosition()
    {
        if (player1 == null && player2 == null)
        {
            return sharedCamera.transform.localPosition;
        }

        Transform availablePlayer = player1 != null ? player1 : player2;
        float sharedTargetX = availablePlayer.localPosition.x;

        if (player1 != null && player2 != null)
        {
            sharedTargetX = (player1.localPosition.x + player2.localPosition.x) * 0.5f;
        }

        return new Vector3(sharedTargetX + sharedOffset.x, sharedOffset.y, sharedOffset.z);
    }

    private void SetSplit(bool split)
    {
        isSplit = split;
    }
    
    private void UpdateSplitVisuals(float transition)
    {
        bool transitioningOrSplit = transition > 0f;
        float bottomHeight = transition * 0.5f;

        sharedCamera.enabled = !transitioningOrSplit;
        
        if (player1Camera != null)
        {
            player1Camera.enabled = transitioningOrSplit;
            player1Camera.rect = new Rect(0f, bottomHeight, 1f, 1f - bottomHeight); // We start in full-screen and shrinks toward the top half.
        }

        if (player2Camera != null)
        {
            player2Camera.enabled = transitioningOrSplit;
            player2Camera.rect = new Rect(0f, 0f, 1f, bottomHeight); // We grow from the bottom edge toward the bottom half.
        }

        if (canvas1 != null)
        {
            canvas1.enabled = transitioningOrSplit;
        }

        if (canvas2 != null)
        {
            canvas2.enabled = transitioningOrSplit;
        }
        
        UpdateProgressBar(transition);
    }

    private void UpdateProgressBar(float transition)
    {
        if (progressBarGroup != null)
        {
            Vector2 anchor = Vector2.Lerp(new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), transition); // Move the progress bar from the top center to the screen center.

            progressBarGroup.anchorMin = anchor;
            progressBarGroup.anchorMax = anchor;

            progressBarGroup.anchoredPosition = new Vector2(0f, Mathf.Lerp(sharedBarOffsetY, 0f, transition));
        }
    }
}
