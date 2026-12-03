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
    [SerializeField] private float splitDistance = 12f;
    [SerializeField] private float mergeDistance = 10f;

    [Header("Shared camera")]
    [SerializeField] private Vector3 sharedOffset = new Vector3(0f, 10f, -10f);
    [SerializeField] private float followSpeed = 5f;
    
    private bool _isSplit;
    
    private void Start()
    {
        player1Camera.rect = new Rect(0f, 0.5f, 1f, 0.5f);
        player2Camera.rect = new Rect(0f, 0f, 1f, 0.5f);
        sharedCamera.rect = new Rect(0f, 0f, 1f, 1f);

        sharedCamera.transform.position = GetSharedPosition();
        SetSplit(false);
    }

    private void LateUpdate()
    {
        float distance = Vector3.Distance(player1.position, player2.position);
        
        if (!_isSplit && distance > splitDistance)
        {
            SetSplit(true);
        }
        else if (_isSplit && distance < mergeDistance)
        {
            SetSplit(false);
        }
        
        float blend = 1f - Mathf.Exp(-followSpeed * Time.deltaTime);

        sharedCamera.transform.position = Vector3.Lerp(sharedCamera.transform.position, GetSharedPosition(), blend);
    }

    private Vector3 GetSharedPosition()
    {
        Vector3 midpoint = (player1.position + player2.position) * 0.5f;
        return midpoint + sharedOffset;
    }

    private void SetSplit(bool split)
    {
        _isSplit = split;

        sharedCamera.enabled = !split;
        player1Camera.enabled = split;
        player2Camera.enabled = split;
    }
}
