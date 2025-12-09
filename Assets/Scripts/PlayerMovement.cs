using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed;
    public float groundDrag;
    public float jumpForce;
    public float jumpCooldown;
    public float airDrag;
    bool readyToJump = true;

    [Header("Keybinds")]    
    public KeyCode jumpKey = KeyCode.Space;

    [Header("Animation")]
    public Animator anim;

    [Header("Ground Check")]
    public float playerHeight = 2f;
    public LayerMask whatIsGround;
    bool grounded;

    public Transform orientation;
    public Transform player;
    public Transform playerObject;
    Rigidbody rb;


    float horizontalInput;
    float verticalInput;
    Vector3 moveDir;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    private void Update()
    {
        // check if player is grounded
        grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight / 2 + 0.2f, whatIsGround);

        MyInput();
        SpeedControl();
        
        // set drag based on grounded
        if (grounded)
        {
            rb.drag = groundDrag;
        }
        else
        {
            rb.drag = 0;
        }
       
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        if (Input.GetKey(jumpKey) && readyToJump && grounded)
        {
            readyToJump = false;
            Jump();
            //delay next jump
            Invoke(nameof(ResetJump), jumpCooldown);
        }
        
    }

    private void MovePlayer()
    {
        moveDir = orientation.forward * verticalInput + orientation.right * horizontalInput;
        if(grounded)
        {
            rb.AddForce(moveDir.normalized * moveSpeed * 10f, ForceMode.Force);
        }
        // in the air
        else
        {
            rb.AddForce(moveDir.normalized * moveSpeed * 10f * airDrag, ForceMode.Force);
        }

        // tell the animator when we are grounded and moving 
        anim.SetBool("isGrounded", grounded);
        anim.SetFloat("animSpeed", Mathf.Abs(Input.GetAxis("Vertical")) + Mathf.Abs(Input.GetAxis("Horizontal")));
    }

    private void SpeedControl()
    {
        Vector3 flatVelocity = new Vector3(rb.velocity.x, 0, rb.velocity.z);

        // if faster than movement speed, limit speed
        if(flatVelocity.magnitude > moveSpeed)
        {
            Vector3 limitedVelocity = flatVelocity.normalized * moveSpeed;
            rb.velocity = new Vector3(limitedVelocity.x, rb.velocity.y, limitedVelocity.z);
        }   
    }

    private void Jump()
    {
        // reset y velocity
        rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
       
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse); //Impulse because only want to add force once
            
    }

    private void ResetJump()
    {
        readyToJump = true;
    }
}
