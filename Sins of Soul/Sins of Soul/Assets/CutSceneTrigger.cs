 using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;
using System.Collections;

public class CutsceneTrigger : MonoBehaviour
{
    public MonoBehaviour bossScript; // ou Boss bossScript se o script se chama Boss
    public Transform cameraPoint;    // posição para a Main Camera ir
    public PlayableDirector cutscene;
    public GameObject player;
    public Transform teleportPoint;
    public Image blackScreen;
    public float fadeSpeed = 1f;


   

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject == player)
        {

            // Desativa o script de movimento
            player.GetComponent<PlayerMove>().enabled = false;

            // Inicia a cutscene
            cutscene.Play();

            // Inicia o fade e teleporte após 5.4 segundos
            StartCoroutine(StartFadeAfterDelay(5.4f));

            
        }
    }

    private IEnumerator StartFadeAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        // Inicia o fade e teleporte
        StartCoroutine(FadeAndTeleport());
    }

    private IEnumerator FadeAndTeleport()
    {
        // Fade para preto
        Color c = blackScreen.color;
        while (c.a < 1f)
        {
            c.a += fadeSpeed * Time.deltaTime;
            blackScreen.color = c;
            yield return null;
        }

        // Teleporta o Player
        player.transform.position = teleportPoint.position;

        // Move a Main Camera
        Camera.main.transform.position = new Vector3(
            cameraPoint.position.x,
            cameraPoint.position.y,
            Camera.main.transform.position.z
        );

        // Fade-in de volta
        while (c.a > 0f)
        {
            c.a -= fadeSpeed * Time.deltaTime;
            blackScreen.color = c;
            yield return null;
        }

        // Reativa o Player e o Boss
        player.GetComponent<PlayerMove>().enabled = true;
        bossScript.enabled = true;
    }
}
