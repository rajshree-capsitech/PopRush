using UnityEngine;
using TMPro;

public class FloatingText : MonoBehaviour
{
    [Header("Animation Settings")]
    public float moveUpSpeed = 0.8f;     // gentle upward motion
    public float lifetime = 2f;          // total visible time
    public float scaleUp = 1.2f;         // slight pop effect

    private TextMeshPro textMesh;
    private Color startColor;
    private Vector3 initialScale;
    private float timer = 0f;

    void Start()
    {
        textMesh = GetComponent<TextMeshPro>();
        startColor = textMesh.color;
        initialScale = transform.localScale;
    }

    void Update()
    {
        timer += Time.deltaTime;
        float t = timer / lifetime;

        // Move upward smoothly
        transform.position += Vector3.up * moveUpSpeed * Time.deltaTime;

        // Scale pop effect (smooth easing)
        float scaleFactor = Mathf.Lerp(scaleUp, 1f, t);
        transform.localScale = initialScale * scaleFactor;

        // Fade out near the end of lifetime
        float alpha = Mathf.Lerp(1f, 0f, Mathf.Pow(t, 1.5f));
        textMesh.color = new Color(startColor.r, startColor.g, startColor.b, alpha);

        // Destroy automatically when time ends
        if (timer >= 0.2f)
        {   
            Debug.Log("Destroying Floating Text: " + gameObject.name, gameObject);
            Destroy(gameObject);
        }
    }
}
