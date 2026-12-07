using UnityEngine;

public class SplitScreenManager : MonoBehaviour
{
    [Header("Players")]
    [SerializeField] private Transform player1;
    [SerializeField] private Transform player2;
    
    [Header("Cameras")]
    [SerializeField] private Camera sharedCamera;
    [SerializeField] private Camera player1Camera;
    [SerializeField] private Camera player2Camera;

    [Header("Switching distances")]
    [SerializeField] private float splitDistance = 120f;
    [SerializeField] private float mergeDistance = 115f;

    [Header("Shared camera")]
    [SerializeField] private Vector3 sharedOffset = new Vector3(0f, 38f, -75f);
    [SerializeField] private float followSpeed = 5f;
    
    [Header("Individual cameras")]
    [SerializeField] private Vector3 individualOffset = new Vector3(0f, 38f, -75f);

    [Header("Progress UI")]
    [SerializeField] private RectTransform progressBarGroup;
    [SerializeField] private float sharedBarOffsetY = -40f;
    
    private bool _isSplit;
    
    private void Start()
    {
        sharedCamera.rect = new Rect(0f, 0f, 1f, 1f);
        player1Camera.rect = new Rect(0f, 0.5f, 1f, 0.5f);
        player2Camera.rect = new Rect(0f, 0f, 1f, 0.5f);

        sharedCamera.transform.localPosition = GetSharedPosition();
        SetSplit(false);
    }

    private void LateUpdate()
    {
        if (player1 != null && player2 != null)
        {
            float distance = Mathf.Abs(player1.localPosition.x - player2.localPosition.x);
            
            if (!_isSplit && distance > splitDistance)
            {
                SetSplit(true);
            }
            else if (_isSplit && distance < mergeDistance)
            {
                SetSplit(false);
            }
        }
        else if (_isSplit)
        {
            SetSplit(false);
        }
        
        float blend = 1f - Mathf.Exp(-followSpeed * Time.deltaTime);

        sharedCamera.transform.localPosition = Vector3.Lerp(sharedCamera.transform.localPosition, GetSharedPosition(), blend);

        if (player1 != null)
        {
            player1Camera.transform.localPosition = new Vector3(player1.localPosition.x + individualOffset.x, individualOffset.y, individualOffset.z);
        }

        if (player2 != null)
        {
            player2Camera.transform.localPosition = new Vector3(player2.localPosition.x + individualOffset.x, individualOffset.y, individualOffset.z);
        }
    }

    public void SetPlayer(Transform player, int playerIndex)
    {
        if (playerIndex == 0)
        {
            player1 = player;
        }
        
        if (playerIndex == 1)
        {
            player2 = player;
        }
    }
    
    private Vector3 GetSharedPosition()
    {
        float x = sharedCamera.transform.localPosition.x;
        
        if (player1 != null && player2 != null)
        {
            x = (player1.localPosition.x + player2.localPosition.x) * 0.5f;
        }
        else if (player1 != null)
        {
            x = player1.localPosition.x;
        }
        else if (player2 != null)
        {
            x = player2.localPosition.x;
        }
        else
        {
            return sharedCamera.transform.localPosition;
        }

        return new Vector3(x + sharedOffset.x, sharedOffset.y, sharedOffset.z);
    }

    private void SetSplit(bool split)
    {
        _isSplit = split;
        
        sharedCamera.enabled = !split;

        if (player1Camera != null)
        {
            player1Camera.enabled = split;
        }

        if (player2Camera != null)
        {
            player2Camera.enabled = split;
        }
        
        if (progressBarGroup != null)
        {
            Vector2 anchor = split ? new Vector2(0.5f, 0.5f) : new Vector2(0.5f, 1f); // Split: anchor to the screen center. Shared: anchor to the top center.
            
            progressBarGroup.anchorMin = anchor;
            progressBarGroup.anchorMax = anchor;
            
            progressBarGroup.anchoredPosition = new Vector2(0f, split ? 0f : sharedBarOffsetY); // Split: no vertical offset. Shared: offset from the top.
        }
        
    }
}
