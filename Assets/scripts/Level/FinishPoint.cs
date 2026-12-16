using System;
using UnityEngine;

public class FinishPoint : MonoBehaviour
{
    private GameMenus menusScript;

    private void Awake()
    {
        menusScript = FindObjectOfType<GameMenus>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && !other.isTrigger)
        {
            menusScript.GameOver(other.gameObject);
            AudioManager.Instance.PlayMusic("Win_Music", false);
        }
    }
    
    
}