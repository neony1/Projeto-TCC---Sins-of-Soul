using UnityEngine;
using UnityEngine.UI;

public class StaminaSystem : MonoBehaviour
{
    public Image staminaBar;
    public float maxStamina = 100f;
    public float regenRate = 15f;
    public float attackCost = 20f;
    public float rollCost = 30f;
    public float minStaminaToUse = 20f; // valor mínimo pra poder agir

    private float currentStamina;

    void Start()
    {
        currentStamina = maxStamina;
        UpdateBar();
    }

    void Update()
    {
        if (currentStamina < maxStamina)
        {
            currentStamina += regenRate * Time.deltaTime;
            if (currentStamina > maxStamina)
                currentStamina = maxStamina;

            UpdateBar();
        }
    }

    public bool HasStamina(float amount)
    {
        return currentStamina >= amount && currentStamina >= minStaminaToUse;
    }

    public void UseStamina(float amount)
    {
        currentStamina -= amount;
        if (currentStamina < 0) currentStamina = 0;
        UpdateBar();
    }




    void UpdateBar()
    {
        if (staminaBar != null)
            staminaBar.fillAmount = currentStamina / maxStamina;
    }
}
