using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class VehicleController : MonoBehaviour
{
    public float acceleration = 18f;
    public float turnSpeed = 65f;
    public float maxSpeed = 22f;
    Rigidbody body;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.mass = 1200f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void FixedUpdate()
    {
        float throttle = Input.GetAxis("Vertical");
        float steering = Input.GetAxis("Horizontal");
        if (body.velocity.magnitude < maxSpeed || throttle < 0)
            body.AddForce(transform.forward * throttle * acceleration, ForceMode.Acceleration);
        if (body.velocity.sqrMagnitude > 0.2f)
            body.MoveRotation(body.rotation * Quaternion.Euler(0, steering * turnSpeed * Time.fixedDeltaTime, 0));
    }
}
