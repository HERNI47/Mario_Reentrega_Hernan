using UnityEngine;

public class Tpizquierdaabajo : MonoBehaviour
{
    [SerializeField] private Transform tpLlegadaIzquierdaAbajo;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Rigidbody2D rb = collision.attachedRigidbody;
            if (rb != null) rb.position = tpLlegadaIzquierdaAbajo.position;
            else collision.transform.position = tpLlegadaIzquierdaAbajo.position;
        }

    }
}
