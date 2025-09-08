using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using Unity.VisualScripting.FullSerializer;
using System;

public class ScreenFade : MonoBehaviour
{
    public Image fadeImage;
    public float fadeDuration = 0.5f; // tempo do fade

    void Start()
    {
        SetAlpha(0); // começa transparente
    }

    public IEnumerator FadeOutIn(float waitTime = 1f)
    {
        // Escurece
        yield return StartCoroutine(Fade(1));
        yield return new WaitForSeconds(waitTime);
    }

    private IEnumerator Fade(float targetAlpha)
    {
        float startAlpha = fadeImage.color.a;
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, targetAlpha, timer / fadeDuration);
            SetAlpha(alpha);
            yield return null;
        }

        SetAlpha(targetAlpha);
    }

    private void SetAlpha(float alpha)
    {
        Color c = fadeImage.color;
        c.a = alpha;
        fadeImage.color = c;
    }
}

