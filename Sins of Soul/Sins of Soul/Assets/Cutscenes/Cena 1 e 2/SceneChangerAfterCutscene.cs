using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using TMPro;

public class SceneChangerAfterCutscene : MonoBehaviour
{
    public PlayableDirector cutscene;     // arrasta a cutscene aqui
    public string nomeCena = "Cena3Limbo"; // nome da cena de destino
    public ScreenFade screenFade;         // arrasta o FadeImage aqui
    public TextMeshProUGUI fadeText;      // texto opcional
    public float textoDelay = 0.5f;       // atraso antes do texto aparecer

    private string inputBuffer = ""; // guarda o que foi digitado recentemente

    private void Start()
    {
        if (fadeText != null)
        {
            fadeText.alpha = 0f;
            fadeText.gameObject.SetActive(false);
        }

        if (cutscene != null)
            cutscene.stopped += OnCutsceneEnd;
    }

    private void Update()
    {
        // Pega o que foi digitado a cada frame
        if (!string.IsNullOrEmpty(Input.inputString))
        {
            inputBuffer += Input.inputString.ToLower();

            // Mantém o buffer com no máximo 6 caracteres (tamanho da palavra "ativar")
            if (inputBuffer.Length > 6)
                inputBuffer = inputBuffer.Substring(inputBuffer.Length - 6);

            // Verifica se digitou "ativar"
            if (inputBuffer.Contains("ativar"))
            {
                Debug.Log("🧪 Palavra 'ativar' detectada — cutscene iniciada!");
                inputBuffer = ""; // limpa o buffer
                cutscene.Play();  // toca a cutscene
            }
        }
    }

    private void OnCutsceneEnd(PlayableDirector director)
    {
        StartCoroutine(TrocarCenaComFade());
    }

    private IEnumerator TrocarCenaComFade()
    {
        // Fade-out
        if (screenFade != null)
            yield return StartCoroutine(screenFade.FadeOutIn(0f));

        // Texto aparecendo (opcional)
        if (fadeText != null)
        {
            fadeText.gameObject.SetActive(true);
            float timer = 0f;
            float duration = 2f;
            yield return new WaitForSeconds(textoDelay);

            while (timer < duration)
            {
                timer += Time.deltaTime;
                fadeText.alpha = Mathf.Lerp(0f, 1f, timer / duration);
                yield return null;
            }

            fadeText.alpha = 1f;
        }

        yield return new WaitForSeconds(1f);

        // Troca pra Cena3Limbo
        SceneManager.LoadScene(nomeCena);
    }
}
