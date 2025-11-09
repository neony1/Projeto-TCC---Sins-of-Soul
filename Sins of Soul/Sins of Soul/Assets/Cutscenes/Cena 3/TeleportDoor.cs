using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;
using System.Collections;

public class TeleportDoor : MonoBehaviour
{
    public Transform teleportTarget;
    public string playerTag = "Player";

    public bool updateCameraLimits = true;
    public float newXMin;
    public float newXMax;
    public float newYMin;
    public float newYMax;

    public float newCameraSize = 5f;

    public Image blackScreen;
    public float fadeSpeed = 2f;
    public float delayBeforeFadeOut = 1f; // tempo até voltar à tela normal
    public PlayableDirector cutscene;
    public bool playCutsceneAfterTeleport = false;

    private bool hasTriggered = false;
    private bool waitingForCutscene = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag) && !hasTriggered)
        {
            hasTriggered = true;
            StartCoroutine(TeleportSequence(other.gameObject));
        }
    }

    private IEnumerator TeleportSequence(GameObject player)
    {
        PlayerMove playerMove = player.GetComponent<PlayerMove>();

        // Desativa player
        if (playerMove != null) playerMove.enabled = false;

        // FADE OUT (escurece)
        float alpha = 0f;
        while (alpha < 1f)
        {
            alpha += Time.deltaTime * fadeSpeed;
            blackScreen.color = new Color(0, 0, 0, alpha);
            yield return null;
        }
        blackScreen.color = new Color(0, 0, 0, 1);

        // TELEPORTA
        player.transform.position = teleportTarget.position;

        // ATUALIZA LIMITES DA CÂMERA
        if (updateCameraLimits)
        {
            CameraFollow cam = Camera.main.GetComponent<CameraFollow>();
            if (cam != null)
            {
                cam.xMin = newXMin;
                cam.xMax = newXMax;
                cam.yMin = newYMin;
                cam.yMax = newYMax;
            }
        }

        // Espera um tempo antes de mostrar a tela normal
        yield return new WaitForSeconds(delayBeforeFadeOut);

        // Tela volta normal de uma vez (sem fade-in)
        blackScreen.color = new Color(0, 0, 0, 0);

        // Reativa player
        if (playerMove != null) playerMove.enabled = true;

        // INICIA CUTSCENE
        if (playCutsceneAfterTeleport && cutscene != null)
        {
            waitingForCutscene = true;
            cutscene.stopped += OnCutsceneFinished;
            cutscene.Play();
        }
        else
        {
            // Se não tiver cutscene, atualiza imediatamente
            Camera.main.orthographicSize = newCameraSize;
        }
    }

    private void OnCutsceneFinished(PlayableDirector director)
    {
        director.stopped -= OnCutsceneFinished;
        waitingForCutscene = false;

        // ATUALIZA O TAMANHO DA CÂMERA após a cutscene terminar
        Camera.main.orthographicSize = newCameraSize;
    }
}
