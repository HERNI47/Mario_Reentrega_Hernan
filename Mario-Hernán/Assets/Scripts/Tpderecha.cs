using UnityEngine;

public class Tpderecha : MonoBehaviour
{
    [SerializeField] private Transform tpLlegadaDerecha;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Rigidbody2D rb = collision.attachedRigidbody;
            if (rb != null) rb.position = tpLlegadaDerecha.position;
            else collision.transform.position = tpLlegadaDerecha.position;
        }

        
    }
}
