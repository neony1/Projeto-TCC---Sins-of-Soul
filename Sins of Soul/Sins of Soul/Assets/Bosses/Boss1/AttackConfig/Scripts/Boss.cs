using UnityEngine;
using System.Collections;

public class Boss : MonoBehaviour
{
    public Animator animator;          // Animator do boss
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
            StartCoroutine(ShootFireballWithAnim());
            shootTimer = shootCooldown;
        }

        // Rajada
        if (burstTimer <= 0f)
        {
            StartCoroutine(FireballBurstWithAnim());
            burstTimer = burstCooldown;
        }
    }

    IEnumerator ShootFireballWithAnim()
    {
        // Toca animação de ataque
        animator.Play("AttackDemon");

        // Espera a duração da animação antes de voltar para Idle
        float animLength = GetAnimationLength("AttackDemon");
        yield return new WaitForSeconds(animLength);

        // Instancia a fireball
        GameObject fireball = Instantiate(fireballPrefab, shootPoint.position, Quaternion.identity);
        Fireball fb = fireball.GetComponent<Fireball>();
        fb.damage = 1;
        fb.Shoot(GameObject.FindWithTag("Player").transform.position);

        // Volta para Idle
        animator.Play("IdleDemon");
    }

    IEnumerator FireballBurstWithAnim()
    {
        // Toca animação de ataque
        animator.Play("AttackDemon");

        float animLength = GetAnimationLength("AttackDemon");
        yield return new WaitForSeconds(animLength);

        GameObject player = GameObject.FindWithTag("Player");
        for (int i = 0; i < burstCount; i++)
        {
            GameObject fireball = Instantiate(fireballPrefab, shootPoint.position, Quaternion.identity);
            Fireball fb = fireball.GetComponent<Fireball>();
            fb.damage = 2;
            fb.Shoot(player.transform.position);

            yield return new WaitForSeconds(burstDelay);
        }

        // Volta para Idle
        animator.Play("IdleDemon");
    }

    float GetAnimationLength(string animName)
    {
        foreach (var clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip.name == animName)
                return clip.length;
        }
        return 0.5f; // fallback
    }
}
