// Assets/Scenes/Hafta10_Uygulama_Ders/Scripts/Runaway.cs
using UnityEngine;

// Kaçak: karar birkaç if, hareketi araç modeli ve steering davranışları (9. hafta)
[RequireComponent(typeof(Vehicle))]
public class Runaway : MonoBehaviour
{
    public Transform player;
    public float panicDistance = 6f;

    [Header("Wander")]
    public float wanderRadius = 1.2f;
    public float wanderDistance = 2f;
    public float wanderJitter = 40f;

    [Header("Bölge")]
    public Vector3 areaCenter = new Vector3(0f, 0f, -9f);
    public float areaRadius = 5f;

    Vehicle vehicle;
    CharacterController playerBody;     // oyuncunun hızını buradan okuruz
    Vector3 wanderTarget;

    void Awake()
    {
        vehicle = GetComponent<Vehicle>();
        playerBody = player.GetComponent<CharacterController>();
        wanderTarget = Vector3.forward * wanderRadius;
    }

    // Vehicle kuvveti FixedUpdate'te uygular; kuvveti de aynı adımda veriyoruz
    void FixedUpdate()
    {
        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        Vector3 toCenter = areaCenter - transform.position;
        toCenter.y = 0f;

        if (toPlayer.magnitude < panicDistance)
            vehicle.Force = SteeringBehaviors.Evade(vehicle, player.position, playerBody.velocity, panicDistance);
        else if (toCenter.magnitude > areaRadius)
            vehicle.Force = SteeringBehaviors.Seek(vehicle, areaCenter);
        else
            vehicle.Force = SteeringBehaviors.Wander(vehicle, ref wanderTarget,
                wanderRadius, wanderDistance, wanderJitter);
    }
}
