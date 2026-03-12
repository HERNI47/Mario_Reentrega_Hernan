using UnityEngine;

public class Tpderechaabajo : MonoBehaviour
{
    [SerializeField] private Transform tpLlegadaDerechaAbajo;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Rigidbody2D rb = collision.attachedRigidbody;
            if (rb != null) rb.position = tpLlegadaDerechaAbajo.position;
            else collision.transform.position = tpLlegadaDerechaAbajo.position;
        }

    }
}
