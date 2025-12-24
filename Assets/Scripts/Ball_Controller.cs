using UnityEngine;
using System.Collections;

public class Ball_Controller : MonoBehaviour
{
    public float jumpForce;
    bool isGrounded = false;

    public Rigidbody RB;
    public float moveForce;
    float xInput, zInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RB = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        xInput = Input.GetAxis("Horizontal");
        zInput = Input.GetAxis("Vertical");
        Move();

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            isGrounded = false;
            Jump();
        }
    }

    void Move()
    {
        RB.AddForce(new Vector3(xInput, 0, zInput) * moveForce);
    }

    void Jump()
    {
        RB.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("ground"))
        {
            isGrounded = true;   
        }
    }
    
}
