using UnityEngine;
using System.Collections;

public class Boss : MonoBehaviour
{
    public Animator animator;
    public GameObject fireballPrefab;
    public Transform shootPoint;
    public float shootCooldown = 2f;
    public float burstCooldown = 5f;
    public int burstCount = 5;
    public float burstDelay = 0.2f;

    private float shootTimer = 0f;
    private float burstTimer = 0f;
    private bool isDead = false;  // ← ADICIONE ISSO

    void Update()
    {
        // Se está morto, não ataca
        if (isDead) return;  // ← ADICIONE ISSO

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

    // ← ADICIONE ESTE MÉTODO
    public void SetDead()
    {
        isDead = true;
        StopAllCoroutines();
    }

    IEnumerator ShootFireballWithAnim()
    {
        if (isDead) yield break;  // ← ADICIONE ISSO

        animator.Play("AttackDemon");
        float animLength = GetAnimationLength("AttackDemon");
        yield return new WaitForSeconds(animLength);

        if (isDead) yield break;  // ← ADICIONE ISSO

        GameObject fireball = Instantiate(fireballPrefab, shootPoint.position, Quaternion.identity);
        Fireball fb = fireball.GetComponent<Fireball>();
        fb.damage = 1;
        fb.Shoot(GameObject.FindWithTag("Player").transform.position);

        animator.Play("IdleDemon");
    }

    IEnumerator FireballBurstWithAnim()
    {
        if (isDead) yield break;  // ← ADICIONE ISSO

        animator.Play("AttackDemon");
        float animLength = GetAnimationLength("AttackDemon");
        yield return new WaitForSeconds(animLength);

        if (isDead) yield break;  // ← ADICIONE ISSO

        GameObject player = GameObject.FindWithTag("Player");

        for (int i = 0; i < burstCount; i++)
        {
            if (isDead) yield break;  // ← ADICIONE ISSO

            GameObject fireball = Instantiate(fireballPrefab, shootPoint.position, Quaternion.identity);
            Fireball fb = fireball.GetComponent<Fireball>();
            fb.damage = 2;
            fb.Shoot(player.transform.position);

            yield return new WaitForSeconds(burstDelay);
        }

        animator.Play("IdleDemon");
    }

    float GetAnimationLength(string animName)
    {
        foreach (var clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip.name == animName)
                return clip.length;
        }
        return 0.5f;
    }
}