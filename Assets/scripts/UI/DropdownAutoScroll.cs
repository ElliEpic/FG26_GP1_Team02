using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DropdownAutoScroll : MonoBehaviour
{
    void Update()
    {
        ScrollRect scroll = GetComponent<ScrollRect>();
        Toggle[] options = scroll.content.GetComponentsInChildren<Toggle>();

        for (int i = 0; i < options.Length; i++)
        {
            if (EventSystem.current.currentSelectedGameObject == options[i].gameObject && options.Length > 1)
            {
                scroll.verticalNormalizedPosition = 1f - (float)i / (options.Length - 1);
            }
        }
    }
}
