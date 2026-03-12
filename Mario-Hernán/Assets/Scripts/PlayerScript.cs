using System.Transactions;

using UnityEngine;

using UnityEngine.InputSystem;



public class PlayerScript : MonoBehaviour

{

    private Rigidbody2D rb;

    private PlayerInput playerInput;

    



    Vector2 movementInput;  
 

    [SerializeField] private float speedX;

    [SerializeField] private float jumpForce;

    [SerializeField] private bool isGrounded; 





    void Start()

    {

        rb = GetComponent<Rigidbody2D>();

        playerInput = GetComponent<PlayerInput>();



        isGrounded = false;

        //desactiva las colisiones del propio jugador con su collider para que no salte infinito 

        Physics2D.queriesStartInColliders = false;



    }



    void Update()

    {

        movementInput = playerInput.actions["Move"].ReadValue<Vector2>(); // la action move es del imput action map




        if (movementInput.x > 0)

        {

            transform.localScale = new Vector3(1, 1,1);

        }

        if (movementInput.x < 0)

        {

            transform.localScale = new Vector3(-1, 1,1);

        }

    }

    public void Die()
    {
       
        Debug.Log("Player ha muerto");

        //Reiniciar la escena
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }


    // Todo lo que tenga que ver con el rigidbody(RB) va en fixed update 

    private void FixedUpdate()

    {

        rb.linearVelocityX = movementInput.x * speedX; 


        Vector3 origin = transform.position; // necesitamos un origin, la posicion del jugador 



        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, 0.8f); // Direccion para emitir el rayo y su longitud esto es la posicion del jugador, la direccion del vector y la longitud del raycast



        if (hit.collider == null)

        {

            isGrounded = false;

            

        }

        else

        {

            isGrounded = true;

        }

    }



    public void Jump(InputAction.CallbackContext context)

    { 

        if (context.performed && isGrounded)

        {

            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        }

    }

    

}