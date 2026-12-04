/* import the feature of Unity Engine */
using UnityEngine;

// Create a class called PlayerMovement and use base class in Unity called Mono Behaviour
public class PlayerMovement : MonoBehaviour
{
    // this will show a title in Unity Inspector easy to manage variable
    /*define the player's movement speed
public can let other Class or Unity Inspector to visit
float means decimal data type
moveSpeed is a variable name
5f is the default movement speed
*/
    [Header("Movement Setting")]
    public float moveSpeed = 5f;

    [Header("Shooting Setting")]
    public GameObject bulletPrefab; // Reference to the bullet prefab
    public Transform gunPoint; // use to define the position of bullet generated

    private Rigidbody2D rb; //store the Rigidbody2D inside player Rigidbody2D is the physical body of player

    // store the movement direction of player
    // use Vector 2 cause 2D game only have 2 direction(X,Y)
    private Vector2 moveInput;

    // Get the Rigidbody2D component at current game object and store it inside 'rb' variable
    // Start() is a Unity lifeCycle method and it will run when game start
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    /* Read the movement input of player
    float moveX = Input.GetAxisRaw("Horizontal") will read the horizontal input of player
    float moveY = Input.GetAxisRaw("Vertical") will read the vertical input of player
    new Vector2(moveX, moveY) will combine the input of X and Y into 2D direction
    .normalized is used to Normalize input vector to prevent faster diagonal movement
    */

    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        moveInput = new Vector2(moveX, moveY).normalized;

        //the aiming input logic

        Vector3 mousePos = Input.mousePosition;
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mousePos);
        Vector2 lookDirection = mouseWorldPos - transform.position;
        float angle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        // the firing input logic

        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        Instantiate(bulletPrefab, gunPoint.position, transform.rotation);
    }

    // the function that control the player movement
    /*why don't put inside the Update()?
        because Update() will run in every frame good for reading input
        and fixedUpdate() will run at fixed intervels used to handle physical calculating */
    // inside is the linear velocity of player (movement * speed)
    void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
    }
}
