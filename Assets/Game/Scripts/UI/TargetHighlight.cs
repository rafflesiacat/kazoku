using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TargetHighlight : MonoBehaviour
{
    [Header("Target Highlight")]
    [SerializeField] private Outline targetOutline;

    [SerializeField] private Color highlightColor = Color.red;

    [SerializeField] private float fadeDuration = 0.2f;

    private Coroutine fadeCoroutine;

    private void Awake()
    {
        targetOutline.effectColor = new Color(
            highlightColor.r,
            highlightColor.g,
            highlightColor.b,
            0f
        );

        targetOutline.enabled = false;
    }

    public void ShowHighlight()
    {
        StartFade(1f);
    }

    public void HideHighlight()
    {
        StartFade(0f);
    }

    private void StartFade(float targetAlpha)
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }

        fadeCoroutine = StartCoroutine(
            FadeHighlight(targetAlpha)
        );
    }

    private IEnumerator FadeHighlight(float targetAlpha)
    {
        targetOutline.enabled = true;

        float startAlpha = targetOutline.effectColor.a;
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;

            float alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                elapsedTime / fadeDuration
            );

            targetOutline.effectColor = new Color(
                highlightColor.r,
                highlightColor.g,
                highlightColor.b,
                alpha
            );

            yield return null;
        }

        targetOutline.effectColor = new Color(
            highlightColor.r,
            highlightColor.g,
            highlightColor.b,
            targetAlpha
        );

        targetOutline.enabled = targetAlpha > 0f;

        fadeCoroutine = null;
    }
}
