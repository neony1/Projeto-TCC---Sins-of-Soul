using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalCena : MonoBehaviour
{
    [Header("Configuração da Troca de Cena")]
    public string nomeCenaDestino = "Cena4Purg"; // nome da próxima cena

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("🚪 Player entrou na porta — trocando para " + nomeCenaDestino);
            SceneManager.LoadScene(nomeCenaDestino);
        }
    }
}
