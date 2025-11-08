using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class BossHealth : MonoBehaviour
{
    [Header("Vida")]
    public int maxHealth = 100;
    private int currentHealth;

    [Header("Barra de Vida (Image Filled)")]
    public Image healthBarFill;
    public bool smoothTransition = true;
    public float transitionSpeed = 5f;
    private float targetFillAmount = 1f;

    [Header("Animator (Opcional)")]
    public Animator animator;

    [Header("Cutscene de Fase 2")]
    public PlayableDirector cutsceneFase2; // arraste no inspector
    private bool cutsceneAtivada = false;

    [Header("Referências")]
    public GameObject player;          // arraste o player aqui
    public MonoBehaviour bossScript;   // arraste o script que faz o boss atacar

    void Start()
    {
        currentHealth = maxHealth;

        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = 1f;
            targetFillAmount = 1f;
        }
        else
        {
            Debug.LogWarning("⚠️ Health Bar Fill não configurado no Boss!");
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
        currentHealth -= damage;
        if (currentHealth < 0)
            currentHealth = 0;

        Debug.Log($"💥 Boss levou {damage} de dano! Vida: {currentHealth}/{maxHealth}");

        UpdateHealthBar();

        if (currentHealth <= 0)
            Die();
    }

    void UpdateHealthBar()
    {
        // ⚡️ ativa a cutscene quando chegar a 50% da vida
        if (!cutsceneAtivada && currentHealth <= maxHealth / 2)
        {
            cutsceneAtivada = true;

            if (player != null)
                player.GetComponent<PlayerMove>().enabled = false;

            if (bossScript != null)
                bossScript.enabled = false;

            if (cutsceneFase2 != null)
            {
                Debug.Log("🎬 Cutscene de 50% iniciada!");
                cutsceneFase2.Play();
                cutsceneFase2.stopped += OnCutsceneEnd;
            }
        }

        if (healthBarFill != null)
        {
            float fillAmount = (float)currentHealth / maxHealth;
            if (smoothTransition)
                targetFillAmount = fillAmount;
            else
                healthBarFill.fillAmount = fillAmount;

            Debug.Log($"📊 Barra atualizada: {fillAmount:F2} ({currentHealth}/{maxHealth})");
        }
    }

    void Die()
    {
        Debug.Log("💀 Boss morreu!");
        StopAllCoroutines();

        if (healthBarFill != null)
            healthBarFill.fillAmount = 0f;

        if (animator != null)
        {
            // animator.Play("DeathDemon");
        }

        Boss boss = GetComponent<Boss>();
        if (boss != null)
            boss.enabled = false;

        Destroy(gameObject, 2f);
    }

    // 🩸 usado pelo outro script, se precisar acessar a vida atual
    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    // ✅ volta o controle depois da cutscene e deixa o player invencível
    void OnCutsceneEnd(PlayableDirector director)
    {
        if (player != null)
        {
            PlayerMove move = player.GetComponent<PlayerMove>();
            if (move != null)
            {
                move.enabled = true;
                move.isInvulnerable = true; // 👈 deixa o player invencível permanentemente
                Debug.Log("🛡️ Player agora é invencível após a cutscene!");
            }
        }

        if (bossScript != null)
            bossScript.enabled = true;
    }

    public void Heal(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        UpdateHealthBar();
        Debug.Log($"💚 Boss curado! Vida: {currentHealth}/{maxHealth}");
    }
}
