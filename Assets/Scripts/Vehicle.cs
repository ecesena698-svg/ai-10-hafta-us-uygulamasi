using UnityEngine;

// Araç modeli (9. hafta karşılığı, sade sürüm): kuvvet -> ivme (a = F/m) -> hız -> konum
[DefaultExecutionOrder(100)]
[RequireComponent(typeof(CharacterController))]
public class Vehicle : MonoBehaviour
{
    public float mass = 1f;
    public float maxSpeed = 4f;
    public float maxForce = 10f;

    [HideInInspector] public Vector3 Force;   // karar katmanı her fizik adımında yazar
    public Vector3 Velocity { get; private set; }
    public Vector3 Position => transform.position;
    public Vector3 Heading => transform.forward;

    CharacterController body;

    void Awake()
    {
        body = GetComponent<CharacterController>();
    }

    void FixedUpdate()
    {
        Vector3 f = Vector3.ClampMagnitude(new Vector3(Force.x, 0f, Force.z), maxForce);
        Vector3 acceleration = f / mass;
        Velocity = Vector3.ClampMagnitude(Velocity + acceleration * Time.fixedDeltaTime, maxSpeed);

        body.Move(Velocity * Time.fixedDeltaTime);
        Velocity = new Vector3(body.velocity.x, 0f, body.velocity.z);   // engele çarpınca hız düşer

        if (Velocity.sqrMagnitude > 0.01f) transform.forward = Velocity.normalized;
        Force = Vector3.zero;
    }
}
