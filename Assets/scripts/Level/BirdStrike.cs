using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class BirdStrike : MonoBehaviour
{
    [SerializeField] private SplitScreenManager splitScreen;

    [SerializeField] private Camera sharedCamera;
    [SerializeField] private Camera player1Camera;
    [SerializeField] private Camera player2Camera;
    private Camera gameCamera;

    [SerializeField] private Canvas canvas;

    [SerializeField] private GameObject birdStrikeWarning;
    [SerializeField] private GameObject birdFlock;
    private GameObject leadingPlayer;

    private Quaternion spawnRotation = Quaternion.Euler(0f, 180f, 0f);

    private float nextSpawnY;
    private float spawnChance = 0.2f; // Initially 20% chance, increases by 5% each time birds spawn

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameCamera = sharedCamera;

        StartCoroutine(SpawnBirds());

        birdStrikeWarning.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        PlayerInput player1 = PlayerInput.GetPlayerByIndex(0);
        PlayerInput player2 = PlayerInput.GetPlayerByIndex(1);

        if (player1 == null)
        {
            return;
        }

        // Determine the leading player based on their x position, the bird swarm will spawn in front of the leading player
        if (player2 == null)
        {
            leadingPlayer = player1.gameObject;

            return;
        }

        if (player2.transform.position.x < player1.transform.position.x)
        {
            leadingPlayer = player1.gameObject;
        }
        else
        {
            leadingPlayer = player2.gameObject;
        }

        if (splitScreen.isSplit && leadingPlayer == player1.gameObject)
        {
            gameCamera = player1Camera;
        }
        else if (splitScreen.isSplit && leadingPlayer == player2.gameObject)
        {
            gameCamera = player2Camera;
        }
    }

    private void LateUpdate()
    {
        // Keep the warning icon at the same screen height as the upcoming flock.
        // Done every frame since the camera can move or zoom while the warning is shown.
        if (!birdStrikeWarning.activeSelf || leadingPlayer == null)
        {
            return;
        }

        Vector3 iconPosition = birdStrikeWarning.transform.localPosition;
        iconPosition.y = WorldToCanvasY(GetSpawnPosition(nextSpawnY));
        birdStrikeWarning.transform.localPosition = iconPosition;
    }

    private IEnumerator SpawnBirds()
    {
        while (true) // spawnChance chance to spawn birds every 5 seconds
        {
            yield return new WaitForSeconds(5f);

            if (leadingPlayer == null)
            {
                continue;
            }

            float x = Random.Range(0f, 1f);
            if (x <= spawnChance)
            {
                nextSpawnY = Random.Range(10f, 40f);

                birdStrikeWarning.SetActive(true);
                yield return new WaitForSeconds(3f); // Wait for 3 seconds before spawning birds
                birdStrikeWarning.SetActive(false);

                Instantiate(birdFlock, GetSpawnPosition(nextSpawnY), spawnRotation);
                AudioManager.Instance.PlaySFX("Pigeon_Attack");
                spawnChance = Mathf.Clamp(spawnChance + 0.05f, 0f, 1f); // Increase spawn chance by 5% each time
                yield return new WaitForSeconds(0.5f); // Slight delay between each bird spawn
            }
        }
    }

    // Used by both the warning and the actual spawn, so they always agree on the position
    private Vector3 GetSpawnPosition(float y)
    {
        return new Vector3(leadingPlayer.transform.position.x + 150f, y, -4.25f);
    }

    private float WorldToCanvasY(Vector3 worldPosition)
    {
        Vector3 screenPoint = gameCamera.WorldToScreenPoint(worldPosition);

        Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)birdStrikeWarning.transform.parent, screenPoint, uiCamera, out Vector2 localPoint);

        return localPoint.y;
    }
}