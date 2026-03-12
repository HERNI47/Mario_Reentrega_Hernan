using UnityEngine;

public class Tpizquierda : MonoBehaviour
{
    [SerializeField] private Transform tpLlegadaIzquierda;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Rigidbody2D rb = collision.attachedRigidbody;
            if (rb != null) rb.position = tpLlegadaIzquierda.position;
            else collision.transform.position = tpLlegadaIzquierda.position;
        }

    }
}
