using UnityEngine;
using UnityEngine.Playables;
using System.Collections;

public class BossSpikeAttack : MonoBehaviour
{
    [Header("Prefab do Espinho")]
    public GameObject spikePrefab;

    [Header("Tamanho dos Espinhos")]
    public float minSpikeScale = 0.7f;
    public float maxSpikeScale = 1.5f;

    [Header("Configurações de Ataque")]
    public float attackCooldown = 5f;
    public float firstAttackDelay = 0.5f;
    public int spikesPerAttack = 3;
    public float spawnRadius = 5f;
    public bool randomPosition = true;

    [Header("Controle de Início - CUTSCENE")]
    public PlayableDirector cutsceneInicial; // arraste aqui a cutscene
    public bool waitForCutscene = true;

    [Header("Spawn em Linha (opcional)")]
    public bool spawnInLine = false;
    public float lineSpacing = 2f;

    [Header("Referências")]
    public Transform player; // arraste o player
    public BossSpikeHealth bossHealth; // apenas esse!

    private float attackTimer = 0f;
    private bool isDead = false;
    private bool isActive = false;

    void Start()
    {
        // 🔹 Auto detecta player se não arrastar
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
                Debug.Log("✅ Player detectado automaticamente!");
            }
        }

        // 🔹 Auto detecta BossSpikeHealth
        if (bossHealth == null)
        {
            bossHealth = GetComponent<BossSpikeHealth>() ?? FindObjectOfType<BossSpikeHealth>();
            if (bossHealth != null)
            {
                Debug.Log($"✅ BossSpikeHealth detectado em {bossHealth.gameObject.name}");
                bossHealth.OnHalfHealth += IncreaseDifficulty;
            }
            else
            {
                Debug.LogError("❌ BossSpikeHealth não encontrado! Arraste manualmente no Inspector.");
            }
        }

        // 🔹 Controle de início (cutscene)
        if (waitForCutscene && cutsceneInicial != null)
        {
            isActive = false;
            cutsceneInicial.stopped += OnCutsceneFinished;
            Debug.Log("⏸️ Esperando a cutscene terminar...");
        }
        else
        {
            isActive = true;
            attackTimer = attackCooldown;
            Debug.Log("▶️ Ataques ativados imediatamente!");
        }
    }

    void OnDestroy()
    {
        if (cutsceneInicial != null)
            cutsceneInicial.stopped -= OnCutsceneFinished;

        if (bossHealth != null)
            bossHealth.OnHalfHealth -= IncreaseDifficulty;
    }

    void OnCutsceneFinished(PlayableDirector director)
    {
        ActivateAttack();
    }

    public void ActivateAttack()
    {
        isActive = true;
        attackTimer = firstAttackDelay;
        Debug.Log($"▶️ BossSpikeAttack ativado! Primeiro ataque em {firstAttackDelay}s");
    }

    void Update()
    {
        if (!isActive || isDead || player == null) return;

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

        // 🌵 Spawna vários espinhos
        for (int i = 0; i < spikesPerAttack; i++)
        {
            Vector3 spawnPos = CalculateSpawnPosition(i);
            GameObject spikeObj = Instantiate(spikePrefab, spawnPos, Quaternion.identity);

            Spike spike = spikeObj.GetComponent<Spike>();
            if (spike != null)
                spike.StartSpikeAttack(bossHealth);

            RandomizeSpikeSize(spikeObj.transform);
        }

        // 🌵 Spawna um espinho diretamente no player
        if (player != null)
        {
            GameObject spikeObj = Instantiate(spikePrefab, player.position, Quaternion.identity);
            Spike spike = spikeObj.GetComponent<Spike>();
            if (spike != null)
                spike.StartSpikeAttack(bossHealth);

            RandomizeSpikeSize(spikeObj.transform);
        }

        Debug.Log($"🌵 Boss spawnou {spikesPerAttack} espinhos + 1 no player!");
    }

    void RandomizeSpikeSize(Transform spikeTransform)
    {
        if (spikeTransform == null) return;

        float randomScale = Random.Range(minSpikeScale, maxSpikeScale);
        spikeTransform.localScale = new Vector3(randomScale, randomScale, 1f);

        BoxCollider2D col = spikeTransform.GetComponent<BoxCollider2D>();
        if (col != null)
            col.size *= randomScale;
    }

    Vector3 CalculateSpawnPosition(int index)
    {
        if (randomPosition)
        {
            Vector2 randomOffset = Random.insideUnitCircle * spawnRadius;
            return player.position + new Vector3(randomOffset.x, randomOffset.y, 0);
        }
        else if (spawnInLine)
        {
            Vector3 directionToBoss = (transform.position - player.position).normalized;
            Vector3 perpendicular = new Vector3(-directionToBoss.y, directionToBoss.x, 0);
            float offset = (index - (spikesPerAttack - 1) / 2f) * lineSpacing;
            return player.position + perpendicular * offset;
        }
        else
        {
            float angle = (360f / spikesPerAttack) * index;
            float rad = angle * Mathf.Deg2Rad;
            float x = player.position.x + Mathf.Cos(rad) * spawnRadius;
            float y = player.position.y + Mathf.Sin(rad) * spawnRadius;
            return new Vector3(x, y, 0);
        }
    }

    void IncreaseDifficulty()
    {
        spawnRadius += 1.5f;
        spikesPerAttack = Mathf.Max(2, spikesPerAttack + 1);
        Debug.Log($"🔥 Dificuldade aumentou! Novo raio: {spawnRadius}, espinhos por ataque: {spikesPerAttack}");
    }

    public void SetDead()
    {
        isDead = true;
    }
}
