using UnityEngine;
using UnityEngine.Playables;

public class BossCutsceneTrigger : MonoBehaviour
{
    public BossHealth bossHealth;      // arrasta o script de vida do boss
    public PlayableDirector cutscene;  // arrasta a cutscene que deve tocar
    public GameObject player;          // o player
    public MonoBehaviour bossScript;   // o script que controla o ataque do boss
    public bool cutscenePlayed = false;

    void Update()
    {
        // quando a vida cair para 50% ou menos
        if (!cutscenePlayed && bossHealth != null && bossHealth.GetCurrentHealth() <= bossHealth.maxHealth / 2)
        {
            cutscenePlayed = true;

            // 🔒 pausa o player e o boss
            if (player != null)
                player.GetComponent<PlayerMove>().enabled = false;
            if (bossScript != null)
                bossScript.enabled = false;

            // toca a cutscene
            if (cutscene != null)
            {
                cutscene.Play();
                cutscene.stopped += OnCutsceneEnd;
            }
        }
    }

    // ✅ quando a cutscene terminar, libera o player e o boss
    private void OnCutsceneEnd(PlayableDirector director)
    {
        if (player != null)
            player.GetComponent<PlayerMove>().enabled = true;
        if (bossScript != null)
            bossScript.enabled = true;
    }
}
