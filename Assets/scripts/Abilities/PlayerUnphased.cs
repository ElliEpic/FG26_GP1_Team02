using UnityEngine;
using System.Collections;

public class PlayerUnphased : MonoBehaviour
{
    [SerializeField] private Renderer playerRenderer;
    [SerializeField] private Material transparentMaterial;
    [SerializeField] private float duration = 5f;

    private Material originalMaterial;
    private Coroutine routine;
    private int normalLayer, unphasedLayer;

    void Awake()
    {
        originalMaterial = playerRenderer.sharedMaterial;
        normalLayer = LayerMask.NameToLayer("Player");
        unphasedLayer = LayerMask.NameToLayer("UnphasedLayer");
    }

    public void Activate()
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(Unphase());
        AudioManager.Instance.PlaySFX("Invisible");
    }

    private IEnumerator Unphase()
    {
        gameObject.layer = unphasedLayer;
        playerRenderer.material = transparentMaterial;

        yield return new WaitForSeconds(duration);

        gameObject.layer = normalLayer;
        playerRenderer.sharedMaterial = originalMaterial;
        routine = null;
    }
}
