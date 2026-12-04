using UnityEngine;

public class GravitationalPull2D : MonoBehaviour
{
    [Header("Gravity Settings")]
    [SerializeField] private LayerMask pullableLayer;
    [SerializeField] private float gravityIntensity = 10f;
    [SerializeField] private float influenceRange = 10f;

    private void FixedUpdate()
    {
        // Find all objects with colliders inside the gravity range
        Collider2D[] objectsInRange = Physics2D.OverlapCircleAll(transform.position, influenceRange, pullableLayer);

        foreach (Collider2D col in objectsInRange)
        {
            Rigidbody2D rb = col.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                // Calculate direction vector from the object to the center of gravity
                Vector2 direction = (Vector2)transform.position - rb.position;
                float distance = direction.magnitude;

                // Prevent division by zero if the object sits perfectly at the center
                if (distance == 0f) continue;

                // Normalize direction and calculate force strength over distance
                Vector2 pullForce = direction.normalized * (gravityIntensity / distance);

                // Apply continuous force
                rb.AddForce(pullForce, ForceMode2D.Force);
            }
        }
    }
}