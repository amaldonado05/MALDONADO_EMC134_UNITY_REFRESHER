using UnityEngine;

public class CatapultLauncher : MonoBehaviour
{
    public Transform launchPoint;
    public GameObject projectilePrefab;

    public float initialVelocity = 0f;   
    public float acceleration = 15f;     
    public float timeApplied = 2f;       

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            LaunchProjectile();
        }
    }

    void LaunchProjectile()
    {
        GameObject proj = Instantiate(projectilePrefab, launchPoint.position, Quaternion.identity);

        Rigidbody rb = proj.GetComponent<Rigidbody>();

        Vector3 direction = launchPoint.forward;

        float finalSpeed = initialVelocity + (acceleration * timeApplied);

        Vector3 velocity = direction * finalSpeed;

        rb.linearVelocity = velocity;
    }
}