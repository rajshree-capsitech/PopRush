using UnityEngine;

public class FirstAidBalloon : MonoBehaviour
{
    public int healAmount = 1; // how much health to add
    public ParticleSystem healEffect; // optional particle effect

    private void OnMouseDown()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.GainHealth(); // ✅ adds +1 health
        }

        // Optional: play heal effect
        if (healEffect != null)
        {
            ParticleSystem effect = Instantiate(healEffect, transform.position, Quaternion.identity);
            effect.Play();
            Destroy(effect.gameObject, 1.5f);
        }

        // Destroy balloon after tapping
        Destroy(gameObject);
    }
}

