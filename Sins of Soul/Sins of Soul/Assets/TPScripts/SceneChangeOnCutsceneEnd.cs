using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class SceneChangeOnCutsceneEnd : MonoBehaviour
{
    [Header("Referências")]
    public PlayableDirector cutscene;         // Arraste sua cutscene
    public ScreenFade screenFade;             // O FadeImage com o script ScreenFade
    public TextMeshProUGUI mensagemTexto;     // Texto que vai aparecer
    public string nomeCena = "Cena3Limbo";    // Nome da próxima cena

    [Header("Configurações")]
    public float tempoAntesFinal = 1f;        // Quantos segundos antes do fim da cutscene o fade começa
    public float duracaoTexto = 4f;           // Tempo que o texto fica visível

    private bool iniciouTransicao = false;
    private string inputBuffer = "";

    void Start()
    {
        if (mensagemTexto != null)
        {
            mensagemTexto.alpha = 0f;
            mensagemTexto.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        // 🔹 Detecta se o jogador digitou "ativar"
        if (!string.IsNullOrEmpty(Input.inputString))
        {
            inputBuffer += Input.inputString.ToLower();
            if (inputBuffer.Length > 6)
                inputBuffer = inputBuffer.Substring(inputBuffer.Length - 6);

            if (inputBuffer.Contains("ativar"))
            {
                Debug.Log("🧪 Palavra 'ativar' detectada — forçando transição!");
                inputBuffer = "";
                iniciouTransicao = true;
                StartCoroutine(FadeECarregarCena());
            }
        }

        // 🔹 Quando faltar 1s pra cutscene acabar
        if (cutscene != null && !iniciouTransicao)
        {
            if (cutscene.state == PlayState.Playing &&
                cutscene.duration - cutscene.time <= tempoAntesFinal)
            {
                iniciouTransicao = true;
                StartCoroutine(FadeECarregarCena());
            }
        }
    }

    private IEnumerator FadeECarregarCena()
    {
        // Escurece a tela
        if (screenFade != null)
            yield return StartCoroutine(screenFade.FadeOutIn(0f));

        // Mostra texto
        if (mensagemTexto != null)
        {
            mensagemTexto.gameObject.SetActive(true);

            float timer = 0f;
            float duracaoFadeTexto = 1f;

            while (timer < duracaoFadeTexto)
            {
                timer += Time.deltaTime;
                mensagemTexto.alpha = Mathf.Lerp(0f, 1f, timer / duracaoFadeTexto);
                yield return null;
            }

            mensagemTexto.alpha = 1f;
        }

        yield return new WaitForSeconds(duracaoTexto);

        // Troca pra próxima cena
        SceneManager.LoadScene(nomeCena);
    }
}
