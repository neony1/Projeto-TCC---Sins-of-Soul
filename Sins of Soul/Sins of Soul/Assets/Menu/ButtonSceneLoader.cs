using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class SimpleButtonSceneLoader : MonoBehaviour
{
    public Image fadeImage; // Uma Image preta cobrindo a tela (UI)
    public float fadeDuration = 1f; // Tempo que leva para escurecer

    // Essa função vai no botão
    public void OnButtonClick()
    {
        StartCoroutine(FadeAndLoad());
    }

    private IEnumerator FadeAndLoad()
    {
        fadeImage.gameObject.SetActive(true);
        fadeImage.color = new Color(0, 0, 0, 0); // Começa transparente

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            fadeImage.color = new Color(0, 0, 0, elapsed / fadeDuration);
            yield return null;
        }

        fadeImage.color = new Color(0, 0, 0, 1); // Fica totalmente preto
        SceneManager.LoadScene("Cena1"); // Carrega a Cena1
    }
}
