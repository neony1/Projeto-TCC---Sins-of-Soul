using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public string nomeCena = "Cena2Boss"; // nome da cena de destino
    public ScreenFade screenFade;         // arraste o FadeImage (com script ScreenFade) aqui

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(CarregarCena());
        }
    }

    private IEnumerator CarregarCena()
    {
        // Escurece a tela
        yield return StartCoroutine(screenFade.FadeOutIn(0f));

        // Carrega a cena desejada
        SceneManager.LoadScene(nomeCena);
    }
}
