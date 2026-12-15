using UnityEngine;

// Steering davranışları (9. hafta karşılığı, sade sürüm): Seek, Flee, Evade, Wander
// Her biri Vehicle'a uygulanacak kuvveti döndürür (yalnızca XZ düzlemi).
public static class SteeringBehaviors
{
    // Hedefe doğru en yüksek hızla: istenen hız - mevcut hız
    public static Vector3 Seek(Vehicle v, Vector3 target)
    {
        Vector3 desired = Flat(target - v.Position).normalized * v.maxSpeed;
        return desired - v.Velocity;
    }

    // Hedeften uzağa; panik mesafesinin dışındaysa kuvvet yok
    public static Vector3 Flee(Vehicle v, Vector3 threat, float panicDistance)
    {
        Vector3 away = Flat(v.Position - threat);
        if (away.magnitude > panicDistance) return Vector3.zero;
        Vector3 desired = away.normalized * v.maxSpeed;
        return desired - v.Velocity;
    }

    // Takipçinin gideceği yerden kaç: tahmin süresi uzaklıkla orantılı
    public static Vector3 Evade(Vehicle v, Vector3 pursuerPos, Vector3 pursuerVel, float panicDistance)
    {
        Vector3 toPursuer = Flat(pursuerPos - v.Position);
        float lookAhead = toPursuer.magnitude / (v.maxSpeed + Flat(pursuerVel).magnitude + 0.001f);
        Vector3 predicted = pursuerPos + Flat(pursuerVel) * lookAhead;
        return Flee(v, predicted, panicDistance + Flat(pursuerVel).magnitude * lookAhead);
    }

    // Önde bir çember, çember üstünde titreyen bir hedef
    public static Vector3 Wander(Vehicle v, ref Vector3 wanderTarget, float radius, float distance, float jitter)
    {
        float j = jitter * Time.fixedDeltaTime;
        wanderTarget += new Vector3(Random.Range(-1f, 1f) * j, 0f, Random.Range(-1f, 1f) * j);
        wanderTarget = Flat(wanderTarget).normalized * radius;

        Vector3 localTarget = wanderTarget + Vector3.forward * distance;
        Vector3 worldTarget = v.transform.TransformPoint(localTarget);
        return Seek(v, worldTarget);
    }

    static Vector3 Flat(Vector3 a) => new Vector3(a.x, 0f, a.z);
}
