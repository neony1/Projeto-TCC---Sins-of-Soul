using UnityEngine;
using UnityEngine.Playables;
using System.Collections;

public class BossSpikeAttack : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject spikePrefab;  // Arraste o prefab do espinho aqui

    [Header("Tamanho dos Espinhos")]
    public float minSpikeScale = 0.7f;
    public float maxSpikeScale = 1.5f;


    [Header("Configurações de Ataque")]
    public float attackCooldown = 5f;      // Tempo entre ataques de espinho
    public float firstAttackDelay = 0.5f;  // Delay do primeiro ataque após cutscene
    public int spikesPerAttack = 3;        // Quantos espinhos por ataque
    public float spawnRadius = 5f;         // Raio de spawn ao redor do player
    public bool randomPosition = true;     // Spawn aleatório ou em círculo?
    
    [Header("Controle de Início - CUTSCENE")]
    public PlayableDirector cutsceneInicial;  // Arraste a cutscene de início aqui
    public bool waitForCutscene = true;       // Espera a cutscene terminar?
    
    [Header("Spawn em Linha (se randomPosition = false)")]
    public bool spawnInLine = false;       // Spawn em linha reta?
    public float lineSpacing = 2f;         // Espaçamento entre espinhos na linha
    
    [Header("Referências")]
    public Transform player;               // Arraste o player OU deixe vazio (auto-detecta)
    public BossHealth bossHealth;          // Arraste o BossHealth OU deixe vazio (auto-detecta)
    
    private float attackTimer = 0f;
    private bool isDead = false;
    private bool isActive = false;         // Controla se está ativo
    
    void Start()
    {
        // NÃO MEXE NO TIME.TIMESCALE AQUI - deixa a cutscene controlar
        
        // Auto-detecta o player se não foi arrastado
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
        
        // TENTA DETECTAR BOSSHEALTH DE VÁRIAS FORMAS
        if (bossHealth == null)
        {
            // 1. Tenta no mesmo GameObject
            bossHealth = GetComponent<BossHealth>();
            
            // 2. Se não achou, tenta nos filhos
            if (bossHealth == null)
            {
                bossHealth = GetComponentInChildren<BossHealth>();
            }
            
            // 3. Se não achou, tenta no pai
            if (bossHealth == null)
            {
                bossHealth = GetComponentInParent<BossHealth>();
            }
            
            // 4. Última tentativa: busca em toda a cena
            if (bossHealth == null)
            {
                bossHealth = FindObjectOfType<BossHealth>();
            }
            
            if (bossHealth != null)
            {
                Debug.Log($"✅ BossHealth detectado em: {bossHealth.gameObject.name}");
            }
            else
            {
                Debug.LogError("❌ BossHealth NÃO ENCONTRADO! Arraste manualmente no Inspector.");
            }

            BossSpikeHealth spikeHealth = GetComponent<BossSpikeHealth>();
            if (spikeHealth != null)
            {
                spikeHealth.OnHalfHealth += IncreaseDifficulty;
            }
        }
        
        // CONTROLA SE ESPERA CUTSCENE OU COMEÇA DIRETO
        if (waitForCutscene && cutsceneInicial != null)
        {
            isActive = false;
            // Registra evento quando a cutscene terminar
            cutsceneInicial.stopped += OnCutsceneFinished;
            Debug.Log("⏸️ BossSpikeAttack esperando cutscene terminar...");
        }
        else if (waitForCutscene && cutsceneInicial == null)
        {
            // Se marcou para esperar mas não configurou cutscene
            Debug.LogWarning("⚠️ Wait For Cutscene está TRUE mas Cutscene Inicial está vazia! Ativando ataques direto.");
            isActive = true;
            attackTimer = attackCooldown;
        }
        else
        {
            // Começa atacando direto
            isActive = true;
            attackTimer = attackCooldown;
            Debug.Log("▶️ BossSpikeAttack ATIVO desde o início!");
        }
    }
    
    void OnDestroy()
    {
        // Remove o evento quando o objeto for destruído
        if (cutsceneInicial != null)
        {
            cutsceneInicial.stopped -= OnCutsceneFinished;
        }
    }
    
    // Chamado automaticamente quando a cutscene termina
    void OnCutsceneFinished(PlayableDirector director)
    {
        // NÃO MEXE NO TIME.TIMESCALE - a cutscene já controla isso
        ActivateAttack();
        Debug.Log("🎬 Cutscene terminou! Ataques de espinho ativados!");
    }
    
    // Método público para ATIVAR o ataque manualmente (se precisar)
    public void ActivateAttack()
    {
        isActive = true;
        attackTimer = firstAttackDelay;  // Usa o delay curto no primeiro ataque
        Debug.Log($"▶️ BossSpikeAttack ATIVADO! Primeiro ataque em {firstAttackDelay}s");
    }
    
    void Update()
    {
        // Só ataca se estiver ativo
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

        // 🌵 Spawna os espinhos normais com tamanhos variados
        for (int i = 0; i < spikesPerAttack; i++)
        {
            Vector3 spawnPos = CalculateSpawnPosition(i);

            GameObject spikeObj = Instantiate(spikePrefab, spawnPos, Quaternion.identity);
            Spike spike = spikeObj.GetComponent<Spike>();

            if (spike != null)
            {
                BossSpikeHealth spikeBoss = GetComponent<BossSpikeHealth>();
                if (spikeBoss != null)
                    spike.StartSpikeAttack(spikeBoss);
                else
                    spike.StartSpikeAttack(bossHealth);
            }

            // aplica variação de tamanho
            RandomizeSpikeSize(spikeObj.transform);
        }

        // 🌵 Spawna um espinho extra na posição do player
        if (player != null)
        {
            GameObject spikeObj = Instantiate(spikePrefab, player.position, Quaternion.identity);
            Spike spike = spikeObj.GetComponent<Spike>();

            if (spike != null)
            {
                BossSpikeHealth spikeBoss = GetComponent<BossSpikeHealth>();
                if (spikeBoss != null)
                    spike.StartSpikeAttack(spikeBoss);
                else
                    spike.StartSpikeAttack(bossHealth);
            }

            // aplica variação de tamanho nesse também
            RandomizeSpikeSize(spikeObj.transform);
        }

        Debug.Log($"🌵 Boss spawnou {spikesPerAttack} espinhos + 1 no player!");
    }


    void RandomizeSpikeSize(Transform spikeTransform)
    {
        if (spikeTransform == null) return;

        float randomScale = Random.Range(minSpikeScale, maxSpikeScale);
        spikeTransform.localScale = new Vector3(randomScale, randomScale, 1f);

        // ajusta hitbox proporcionalmente
        BoxCollider2D col = spikeTransform.GetComponent<BoxCollider2D>();
        if (col != null)
            col.size *= randomScale;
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

    


    void IncreaseDifficulty()
    {
        spawnRadius += 1f;
        spikesPerAttack = Mathf.Max(2, spikesPerAttack + 2); 
        Debug.Log($"🔥 Dificuldade aumentou! Novo raio: {spawnRadius}, espinhos por ataque: {spikesPerAttack}");
    }

    public void SetDead()
    {
        isDead = true;
    }
}