using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public Transform[] patrolPoints;
    public int targetPoint;
    public float speed;
    public Animator anim;

    private float yPosition;
    private Vector3 targetPosition;

    // Start is called before the first frame update
    void Start()
    {
        targetPoint = 0;   
        yPosition = transform.position.y;
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        // Calculate the target position with the correct y-coordinate
        Vector3 targetPosition = new Vector3(patrolPoints[targetPoint].position.x, transform.position.y, patrolPoints[targetPoint].position.z);

        // Check if the object is close enough to the target position
        if (Vector3.Distance(transform.position, targetPosition) <= 0.1f)
        {
            ChangeTargetPoint();
        }

        // Move towards the target point while preserving y-position
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
    }


    private void ChangeTargetPoint()
    {
        targetPoint++;

        if (targetPoint >= patrolPoints.Length)
        {
            targetPoint = 0;
        }

        if (targetPoint == 0)
        {
            anim.SetBool("isFirstCheckPoint", true);
            anim.SetBool("isSecondCheckPoint", false);
        }
        else
        {
            anim.SetBool("isFirstCheckPoint", false);
            anim.SetBool("isSecondCheckPoint", true);
        }
    }
}
