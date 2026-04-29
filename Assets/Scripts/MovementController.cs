using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;


public class MovementController : MonoBehaviour, IKnockable

{
    private Rigidbody2D player;
    public Vector2 movement;
    public float speed;
    public float jumpForce;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GetComponent<Rigidbody2D>();


    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            player.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Move();
        
    }

    private void Move()
    {
        movement.x = Input.GetAxisRaw("Horizontal");

        player.linearVelocity = new Vector2(movement.x * speed, player.linearVelocity.y);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        IInteractable interact = collision.GetComponent<IInteractable>();

        if (interact != null)
        {
            interact.Interact();
            
        }
        if (collision.CompareTag("Finish"))
        {
            UIManager.Instance.ShowWinPanel();
        }
    }
    public void ApplyKnockback()
    {
        Vector2 knockbackDir = new Vector2(-player.linearVelocity.x, 6);
        player.AddForce(knockbackDir, ForceMode2D.Impulse);
    }


    
}
