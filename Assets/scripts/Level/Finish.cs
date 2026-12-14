using UnityEngine;

public class Finish : MonoBehaviour
{
    [SerializeField] private float gameSpeed = 1f;
    private WinMenu wMenu;

    void Start()
    {
        Time.timeScale = gameSpeed;
        wMenu = FindAnyObjectByType<WinMenu>();
        wMenu.gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider player)
    {
        if (player.CompareTag("Player"))
        {
            if (wMenu != null)
            {
                wMenu.gameObject.SetActive(true);
            }
            Time.timeScale = 0f;
        }
    }




}