using UnityEngine;
using UnityEngine.SceneManagement;
public class CameraController : MonoBehaviour
{
    public Transform target;

    public Vector3 offset;

    public float rotationSpeed;

    public bool useOffset;

    public bool invertY; // cam controls

    public Transform pivot;

    public float maxViewAngle;

    public float minViewAngle;

    public float zoom = 0.5f;

    void Start()
    {
        if (!useOffset)
        {
            offset = target.position - transform.position;
        }
        pivot.position = target.position;
        //pivot.parent = target;
        pivot.parent = null;
        if(invertY)
        {
            rotationSpeed = -rotationSpeed;
        }
        //Cursor.lockState = CursorLockMode.Locked;

    }

    // because we want to see how the player moves before moving the camera
    void LateUpdate()
    {
        // pivot will move with the player
        pivot.position = target.position;
        // rotate target according to x position of mouse
        float horizontal = Input.GetAxis("Mouse X") * rotationSpeed;
        pivot.Rotate(0, horizontal, 0); 

        float vertical = Input.GetAxis("Mouse Y") * rotationSpeed;

        if(invertY)
        {             
            pivot.Rotate(vertical, 0, 0);
        }
        else
        {
            pivot.Rotate(-vertical, 0, 0);
        }

        // limit camera rotation

        if(pivot.rotation.eulerAngles.x > maxViewAngle && pivot.rotation.eulerAngles.x < 180f)
        {
            pivot.rotation = Quaternion.Euler(maxViewAngle, 0, 0);
        }

        if(pivot.rotation.eulerAngles.x > 180f && pivot.rotation.eulerAngles.x < 360f + minViewAngle)
        {
            pivot.rotation = Quaternion.Euler(360f + minViewAngle, 0, 0);
        }

        float desiredYAngle = pivot.eulerAngles.y;
        float desiredXAngle = pivot.eulerAngles.x;

        Quaternion rotation = Quaternion.Euler(desiredXAngle, desiredYAngle, 0);

        transform.position = target.position - (rotation * offset);

        // so that the camera doesn't glitch below the playing field
        // instead of glitching we go closer to the player
        if(transform.position.y < target.position.y)
        {
            transform.position = new Vector3(transform.position.x, target.position.y - zoom, transform.position.z);
        }
        transform.LookAt(target);
    }
}