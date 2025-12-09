using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// https://www.youtube.com/watch?v=h2d9Wc3Hhi0&list=PLiyfvmtjWC_V_H-VMGGAZi7n5E0gyhc37
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 10.0f;
    public float jumpForce = 20.0f;
    public CharacterController controller;
    public float gravityScale = 5.0f;
    public Animator anim;
    // public Transform pivot;
    public float rotateSpeed;
    public GameObject playerModel;
    private Vector3 horizontalRotation;
    private Vector3 platformMovementDelta;
    private bool canDetachFromPlatform = true; // Flag to determine if the player can detach from the platform


    private Vector3 moveDirection = Vector3.zero;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {

        // Apply platform movement delta to the player's position
        if (platformMovementDelta != Vector3.zero)
        {
            controller.Move(platformMovementDelta);
        }

        // we don't want the y value to be normalized (workaround for jumping)
        float yStore = moveDirection.y;
        moveDirection = (transform.forward * Input.GetAxis("Vertical")) + (transform.right * Input.GetAxis("Horizontal"));
        moveDirection = moveDirection.normalized * moveSpeed;
        moveDirection.y = yStore;
        if(controller.isGrounded)
        {
            moveDirection.y = 0.0f;
            if (Input.GetButtonDown("Jump"))
            {
                if (canDetachFromPlatform)
                {
                    SoundEffectManager.instance.PlaySoundEffect(SoundEffectManager.instance.soundEffects[4], transform, 2);
                    // Re-enable character controller to allow jumping
                    controller.enabled = true;
                    // Remove the character as a child of the platform
                    transform.parent = null;
                    // Apply jump force or any other action needed
                    moveDirection.y = jumpForce;
                }
            }
        }
     
        moveDirection.y = moveDirection.y + (Physics.gravity.y * gravityScale * Time.deltaTime);
        controller.Move(moveDirection * Time.deltaTime);

        // let player face the direction of the pivot
        if (moveDirection.magnitude > 0.1)
        {
            //Calculate direciton to rotate towards:
            //1) Store direction in a Variable
            //2) Calculate the direction to rotate towards (toRotation):
            horizontalRotation = new Vector3(moveDirection.x, 0f, moveDirection.z);
            Quaternion toRotation = Quaternion.LookRotation(horizontalRotation, Vector3.up);
            //Rotate from original direction => new calculated direction (toRotation):
            playerModel.transform.rotation = Quaternion.Slerp(playerModel.transform.rotation, toRotation, rotateSpeed * Time.deltaTime);
        }
        // tell the animator when we are grounded and moving 
        anim.SetBool("isGrounded", controller.isGrounded);
        anim.SetFloat("animSpeed", (Mathf.Abs(Input.GetAxis("Vertical")) + Mathf.Abs(Input.GetAxis("Horizontal"))));
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Check if the player collided with a moving platform
        if (hit.gameObject.CompareTag("MovingPlatform"))
        {
            // Get the difference in platform's movement since last frame
            platformMovementDelta = hit.gameObject.transform.position - hit.gameObject.transform.parent.position;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("MovingPlatform"))
        {
            // Update the flag based on whether the player is grounded
            canDetachFromPlatform = !controller.isGrounded;
        }
    }

}
