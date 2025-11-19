using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Image = UnityEngine.UI.Image;

public class UIHud : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private WeaponGun gun;
    [SerializeField] private Health playerHealth;
    [SerializeField] private PlayerStamina playerStamina;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI ammoText;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Slider staminaSlider;
    [SerializeField] private Image crosshair;

    void Start()
    {
        if (gun)
        {
            gun.OnAmmoChanged += HandleAmmo;
        }

        if (playerHealth)
        {
            playerHealth.OnHealthChanged += HandleHealth;
            HandleHealth(playerHealth.Current, playerHealth.Current);
        }

        if (playerStamina)
        {
            playerStamina.OnStaminaChanged += HandleStamina;
            HandleStamina(playerStamina.Current, playerStamina.Current);
        }
    }

    void OnDestroy()
    {
        if (gun) gun.OnAmmoChanged -= HandleAmmo;
        if (playerHealth) playerHealth.OnHealthChanged -= HandleHealth;
        if (playerStamina) playerStamina.OnStaminaChanged -= HandleStamina;
    }

    void HandleAmmo(int ammo, int magSize)
    {
        if (ammoText) ammoText.text = $"{ammo}/{magSize}";
    }

    void HandleHealth(int cur, int max)
    {
        if (healthSlider)
        {
            healthSlider.maxValue = max;
            healthSlider.value = cur;
        }
    }

    void HandleStamina(int cur, int max)
    {
        if (staminaSlider)
        {
            staminaSlider.maxValue = max;
            staminaSlider.value = cur;
        }
    }
}




