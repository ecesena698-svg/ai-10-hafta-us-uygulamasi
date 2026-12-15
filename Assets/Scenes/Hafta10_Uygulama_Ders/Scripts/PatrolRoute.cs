// Assets/Scenes/Hafta10_Uygulama_Ders/Scripts/PatrolRoute.cs
using UnityEngine;
using UnityEngine.AI;

// Hareket katmanı: waypoint'ler arasında döngüyle devriye (5. hafta), yolu NavMesh bulur (4. hafta)
[RequireComponent(typeof(NavMeshAgent))]
public class PatrolRoute : MonoBehaviour
{
    public Transform[] points;          // N1..N4
    public float patrolSpeed = 2f;
    public float arriveRadius = 0.6f;   // noktaya bu kadar yaklaşınca sıradakine geç

    [Tooltip("İşaretliyse devriyeyi kendisi yürütür. Karar katmanı eklenince kaldırın.")]
    public bool selfDrive = true;

    NavMeshAgent agent;
    int index;                          // sıradaki noktanın numarası

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (selfDrive) Patrol();
    }

    // Karar katmanı (FSM ya da Behavior Graph) bu metodu her karede çağırır
    public void Patrol()
    {
        if (points.Length == 0) return;

        Vector3 toPoint = points[index].position - transform.position;
        toPoint.y = 0f;                                     // yalnızca XZ düzleminde ölç
        if (toPoint.magnitude < arriveRadius)
            index = (index + 1) % points.Length;            // döngü: N4'ten sonra N1

        agent.speed = patrolSpeed;
        agent.SetDestination(points[index].position);
    }

    // Scene görünümünde rotayı sarı çizgiyle göster
    void OnDrawGizmos()
    {
        if (points == null) return;
        Gizmos.color = Color.yellow;
        for (int i = 0; i < points.Length; i++)
        {
            Transform a = points[i];
            Transform b = points[(i + 1) % points.Length];
            if (a != null && b != null) Gizmos.DrawLine(a.position, b.position);
        }
    }
}
