using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class DeathScreen : MonoBehaviour
{
    [Header("Referências UI")]
    public CanvasGroup canvasGroup;          // Canvas Group para fade
    public TextMeshProUGUI deathText;        // Texto "YOU DIED"
    public Image bloodVignette;              // Vinheta vermelha (opcional)

    [Header("Timing")]
    public float screenFadeDuration = 1.5f;   // Fade da tela para preto
    public float textAppearDelay = 1f;        // Delay antes do texto aparecer
    public float textFadeDuration = 2f;       // Tempo para texto aparecer
    public float textStayDuration = 2.5f;     // Tempo que texto fica na tela
    public float reloadDelay = 1f;            // Delay antes de recarregar

    [Header("Efeitos Visuais")]
    public bool useVignette = true;           // Usar vinheta vermelha?
    public float vignetteIntensity = 0.5f;    // Intensidade da vinheta
    public bool shakeScreen = false;          // Tremer tela ao morrer?
    public float shakeDuration = 0.3f;
    public float shakeIntensity = 0.5f;

    [Header("Audio")]
    public AudioClip deathSound;              // Som de morte
    public float deathSoundVolume = 1f;

    [Header("Configuração")]
    public bool reloadCurrentScene = true;    // Recarrega cena atual?
    public string sceneToLoad = "";           // Ou carrega cena específica

    private AudioSource audioSource;
    private Camera mainCamera;
    private Vector3 originalCameraPos;
    private bool isDying = false;

    void Awake()
    {
        // Configura AudioSource
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.volume = deathSoundVolume;

        // Pega câmera
        mainCamera = Camera.main;
        if (mainCamera != null)
            originalCameraPos = mainCamera.transform.localPosition;

        // Garante que começa invisível
        if (canvasGroup != null)
            canvasGroup.alpha = 0;

        if (deathText != null)
        {
            Color c = deathText.color;
            c.a = 0;
            deathText.color = c;
        }

        if (bloodVignette != null)
        {
            Color v = bloodVignette.color;
            v.a = 0;
            bloodVignette.color = v;
            bloodVignette.gameObject.SetActive(useVignette);
        }

        gameObject.SetActive(false);
    }

    // Chamado quando o player morre
    public void ShowDeathScreen()
    {
        if (isDying) return;
        isDying = true;

        gameObject.SetActive(true);
        StartCoroutine(DeathSequence());
    }

    IEnumerator DeathSequence()
    {
        // FASE 1: EFEITOS INICIAIS

        // Treme a tela (se configurado)
        if (shakeScreen && mainCamera != null)
        {
            StartCoroutine(ScreenShake());
            yield return new WaitForSeconds(shakeDuration);
        }

        // Vinheta vermelha aparece rapidamente
        if (useVignette && bloodVignette != null)
        {
            float t = 0;
            while (t < 0.3f)
            {
                t += Time.unscaledDeltaTime;
                Color v = bloodVignette.color;
                v.a = Mathf.Lerp(0, vignetteIntensity, t / 0.3f);
                bloodVignette.color = v;
                yield return null;
            }
        }

        // FASE 2: FADE PARA PRETO

        // Reduz velocidade do jogo gradualmente (efeito slow-mo)
        float slowMoDuration = 0.5f;
        float slowMoTimer = 0;
        while (slowMoTimer < slowMoDuration)
        {
            slowMoTimer += Time.unscaledDeltaTime;
            Time.timeScale = Mathf.Lerp(1f, 0.3f, slowMoTimer / slowMoDuration);
            yield return null;
        }

        // Pausa o jogo completamente
        Time.timeScale = 0f;

        // Fade da tela para preto
        float fadeTimer = 0;
        while (fadeTimer < screenFadeDuration)
        {
            fadeTimer += Time.unscaledDeltaTime;
            if (canvasGroup != null)
                canvasGroup.alpha = Mathf.Lerp(0, 1, fadeTimer / screenFadeDuration);
            yield return null;
        }

        // FASE 3: TEXTO "YOU DIED"

        yield return new WaitForSecondsRealtime(textAppearDelay);

        // Toca som de morte
        if (deathSound != null)
            audioSource.PlayOneShot(deathSound);

        // Fade do texto aparecendo (NÃO mexe no texto, só no alpha)
        float textTimer = 0;
        while (textTimer < textFadeDuration)
        {
            textTimer += Time.unscaledDeltaTime;
            if (deathText != null)
            {
                Color c = deathText.color;
                c.a = Mathf.Lerp(0, 1, textTimer / textFadeDuration);
                deathText.color = c;
            }
            yield return null;
        }

        // FASE 4: AGUARDA E RECARREGA

        yield return new WaitForSecondsRealtime(textStayDuration);

        // Fade out do texto
        textTimer = 0;
        while (textTimer < 1f)
        {
            textTimer += Time.unscaledDeltaTime;
            if (deathText != null)
            {
                Color c = deathText.color;
                c.a = Mathf.Lerp(1, 0, textTimer / 1f);
                deathText.color = c;
            }
            yield return null;
        }

        yield return new WaitForSecondsRealtime(reloadDelay);

        // Restaura câmera
        if (mainCamera != null)
            mainCamera.transform.localPosition = originalCameraPos;

        // Restaura time scale e recarrega
        Time.timeScale = 1f;

        if (reloadCurrentScene)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else if (!string.IsNullOrEmpty(sceneToLoad))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }

    IEnumerator ScreenShake()
    {
        if (mainCamera == null) yield break;

        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            float x = Random.Range(-1f, 1f) * shakeIntensity;
            float y = Random.Range(-1f, 1f) * shakeIntensity;

            mainCamera.transform.localPosition = originalCameraPos + new Vector3(x, y, 0);

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        mainCamera.transform.localPosition = originalCameraPos;
    }
}