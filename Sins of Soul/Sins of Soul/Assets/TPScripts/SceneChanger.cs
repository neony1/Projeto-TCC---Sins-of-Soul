using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // se usar TextMeshPro

public class SceneChanger : MonoBehaviour
{
    public string nomeCena = "Cena2Boss"; // nome da cena de destino
    public ScreenFade screenFade;         // arraste o FadeImage (com script ScreenFade) aqui
    public TextMeshProUGUI fadeText;      // texto que vai aparecer durante o fade
    public float textoDelay = 0.5f;       // atraso antes do texto começar a aparecer

    private void Start()
    {
        if (fadeText != null)
        {
            fadeText.alpha = 0f; // garante que comece invisível
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(CarregarCena());
        }
    }

    private IEnumerator CarregarCena()
    {
        // Inicializa o texto invisível
        if (fadeText != null)
        {
            fadeText.alpha = 0f; // invisível no início
        }

        // Escurece a tela
        yield return StartCoroutine(screenFade.FadeOutIn(0f));

        // Faz o texto aparecer gradualmente
        if (fadeText != null)
        {
            float timer = 0f;
            float duration = 2f; // tempo que o texto leva para aparecer
            yield return new WaitForSeconds(textoDelay);

            while (timer < duration)
            {
                timer += Time.deltaTime;
                fadeText.alpha = Mathf.Lerp(0f, 1f, timer / duration);
                yield return null;
            }

            fadeText.alpha = 1f;
        }

        // Espera um instante para o jogador ler o texto
        yield return new WaitForSeconds(1f);

        // Carrega a cena desejada
        SceneManager.LoadScene(nomeCena);
    }



}
