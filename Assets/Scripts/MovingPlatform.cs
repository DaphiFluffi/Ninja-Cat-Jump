using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public CharacterController characterController;
    private Transform previousParent;

    void Start()
    {
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("OnTriggerEnter");
        if (other.CompareTag("Player"))
        {
            // Store previous parent
            previousParent = other.transform.parent;

            // Parent the character controller to the moving platform
            other.transform.parent = transform;

            // Disable the character controller while parented to the platform
            characterController.enabled = false;

            if (Input.GetButton("Jump"))
            {
                OnTriggerExit(other);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        Debug.Log("OnTriggerExit");
        if (other.CompareTag("Player"))
        {
            // Unparent the character controller from the moving platform
            other.transform.parent = previousParent;

            // Re-enable the character controller
            characterController.enabled = true;
        }
    }
}
