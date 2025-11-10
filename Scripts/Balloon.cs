
using UnityEngine;
using TMPro;

public class Balloon : MonoBehaviour
{
    [Header("Effects & UI")]
    public GameObject burstEffect;            // Particle effect prefab
    public GameObject floatingTextPrefab;     // Prefab for floating score text
    public ParticleSystem healEffect;         // Optional heal particle effect for First Aid
    public float textLifetime = 2f;           // Time before floating text disappears

    [Header("Gameplay")]
    public int scoreValue = 1;                // Assigned by BalloonSpawner
    public string balloonType;                // e.g. "normal", "dark", "firstAid"

    [System.Obsolete]
    void OnMouseDown()
    {
        Pop();
    }

    [System.Obsolete]
    
    void Pop()
{
    // --- Burst effect ---
    if (burstEffect != null)
    {
        GameObject burst = Instantiate(burstEffect, transform.position, Quaternion.identity);
        Destroy(burst, 2f);
    }

    // --- Main logic: Different behavior per balloon type ---
    if (GameManager.instance != null)
    {
        switch (balloonType)
        {
            case "firstAid":
                // ✅ Heal only if not full
                if (GameManager.instance.health < GameManager.instance.maxHealth)
                {
                    GameManager.instance.GainHealth();

                    // Optional: Heal particle effect
                    if (healEffect != null)
                    {
                        ParticleSystem effect = Instantiate(healEffect, transform.position, Quaternion.identity);
                        effect.Play();
                        Destroy(effect.gameObject, 1.5f);
                    }

                    // ✅ Show +❤️ popup instead of +0
                    ShowFloatingText("+❤️", Color.green);
                }
                else
                {
                    // ✅ Show "❤️ FULL" message when already max
                    ShowFloatingText("❤️ FULL", new Color(0.5f, 1f, 1f)); // cyan-like color
                }
                break;

            default:
                // 🎯 Normal or score balloon
                GameManager.instance.AddScore(scoreValue);

                // Floating score text
                string sign = (scoreValue >= 0 ? "+" : "");
                Color textColor = (scoreValue >= 0) ? Color.yellow : Color.red;
                ShowFloatingText(sign + scoreValue.ToString(), textColor);
                break;
        }
    }

    // --- Destroy the balloon ---
    // Play pop sound if available
    AudioSource audio = GetComponent<AudioSource>();
    if (audio != null)
        audio.Play();

    Destroy(gameObject);
}


    // ✅ Helper function to spawn floating text
    [System.Obsolete]
    void ShowFloatingText(string message, Color color)
    {
        if (floatingTextPrefab == null) return;

        GameObject textObj = Instantiate(floatingTextPrefab, transform.position + Vector3.up * 0.7f, Quaternion.identity);
        TextMeshPro textMesh = textObj.GetComponent<TextMeshPro>();
        if (textMesh != null)
        {
            textMesh.text = message;
            textMesh.color = color;
        }

        Rigidbody2D rb = textObj.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.velocity = new Vector2(0, 0.5f);

        Destroy(textObj, textLifetime);
    }
}
