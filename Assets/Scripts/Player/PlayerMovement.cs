/* This line lets the script use classes from Unity's UnityEngine namespace,
   such as MonoBehaviour, GameObject, Rigidbody2D, and Transform. */
using UnityEngine;

// This class controls the player's movement, aiming, and shooting.
// It inherits from MonoBehaviour so it can be attached to a GameObject in Unity.
public class PlayerMovement : MonoBehaviour
{
    // This displays a heading in the Unity Inspector to organize related variables.
    /* This is the player's movement speed.
       public means other scripts can access it and it appears in the Inspector.
       float is a floating-point number type used for numbers with decimals.
       moveSpeed is the variable name.
       5f is the starting movement speed. */
    [Header("Movement Setting")]
    public float moveSpeed = 5f;

    [Header("Shooting Setting")]
    // This stores the bullet prefab that will be cloned when the player shoots.
    public GameObject bulletPrefab;

    // This marks where the bullet should appear when it is created.
    public Transform gunPoint;

    // This stores the Rigidbody2D component attached to the player.
    // The Rigidbody2D is the part of the GameObject controlled by Unity's physics system.
    private Rigidbody2D rb;

    // This stores the player's input direction.
    // Vector2 is used because a 2D game uses the X and Y axes.
    private Vector2 moveInput;

    // Cached reference to the main camera for mouse aiming.
    private Camera mainCamera;

    // Start() is a Unity lifecycle method that runs once before the first frame.
    // Here, it finds the Rigidbody2D component on this GameObject and stores it in 'rb'.
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogWarning("PlayerMovement: Main Camera not found. Aiming will be disabled.");
        }
    }

    /* Update() runs once every frame and is a good place to read player input.

       Input.GetAxisRaw("Horizontal") reads left/right input.
       Input.GetAxisRaw("Vertical") reads up/down input.
       new Vector2(moveX, moveY) combines both values into one 2D direction.
       .normalized keeps the direction the same but limits its length to 1,
       which prevents diagonal movement from being faster than normal movement. */
    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        moveInput = new Vector2(moveX, moveY).normalized;

        // Aiming logic:
        // Input.mousePosition gives the mouse position on the screen.
        // ScreenToWorldPoint converts that screen position into a position in the game world.
        // Subtracting the player's position gives the direction from the player to the mouse.
        // Atan2 calculates the angle of that direction, and the player rotates to face the mouse.
        if (mainCamera != null)
        {
            Vector3 mousePos = Input.mousePosition;
            Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(mousePos);
            Vector2 lookDirection = mouseWorldPos - transform.position;
            float angle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        // Shooting logic:
        // GetMouseButtonDown(0) checks whether the left mouse button was pressed this frame.
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    // This creates a bullet at the gun point and gives it the player's current rotation.
    void Shoot()
    {
        Instantiate(bulletPrefab, gunPoint.position, transform.rotation);
    }

    // This method controls the player's physics-based movement.
    /* Movement is applied here instead of Update() because:
       - Update() runs once per frame and is good for reading input.
       - FixedUpdate() runs at fixed time intervals and is better for physics calculations
         involving a Rigidbody2D. */
    // linearVelocity sets how fast and in what direction the Rigidbody2D moves.
    void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
    }
}
