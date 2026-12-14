using UnityEngine;
using System.Collections;

public class PlayerUnphased : MonoBehaviour
{
    [SerializeField] private Material transparentMaterial;
    [SerializeField] private float duration = 5f;
    
    private MeshRenderer[] playerRenderers;
    private Material[] originalMaterials;
    private Coroutine routine;
    private int normalLayer, unphasedLayer;

    void Awake()
    {
        playerRenderers = GetComponentsInChildren<MeshRenderer>(true);
        originalMaterials = new Material[playerRenderers.Length];
        normalLayer = LayerMask.NameToLayer("Player");
        unphasedLayer = LayerMask.NameToLayer("UnphasedLayer");
    }

    public void Activate()
    {
        if (routine != null) StopCoroutine(routine);
        else
        {
            for (int i = 0; i < playerRenderers.Length; i++)
            {
                originalMaterials[i] = playerRenderers[i].sharedMaterial;
            }
        }
        routine = StartCoroutine(Unphase());
        AudioManager.Instance.PlaySFX("Invisible");
    }

    private IEnumerator Unphase()
    {
        gameObject.layer = unphasedLayer;
        foreach (MeshRenderer playerRenderer in playerRenderers)
        {
            playerRenderer.material = transparentMaterial;
        }

        yield return new WaitForSeconds(duration);

        gameObject.layer = normalLayer;
        for (int i = 0; i < playerRenderers.Length; i++)
        {
            playerRenderers[i].sharedMaterial = originalMaterials[i];
        }
        routine = null;
    }
}
