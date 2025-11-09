using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuButtonLoader : MonoBehaviour
{
    public Image fadeImage; // A Image preta que cobre a tela
    public float fadeDuration = 1f; // Tempo do fade

    private void Start()
    {
        // Deixa o fade transparente e sem bloquear clique no início
        fadeImage.gameObject.SetActive(true);
        fadeImage.color = new Color(0, 0, 0, 0);
        fadeImage.raycastTarget = false;
    }

    // Função para colocar no OnClick do botão
    public void OnButtonClick()
    {
        StartCoroutine(FadeAndLoad());
    }

    private IEnumerator FadeAndLoad()
    {
        // Ativa bloqueio de clique durante o fade
        fadeImage.raycastTarget = true;

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsed / fadeDuration);
            fadeImage.color = new Color(0, 0, 0, alpha);
            yield return null;
        }

        // Garante que ficou totalmente preto
        fadeImage.color = new Color(0, 0, 0, 1);

        // Carrega a Cena1
        SceneManager.LoadScene("Cena1");
    }
}
