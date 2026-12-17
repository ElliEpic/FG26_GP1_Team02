using UnityEngine;
using System.Collections;

public class SceneFade : MonoBehaviour
{
    [SerializeField] private CanvasGroup screen;
    [SerializeField] private float duration = 1f;

    private IEnumerator Start()
    {
        yield return Fade(1f, 0f);
    }

    public IEnumerator FadeOut()
    {
        yield return Fade(0f, 1f);
    }

    private IEnumerator Fade(float from, float to)
    {
        screen.blocksRaycasts = true;
        screen.alpha = from;

        for (float time = 0f; time < duration;
             time += Time.unscaledDeltaTime)
        {
            screen.alpha = Mathf.Lerp(from, to, time / duration);
            yield return null;
        }

        screen.alpha = to;
        screen.blocksRaycasts = to > 0f;
    }
}
