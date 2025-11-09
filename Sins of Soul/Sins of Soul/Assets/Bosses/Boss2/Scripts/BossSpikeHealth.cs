using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Playables;

public class BossSpikeHealth : MonoBehaviour
{
    [Header("Vida do Boss")]
    public int maxHealth = 100;
    private int currentHealth;

    [Header("Barra de Vida (Image Filled)")]
    public Image healthBarFill;
    public bool smoothTransition = true;
    public float transitionSpeed = 5f;

    private float targetFillAmount = 1f;
    private bool isDead = false;

    [Header("Cutscene e Porta")]
    public PlayableDirector deathCutscene; // arrasta a cutscene
    public PlayerMove player;              // arrasta o player
    public GameObject portaArena;          // arrasta o sprite da porta aqui (deixe DESATIVADO no início)

    private bool halfTriggered = false;
    public delegate void BossHalfHealthAction();
    public event BossHalfHealthAction OnHalfHealth;

    void Start()
    {
        currentHealth = maxHealth;
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = 1f;
            targetFillAmount = 1f;
        }
    }

    void Update()
    {
        if (smoothTransition && healthBarFill != null)
        {
            healthBarFill.fillAmount = Mathf.Lerp(
                healthBarFill.fillAmount,
                targetFillAmount,
                Time.deltaTime * transitionSpeed
            );
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        if (currentHealth < 0)
            currentHealth = 0;

        UpdateHealthBar();

        if (!halfTriggered && currentHealth <= maxHealth / 2)
        {
            halfTriggered = true;
            OnHalfHealth?.Invoke();
        }

        if (currentHealth <= 0)
            Die();
    }

    void UpdateHealthBar()
    {
        if (healthBarFill != null)
        {
            float fillAmount = (float)currentHealth / (float)maxHealth;
            targetFillAmount = fillAmount;
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("💀 Boss derrotado pelos espinhos!");

        BossSpikeAttack attack = GetComponent<BossSpikeAttack>();
        if (attack != null)
            attack.enabled = false;

        if (player != null)
        {
            player.enabled = false;
            player.isInvulnerable = true;
        }

        if (deathCutscene != null)
        {
            deathCutscene.Play();
            deathCutscene.stopped += OnCutsceneEnd;
        }
        else
        {
            FinalizarMorte();
        }
    }

    void OnCutsceneEnd(PlayableDirector director)
    {
        FinalizarMorte();
    }

    void FinalizarMorte()
    {
        Debug.Log("🧹 Finalizando morte do boss...");

        if (player != null)
        {
            player.isInvulnerable = false;
            player.enabled = true;
        }

        // ✨ ativa a porta
        if (portaArena != null)
        {
            portaArena.SetActive(true);
            Debug.Log("🚪 Porta da arena apareceu!");
        }

        Destroy(gameObject);
    }
}
