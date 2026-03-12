using System.Linq;
using UnityEngine;

public class EnemyScript : MonoBehaviour
{

    private Rigidbody2D rb;
    
    [SerializeField] private float speed = 2f; // velocidad del enemigo
    [SerializeField] private int direction = 1; // Direccion enemigo

    void Update()
    {
        rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);
    }
     void Start()
    {

        rb = GetComponent<Rigidbody2D>();


        // Ignorar colisiones con otros enemigos para que no se queden pillaos
        Collider2D myCollider = GetComponent<Collider2D>();

        // Esto busca las ranitas activas
        EnemyScript[] enemies = GameObject.FindObjectsByType<EnemyScript>(FindObjectsSortMode.None);

        foreach (EnemyScript otherEnemy in enemies)
        {
            if (otherEnemy != this) // esto es para que no se ignore a si mismo, porque sino se caeria y no chocaria contra el jugador y tal
            {
                Collider2D otherCollider = otherEnemy.GetComponent<Collider2D>();
                if (otherCollider != null)
                    Physics2D.IgnoreCollision(myCollider, otherCollider);
            }
        }
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        if (vulnerable)
        {
            Destroy(gameObject); // c muere la rana
        }
        else
        {
            collision.gameObject.GetComponent<PlayerScript>()?.Die(); // muere el player
        }
    }

    public bool vulnerable = false;


    public void FlipEnemy()
    {
        vulnerable = true;

        // rana parada
        speed = 0f;

        // voltearlo visualmente
        transform.rotation = Quaternion.Euler(0, 0, 180);

        
    }
}
