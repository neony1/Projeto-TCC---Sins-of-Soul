using UnityEngine;
using System.Collections;

public class BossSpikeAttack : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject spikePrefab;  // Arraste o prefab do espinho aqui

    [Header("Configurações de Ataque")]
    public float attackCooldown = 5f;      // Tempo entre ataques de espinho
    public float initialDelay = 2f;        // Delay antes do primeiro ataque
    public int spikesPerAttack = 3;        // Quantos espinhos por ataque
    public float spawnRadius = 5f;         // Raio de spawn ao redor do player
    public bool randomPosition = true;     // Spawn aleatório ou em círculo?

    [Header("Spawn em Linha (se randomPosition = false)")]
    public bool spawnInLine = false;       // Spawn em linha reta?
    public float lineSpacing = 2f;         // Espaçamento entre espinhos na linha

    [Header("Referências (Auto-Detecta)")]
    public Transform player;               // Player (auto-detectado)
    public BossHealth bossHealth;          // BossHealth (auto-detectado)

    private float attackTimer = 0f;
    private bool isDead = false;
    private bool hasStarted = false;       // Controla se já começou

    void Start()
    {
        // Auto-detecta o player
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
                Debug.Log("✅ Player detectado automaticamente!");
            }
            else
            {
                Debug.LogError("❌ Player não encontrado! Certifique-se que tem a tag 'Player'");
            }
        }

        // Auto-detecta BossHealth no mesmo GameObject
        if (bossHealth == null)
        {
            bossHealth = GetComponent<BossHealth>();
            if (bossHealth != null)
            {
                Debug.Log("✅ BossHealth detectado!");
            }
            else
            {
                Debug.LogError("❌ BossHealth não encontrado no Boss!");
            }
        }

        attackTimer = attackCooldown;
    }

    void Update()
    {
        if (isDead || player == null) return;

        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            SpawnSpikeAttack();
            attackTimer = attackCooldown;
        }
    }

    void SpawnSpikeAttack()
    {
        if (spikePrefab == null)
        {
            Debug.LogError("❌ Spike Prefab não configurado!");
            return;
        }

        for (int i = 0; i < spikesPerAttack; i++)
        {
            Vector3 spawnPos = CalculateSpawnPosition(i);

            // Instancia o espinho
            GameObject spikeObj = Instantiate(spikePrefab, spawnPos, Quaternion.identity);
            Spike spike = spikeObj.GetComponent<Spike>();

            if (spike != null)
            {
                spike.StartSpikeAttack(bossHealth);
            }
            else
            {
                Debug.LogError("❌ Prefab não tem o script Spike!");
            }
        }

        Debug.Log($"🌵 Boss spawnou {spikesPerAttack} espinhos!");
    }

    Vector3 CalculateSpawnPosition(int index)
    {
        if (randomPosition)
        {
            // Spawn ALEATÓRIO ao redor do player
            Vector2 randomOffset = Random.insideUnitCircle * spawnRadius;
            return player.position + new Vector3(randomOffset.x, randomOffset.y, 0);
        }
        else if (spawnInLine)
        {
            // Spawn em LINHA RETA na direção do player
            Vector3 directionToBoss = (transform.position - player.position).normalized;
            Vector3 perpendicular = new Vector3(-directionToBoss.y, directionToBoss.x, 0);
            float offset = (index - (spikesPerAttack - 1) / 2f) * lineSpacing;
            return player.position + perpendicular * offset;
        }
        else
        {
            // Spawn em CÍRCULO ao redor do player
            float angle = (360f / spikesPerAttack) * index;
            float rad = angle * Mathf.Deg2Rad;
            float x = player.position.x + Mathf.Cos(rad) * spawnRadius;
            float y = player.position.y + Mathf.Sin(rad) * spawnRadius;
            return new Vector3(x, y, 0);
        }
    }

    public void SetDead()
    {
        isDead = true;
    }
}