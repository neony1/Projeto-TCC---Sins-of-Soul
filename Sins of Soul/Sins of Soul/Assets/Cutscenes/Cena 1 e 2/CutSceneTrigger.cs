using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;
using System.Collections;

public class CutsceneTrigger : MonoBehaviour
{
    public MonoBehaviour bossScript;
    public PlayableDirector cutscene;
    public GameObject player;
    public Transform teleportPoint;
    public Image blackScreen;
    public float fadeSpeed = 1f;
    public Camera mainCamera;
    public Transform cameraTeleportPoint;
    public GameObject bordasMapa1;
    public float newCameraSize = 8f;

    private CameraFollow cameraFollow;

    
    public float newXMin;
    public float newXMax;
    public float newYMin;
    public float newYMax;

    private void Start()
    {
        if (mainCamera != null)
        {
            cameraFollow = mainCamera.GetComponent<CameraFollow>();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject == player)
        {
            player.GetComponent<PlayerMove>().enabled = false;
            cutscene.Play();
            StartCoroutine(StartFadeAfterDelay(5.4f));
        }
    }

    private IEnumerator StartFadeAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        StartCoroutine(FadeAndTeleport());
    }

    private IEnumerator FadeAndTeleport()
    {
        if (cameraFollow != null)
        {
            cameraFollow.maxMin = false;
            cameraFollow.enabled = false;
        }

        if (bordasMapa1 != null)
            bordasMapa1.SetActive(false);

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

        // Teleporta e ajusta a câmera
        if (mainCamera != null && cameraTeleportPoint != null)
        {
            mainCamera.transform.position = new Vector3(
                cameraTeleportPoint.position.x,
                cameraTeleportPoint.position.y,
                -10f
            );
            mainCamera.orthographicSize = newCameraSize;

            Debug.Log(">> Nova posição da câmera: " + mainCamera.transform.position);
        }

        
        if (cameraFollow != null)
        {
            cameraFollow.xMin = newXMin;
            cameraFollow.xMax = newXMax;
            cameraFollow.yMin = newYMin;
            cameraFollow.yMax = newYMax;
            cameraFollow.maxMin = true; // reativa limite
            cameraFollow.enabled = true;

            Debug.Log($">> Novos limites aplicados: X({newXMin} ~ {newXMax}) | Y({newYMin} ~ {newYMax})");
        }

        // Fade-in (volta)
        while (c.a > 0f)
        {
            c.a -= fadeSpeed * Time.deltaTime;
            blackScreen.color = c;
            yield return null;
        }

        // Reativa o Player e o Boss
        player.GetComponent<PlayerMove>().enabled = true;
        bossScript.enabled = true;

        Debug.Log(">> Cutscene finalizada, câmera com novos limites funcionando.");
    }


}
