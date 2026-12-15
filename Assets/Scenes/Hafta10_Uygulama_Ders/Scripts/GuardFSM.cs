// Assets/Scenes/Hafta10_Uygulama_Ders/Scripts/GuardFSM.cs
using UnityEngine;
using UnityEngine.AI;

// Karar katmanı: üç durumlu sonlu durum makinesi (7. hafta)
public class GuardFSM : MonoBehaviour
{
    public enum State { Devriye, Kovala, Ara }

    public Transform target;            // Oyuncu
    public float chaseSpeed = 3.5f;
    public State state;                 // Play modunda Inspector'dan izleyin

    NavMeshAgent agent;
    Vision vision;
    PatrolRoute route;
    TextMesh bubble;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        vision = GetComponent<Vision>();
        route = GetComponent<PatrolRoute>();
        bubble = GetComponentInChildren<TextMesh>();
        Enter(State.Devriye);
    }

    void Update()
    {
        bool sees = vision.CanSee(target);   // algı her karede bir kez sorulur

        switch (state)
        {
            case State.Devriye:
                if (sees) Enter(State.Kovala);
                else route.Patrol();
                break;

            case State.Kovala:
                if (!sees) Enter(State.Ara);
                else agent.SetDestination(target.position);
                break;

            case State.Ara:
                if (sees) Enter(State.Kovala);
                else if (!agent.pathPending && agent.remainingDistance < 0.5f)
                {
                    vision.hasLastSeen = false;     // vardık: belleği sil
                    Enter(State.Devriye);
                }
                break;
        }
    }

    // Bir duruma girerken yalnızca bir kez çalışır
    void Enter(State next)
    {
        state = next;
        if (next == State.Devriye)
        {
            Say("Her şey sakin.");
        }
        else if (next == State.Kovala)
        {
            agent.speed = chaseSpeed;
            Say("Seni gördüm!");
        }
        else // Ara
        {
            agent.SetDestination(vision.lastSeenPosition);
            Say("Nereye kayboldu?");
        }
    }

    void Say(string sentence)
    {
        if (bubble != null) bubble.text = sentence;
    }
}
