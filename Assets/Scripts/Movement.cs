using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    public float speed;
    private Rigidbody2D rb;
    public InputActionReference move;
    private Vector2 moveDirection;
    private Animator anim;
    public int facingDirection = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        move.action.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        moveDirection = move.action.ReadValue<Vector2>();
        

        float hor = moveDirection.x;
        float vert = moveDirection.y;
        anim.SetFloat("Horizontal", Mathf.Abs(hor));
        anim.SetFloat("Vertical", Mathf.Abs(vert));
        if(hor>0&&transform.localScale.x < 0||hor<0 &&transform.localScale.x > 0)
        {
            facingDirection *= -1;
            transform.localScale = new Vector3(transform.localScale.x*-1, transform.localScale.y, transform.localScale.z);
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveDirection * speed;
    }

}
