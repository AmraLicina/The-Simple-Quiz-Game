using System.Collections;
using UnityEngine;
using TMPro;

public class Typewriter : MonoBehaviour
{
    public TMP_Text textComponent;
    public float delay = 0.05f;

    private Coroutine currentRoutine;

    public void Show(string message)
    {
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        currentRoutine = StartCoroutine(TypeText(message));
    }

    private IEnumerator TypeText(string message)
    {
        textComponent.text = message;
        textComponent.maxVisibleCharacters = 0;

        textComponent.ForceMeshUpdate();
        int total = textComponent.textInfo.characterCount;

        for (int i = 0; i <= total; i++)
        {
            textComponent.maxVisibleCharacters = i;
            yield return new WaitForSeconds(delay);
        }

        currentRoutine = null;
    }
}
