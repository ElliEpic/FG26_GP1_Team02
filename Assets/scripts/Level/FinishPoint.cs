using UnityEngine;

public class FinishPoint : MonoBehaviour
{
    [SerializeField] private GameMenus menusScript;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && !other.isTrigger)
        {
            menusScript.GameOver(other.gameObject);
            AudioManager.Instance.PlayMusic("Win_Music", false);
        }
    }
}