using UnityEngine;

public class SwordSync : MonoBehaviour
{
    public Animator playerAnimator; // arraste o Animator do Player aqui
    private Animator swordAnimator;

    void Start()
    {
        swordAnimator = GetComponent<Animator>();
    }

    void Update()
    {
        // Se o Player estiver em Idle, força a espada para Idle
        if (playerAnimator.GetCurrentAnimatorStateInfo(0).IsName("PlayerIdle"))
        {
            swordAnimator.Play("SwordIdle", 0, playerAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime);
        }
    }
}
