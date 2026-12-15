// Assets/Scenes/Hafta10_Uygulama_Ders/Scripts/GameLoop.cs
using UnityEngine;
using UnityEngine.SceneManagement;

// Oyunun kuralları: eşya toplama, Kaçak'ı yakalama, bekçiye yakalanma, çıkış
public class GameLoop : MonoBehaviour
{
    public Transform player;
    public Transform guard;
    public Transform runaway;
    public Transform exit;
    public Transform[] items;           // Esya_1, Esya_2
    public float touchDistance = 1.2f;

    int collected;
    bool won;

    void Update()
    {
        if (won) return;

        foreach (Transform item in items)
        {
            if (item.gameObject.activeSelf && Near(item))
            {
                item.gameObject.SetActive(false);   // eşya toplandı
                collected++;
            }
        }

        if (runaway.gameObject.activeSelf && Near(runaway))
        {
            runaway.gameObject.SetActive(false);    // Kaçak yakalandı, taşıdığı eşya alındı
            collected++;
        }

        if (Near(guard))
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);   // yakalandık: baştan

        if (collected == items.Length + 1 && Near(exit))
            won = true;
    }

    // Oyuncu bu nesneye dokunacak kadar yakın mı? (yalnızca XZ düzleminde)
    bool Near(Transform t)
    {
        Vector3 d = t.position - player.position;
        d.y = 0f;
        return d.magnitude < touchDistance;
    }

    // Ekranın sol üstünde durum yazısı
    void OnGUI()
    {
        GUI.skin.label.fontSize = 24;
        int total = items.Length + 1;
        string text = won ? "Kazandın!"
                    : collected == total ? "Çıkışa git!"
                    : "Toplanan: " + collected + " / " + total;
        GUI.Label(new Rect(16, 16, 400, 40), text);
    }
}
