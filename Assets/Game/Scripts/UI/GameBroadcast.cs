using UnityEngine;
using TMPro;
using System.Collections;

public class GameBroadcast : MonoBehaviour
{
    [SerializeField] private TMP_Text broadcastText;
    [SerializeField] private CanvasGroup canvasGroup;

    private Coroutine broadcastCoroutine;

    private void Awake()
    {
        canvasGroup.alpha = 0f;
    }

    public void ShowMessage(string message)
    {
        if (broadcastCoroutine != null)
            StopCoroutine(broadcastCoroutine);

        broadcastCoroutine = StartCoroutine(DisplayMessage(message));
    }

    private IEnumerator DisplayMessage(string message)
    {
        broadcastText.text = message;
        canvasGroup.alpha = 1f;

        yield return new WaitForSeconds(2f);

        float elapsed = 0f;
        float fadeDuration = 0.5f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            canvasGroup.alpha = Mathf.Lerp(
                1f,
                0f,
                elapsed / fadeDuration
            );

            yield return null;
        }

        canvasGroup.alpha = 0f;
        broadcastCoroutine = null;
    }
}