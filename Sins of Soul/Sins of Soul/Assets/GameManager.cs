using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameObject respawnUI; // painel com o botão “Recomeçar”

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded; // garante reset ao trocar de cena
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // garante que o tempo e o cursor voltem ao normal ao recarregar a cena
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1f;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        // desativa o menu se ele estiver ativo
        if (respawnUI != null)
            respawnUI.SetActive(false);
    }

    // chamado quando o player morre
    public void ShowRespawnMenu()
    {
        if (respawnUI != null)
        {
            respawnUI.SetActive(true);
            Time.timeScale = 0f; // pausa o jogo

            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            Debug.Log("☠️ Player morreu — jogo pausado e respawn menu ativo.");
        }
        else
        {
            Debug.LogWarning("⚠️ respawnUI não está configurado no GameManager!");
        }
    }

    // botão chama isso
    public void RestartScene()
    {
        Debug.Log("🔁 Reiniciando a cena...");

        // garante que o tempo seja retomado antes de trocar
        Time.timeScale = 1f;

        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.name);

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
