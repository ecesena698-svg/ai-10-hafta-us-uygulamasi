// Assets/Scenes/Hafta10_Uygulama_Ders/Scripts/Vision.cs
using UnityEngine;

// Algı katmanı: görüş konisi (nokta çarpımı), görüş hattı (raycast) ve bellek
public class Vision : MonoBehaviour
{
    [Header("Görme")]
    public float viewDistance = 10f;
    [Range(0f, 360f)] public float viewAngle = 120f;

    [Header("Bellek (Play modunda izleyin)")]
    public bool hasLastSeen;            // bellekte son görülen nokta var mı?
    public Vector3 lastSeenPosition;    // son görülen nokta

    [Header("Test (yalnızca Adım 3)")]
    public Transform testTarget;
    public bool testResult;

    void Update()
    {
        if (testTarget != null) testResult = CanSee(testTarget);
    }

    public bool CanSee(Transform target)
    {
        if (target == null) return false;

        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f;
        float distance = toTarget.magnitude;

        // 1. Mesafe
        if (distance > viewDistance) return false;

        // 2. Koni: bakış yönü ile hedef yönünün nokta çarpımı = cos(aradaki açı)
        float cosHalfAngle = Mathf.Cos(viewAngle / 2f * Mathf.Deg2Rad);
        if (Vector3.Dot(transform.forward, toTarget.normalized) < cosHalfAngle) return false;

        // 3. Görüş hattı: ışın hedeften önce başka bir şeye çarpıyorsa arada engel var
        if (Physics.Raycast(transform.position, toTarget.normalized, out RaycastHit hit, distance)
            && hit.transform != target)
            return false;

        lastSeenPosition = target.position;   // gördü: belleğe yaz
        hasLastSeen = true;
        return true;
    }

    // Bekçi seçiliyken koninin iki kenarını ve son görülen noktayı çiz
    void OnDrawGizmosSelected()
    {
        Vector3 left = Quaternion.Euler(0f, -viewAngle / 2f, 0f) * transform.forward;
        Vector3 right = Quaternion.Euler(0f, viewAngle / 2f, 0f) * transform.forward;
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, left * viewDistance);
        Gizmos.DrawRay(transform.position, right * viewDistance);

        if (hasLastSeen)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(lastSeenPosition, 0.4f);
        }
    }
}
