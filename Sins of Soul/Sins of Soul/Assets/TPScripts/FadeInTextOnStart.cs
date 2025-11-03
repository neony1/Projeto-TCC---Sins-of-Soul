using UnityEngine;
using TMPro;
using System.Collections;

public class FadeInTextOnTrigger : MonoBehaviour
{
    public TextMeshProUGUI fadeText; // arraste o texto aqui
    public string mensagem = "Prepare-se para o desafio...";
    public float delay = 0.3f;       // atraso antes de aparecer
    public float fadeDuration = 1f;  // tempo do fade

    // Chame esta função quando a transição de cena começar
    public IEnumerator ShowText()
    {
        if (fadeText != null)
        {
            fadeText.text = mensagem;
            fadeText.alpha = 0f; // invisível no início

            // Delay antes de aparecer
            yield return new WaitForSeconds(delay);

            float timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                fadeText.alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);
                yield return null;
            }

            fadeText.alpha = 1f; // garante que termine em 100%
        }
    }
}
