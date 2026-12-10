using UnityEngine;

public class FinishPoint : MonoBehaviour
{
    [SerializeField] private GameMenus menusScript;
    [SerializeField] private AudioClip winMusic;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && !other.isTrigger)
        {
            menusScript.GameOver(other.gameObject);
            AudioManager.Instance.PlayMusic(winMusic);
        }
    }
}
