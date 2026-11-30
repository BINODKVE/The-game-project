using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthPlayer : MonoBehaviour
{
    public int health = 100;
    public Slider healthBar;

    public AudioClip hitSFX;
    public GameObject deathUI;
    public GameObject crosshair;
    public TMP_Text resultText;

    private bool isDead = false;

    void Start()
    {
        if (deathUI != null)
            deathUI.SetActive(false);

        // Health Bar को सुरुको value मिलाउने।
        if (healthBar != null)
        {
            healthBar.minValue = 0;
            healthBar.maxValue = 100;
            healthBar.value = health;
            healthBar.interactable = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isDead)
            return;

        if (collision.gameObject.CompareTag("Damage"))
        {
            DecreaseHealth(10);
        }
    }

    public void DecreaseHealth(int decreaseAmount)
    {
        if (isDead || decreaseAmount <= 0)
            return;

        health = Mathf.Clamp(health - decreaseAmount, 0, 100);

        // Health घटेपछि हरियो bar पनि घटाउने।
        if (healthBar != null)
        {
            healthBar.value = health;
        }

        Debug.Log("Player Health: " + health);

        if (health <= 0)
        {
            Die();
            return;
        }

        if (PlayerLoook.Instance != null)
            PlayerLoook.Instance.AddShake(0.1f, 0.25f);

        if (UiManager.Instance != null &&
            UiManager.Instance.hitUi != null)
        {
            UiManager.Instance.InstantiateHitUi();
        }

        if (AudioManager.Instance != null && hitSFX != null)
            AudioManager.Instance.PlaySFX(hitSFX);
    }

    public void WinGame()
    {
        if(isDead)
        {
            return;
        }
        Die();
        if (resultText != null)
        {
            resultText.text="YOU WIN!";
        }
    }

    private void Die()
    {
        isDead = true;
        if (resultText != null)
        {
            resultText.text="YOU DIED!";
        }
        if (deathUI != null)
        {
            deathUI.SetActive(true);
        }

        if (deathUI != null)
            deathUI.SetActive(true);

        if (crosshair != null)
            crosshair.SetActive(false);

        PlayerShooting shooting = GetComponent<PlayerShooting>();
        if (shooting != null)
            shooting.enabled = false;

        PlayerMovement movement = GetComponent<PlayerMovement>();
        if (movement != null)
            movement.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
    }
}