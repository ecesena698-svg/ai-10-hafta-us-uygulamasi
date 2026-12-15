using UnityEngine;

// Konuşma balonunu kameraya çevirir (9. hafta karşılığı, sade sürüm)
public class Billboard : MonoBehaviour
{
    void LateUpdate()
    {
        Camera cam = Camera.main;
        if (cam != null) transform.rotation = cam.transform.rotation;
    }
}
