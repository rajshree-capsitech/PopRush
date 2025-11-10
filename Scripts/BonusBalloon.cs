
using UnityEngine;

public class BonusBalloon : MonoBehaviour
{
    [Header("Mini Balloons Settings")]
    public GameObject miniBalloonPrefab;
    public int miniBalloonCount = 5;
    public float miniBalloonForce = 0.5f; // much smaller force

    [Header("Optional")]
    public ParticleSystem burstEffect;

    [System.Obsolete]
    public void Burst()
    {
        for (int i = 0; i < miniBalloonCount; i++)
        {
            GameObject mini = Instantiate(miniBalloonPrefab, transform.position, Quaternion.identity);

            Rigidbody2D rb = mini.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.drag = 1.5f;
                rb.gravityScale = 0.1f; // make it float slowly

                float randomX = Random.Range(-1f, 1f);
                float randomY = Random.Range(0.5f, 1f);
                float randomForce = Random.Range(0.3f, 0.8f);

                Vector2 force = new Vector2(randomX, randomY) * randomForce;
                rb.AddForce(force, ForceMode2D.Impulse);
            }
        }

        if (burstEffect != null)
        {
            ParticleSystem effect = Instantiate(burstEffect, transform.position, Quaternion.identity);
            effect.Play();
            Destroy(effect.gameObject, 1.5f);
        }

        Destroy(gameObject);
    }

    [System.Obsolete]
    private void OnMouseDown()
    {
        Burst();
    }
}
