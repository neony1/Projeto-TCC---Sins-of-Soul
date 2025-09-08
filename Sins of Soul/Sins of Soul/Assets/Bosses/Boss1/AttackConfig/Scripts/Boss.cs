using UnityEngine;

public class Boss : MonoBehaviour
{
    public GameObject fireballPrefab;  // Prefab da bola de fogo
    public Transform shootPoint;       // Ponto de onde sai a bola
    public float shootCooldown = 2f;   // Cooldown do ataque simples
    public float burstCooldown = 5f;   // Cooldown da rajada
    public int burstCount = 5;         // Quantas bolas na rajada
    public float burstDelay = 0.2f;    // Intervalo entre bolas da rajada

    private float shootTimer = 0f;
    private float burstTimer = 0f;

    void Update()
    {
        // Cooldowns
        shootTimer -= Time.deltaTime;
        burstTimer -= Time.deltaTime;

        // Ataque simples
        if (shootTimer <= 0f)
        {
            ShootFireball();
            shootTimer = shootCooldown;
        }

        // Rajada
        if (burstTimer <= 0f)
        {
            StartCoroutine(FireballBurst());
            burstTimer = burstCooldown;
        }
    }

    void ShootFireball()
    {
        // Instancia a bola de fogo em direção ao jogador
        GameObject fireball = Instantiate(fireballPrefab, shootPoint.position, Quaternion.identity);
        Fireball fb = fireball.GetComponent<Fireball>();
        GameObject player = GameObject.FindWithTag("Player"); // Certifique-se que o jogador tem tag "Player"
        if (player != null)
            fb.Shoot(player.transform.position);
    }

    System.Collections.IEnumerator FireballBurst()
    {
        GameObject player = GameObject.FindWithTag("Player");
        for (int i = 0; i < burstCount; i++)
        {
            if (player != null)
            {
                GameObject fireball = Instantiate(fireballPrefab, shootPoint.position, Quaternion.identity);
                Fireball fb = fireball.GetComponent<Fireball>();
                fb.Shoot(player.transform.position);
            }
            yield return new WaitForSeconds(burstDelay);
        }
    }
}
