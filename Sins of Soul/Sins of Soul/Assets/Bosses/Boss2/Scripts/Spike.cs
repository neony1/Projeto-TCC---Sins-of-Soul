using UnityEngine;
using System.Collections;
using UnityEngine.Playables;

// Spike completo compatível com BossHealth e BossSpikeHealth
public class Spike : MonoBehaviour
{
    [Header("Sprites")]
    public SpriteRenderer spriteRenderer;
    public Sprite shadowSprite;   // sprite de aviso (sombra)
    public Sprite spikeSprite;    // sprite do espinho ativo

    [Header("Tempos")]
    public float warningTime = 1f;   // tempo mostrando sombra
    public float activeTime = 3f;    // tempo espinho fica ativo
    public float fadeTime = 0.3f;    // tempo de fade ao sumir

    [Header("Danos")]
    public int damageToPlayer = 1;     // dano que o player toma ao tocar
    public int damageToBoss = 10;      // dano que o boss toma ao player acertar espinho
    public float bossDamageCooldown = 0.5f; // delay entre danos ao boss pelo mesmo spike

    [Header("Referências (opcional)")]
    public MonoBehaviour bossRefGeneric; // será preenchido pelo BossSpikeAttack (pode ser BossHealth ou BossSpikeHealth)

    // internos
    private BoxCollider2D boxCol;
    private bool isActive = false;
    private bool canDamageBoss = true;
    private float lastBossDamageTime = -999f;

    // referências detectadas (um dos dois será != null)
    private BossSpikeHealth bossSpikeHealth = null;
    private BossHealth bossHealthOld = null;

    void Awake()
    {
        // tenta obter SpriteRenderer
        spriteRenderer = GetComponent<SpriteRenderer>() ?? spriteRenderer;
        if (spriteRenderer == null)
        {
            Debug.LogWarning("[Spike] SpriteRenderer não encontrado. Adicione um SpriteRenderer no prefab.");
            // para evitar breakar, cria um temporário (mas ideal é ter um no prefab)
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }

        // Collider (garante que exista)
        boxCol = GetComponent<BoxCollider2D>();
        if (boxCol == null)
        {
            boxCol = gameObject.AddComponent<BoxCollider2D>();
        }

        // Começa desligado (por segurança: collider desligado até a fase ativa)
        boxCol.enabled = false;
        boxCol.isTrigger = true;

        // Se bossRefGeneric foi setado manualmente, tenta mapear
        MapBossReference(bossRefGeneric);
    }

    // Método público chamado pelo BossSpikeAttack ao instanciar o prefab
    // Aceita qualquer MonoBehaviour (BossHealth, BossSpikeHealth, ou null)
    public void StartSpikeAttack(MonoBehaviour boss)
    {
        bossRefGeneric = boss;
        MapBossReference(bossRefGeneric);
        StartCoroutine(SpikeSequence());
    }

    // Detecta e guarda referência correta (compatibilidade)
    void MapBossReference(MonoBehaviour boss)
    {
        bossSpikeHealth = null;
        bossHealthOld = null;

        if (boss == null) return;

        bossSpikeHealth = boss as BossSpikeHealth;
        if (bossSpikeHealth != null) return;

        bossHealthOld = boss as BossHealth;
        if (bossHealthOld != null) return;

        // tenta GetComponent (se receberam um GameObject por engano)
        if (boss.gameObject != null)
        {
            bossSpikeHealth = boss.gameObject.GetComponent<BossSpikeHealth>();
            bossHealthOld = boss.gameObject.GetComponent<BossHealth>();
        }
    }

    IEnumerator SpikeSequence()
    {
        // FASE 1: sombra (aviso)
        if (spriteRenderer != null && shadowSprite != null)
        {
            spriteRenderer.sprite = shadowSprite;
            spriteRenderer.color = new Color(1f, 1f, 1f, 0.6f);
        }

        boxCol.enabled = false; // ainda não causa dano
        isActive = false;
        canDamageBoss = true;

        Debug.Log("[Spike] Sombra spawnada.");
        yield return new WaitForSeconds(warningTime);

        // FASE 2: sobe e fica ativo
        if (spriteRenderer != null && spikeSprite != null)
        {
            spriteRenderer.sprite = spikeSprite;
            spriteRenderer.color = Color.white;
        }

        boxCol.enabled = true;
        boxCol.isTrigger = true;
        isActive = true;
        lastBossDamageTime = -999f;
        Debug.Log("[Spike] Espinho ativo!");

        // Tempo ativo
        float activeTimer = 0f;
        while (activeTimer < activeTime)
        {
            activeTimer += Time.deltaTime;
            yield return null;
        }

        // FASE 3: desce (fade) e morre
        canDamageBoss = false;
        isActive = false;
        boxCol.enabled = false;

        // fade out da sprite
        float elapsed = 0f;
        Color startCol = spriteRenderer != null ? spriteRenderer.color : Color.white;
        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            float a = Mathf.Lerp(startCol.a, 0f, elapsed / fadeTime);
            if (spriteRenderer != null)
                spriteRenderer.color = new Color(startCol.r, startCol.g, startCol.b, a);
            yield return null;
        }

        Debug.Log("[Spike] Espinho terminou e será destruído.");
        Destroy(gameObject);
    }

    // Player encosta: leva dano
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActive) return;

        if (other.CompareTag("Player"))
        {
            PlayerMove player = other.GetComponent<PlayerMove>();
            if (player != null)
            {
                player.TakeDamage(damageToPlayer);
                Debug.Log("[Spike] Player tomou dano do espinho.");
            }
        }
    }

    // Sword mantém contato: aplica dano ao boss (uma vez por cooldown)
    void OnTriggerStay2D(Collider2D other)
    {
        if (!isActive) return;
        if (!other.CompareTag("Sword")) return;

        // controla cooldown entre danos ao boss
        if (Time.time - lastBossDamageTime < bossDamageCooldown) return;

        // aplica dano ao boss dependendo da referência disponível
        if (bossSpikeHealth != null)
        {
            bossSpikeHealth.TakeDamage(damageToBoss);
            Debug.Log($"[Spike] BossSpikeHealth recebeu {damageToBoss} via espinho.");
            lastBossDamageTime = Time.time;
            return;
        }

        if (bossHealthOld != null)
        {
            bossHealthOld.TakeDamage(damageToBoss);
            Debug.Log($"[Spike] BossHealth(recebeu {damageToBoss}) via espinho.");
            lastBossDamageTime = Time.time;
            return;
        }

        // se não há referência, só loga
        Debug.LogWarning("[Spike] Sem referência para BossHealth/BossSpikeHealth — nenhum dano aplicado ao boss.");
    }
}
