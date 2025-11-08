using UnityEngine;
using System.Collections;

// ==================================================
// Script do Espinho Individual
// ==================================================
public class Spike : MonoBehaviour
{
    [Header("Sprites")]
    public SpriteRenderer spriteRenderer;
    public Sprite shadowSprite;  // Sprite da sombra (aviso)
    public Sprite spikeSprite;   // Sprite do espinho completo

    [Header("Configurações de Tempo")]
    public float warningTime = 1f;      // Tempo que a sombra fica antes do espinho sair
    public float activeTime = 3f;       // Tempo que o espinho fica ativo

    [Header("Dano")]
    public int damageToPlayer = 1;      // Dano que causa no player
    public int damageFromPlayer = 10;   // Quanto de dano o boss leva se player atacar

    [Header("Referências")]
    public BossHealth bossHealth;       // Referência ao Boss

    private BoxCollider2D col;
    private bool isActive = false;
    private bool canDamageBoss = true;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();

        if (col == null)
        {
            col = gameObject.AddComponent<BoxCollider2D>();
        }

        // Começa desativado
        col.enabled = false;
    }

    // Inicia o ataque do espinho
    public void StartSpikeAttack(BossHealth boss)
    {
        bossHealth = boss;
        StartCoroutine(SpikeSequence());
    }

    IEnumerator SpikeSequence()
    {
        // FASE 1: AVISO (Sombra) - Player pode ver onde vai sair
        spriteRenderer.sprite = shadowSprite;
        spriteRenderer.color = new Color(1f, 1f, 1f, 0.6f); // Meio transparente
        col.enabled = false;  // Collider desligado - não causa dano ainda

        Debug.Log("⚠️ Sombra do espinho apareceu!");
        yield return new WaitForSeconds(warningTime);

        // FASE 2: ESPINHO SOBE (Ativo) - Causa dano e pode ser atacado
        spriteRenderer.sprite = spikeSprite;
        spriteRenderer.color = Color.white;  // Opaco
        col.enabled = true;   // Collider ligado
        col.isTrigger = true; // Trigger para detectar colisões
        isActive = true;
        canDamageBoss = true;

        Debug.Log("💥 Espinho saiu do chão!");
        yield return new WaitForSeconds(activeTime);

        // FASE 3: ESPINHO DESCE
        canDamageBoss = false;
        isActive = false;
        col.enabled = false;

        // Animação de descida (fade out)
        float fadeTime = 0.3f;
        float elapsed = 0f;

        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            float alpha = 1f - (elapsed / fadeTime);
            spriteRenderer.color = new Color(1f, 1f, 1f, alpha);
            yield return null;
        }

        Debug.Log("✅ Espinho sumiu!");

        // Destroi o espinho
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActive) return;

        // PLAYER ENCOSTA NO ESPINHO - Toma dano
        if (other.CompareTag("Player"))
        {
            PlayerMove player = other.GetComponent<PlayerMove>();
            if (player != null)
            {
                player.TakeDamage(damageToPlayer);
                Debug.Log("🩸 Player tomou dano do espinho!");
            }
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        // ESPADA DO PLAYER ACERTA O ESPINHO - Boss toma dano
        if (canDamageBoss && other.CompareTag("Sword"))
        {
            if (bossHealth != null)
            {
                bossHealth.TakeDamage(damageFromPlayer);
                Debug.Log("⚔️ Player acertou o espinho! Boss tomou dano!");

                // Espinho pode ser destruído ao ser atingido (opcional)
                canDamageBoss = false;

                // Descomente a linha abaixo se quiser que o espinho suma ao ser acertado
                // Destroy(gameObject);
            }
        }
    }
}