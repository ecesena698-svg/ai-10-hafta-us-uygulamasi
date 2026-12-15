// Assets/Scenes/Hafta10_Uygulama_Ders/Scripts/Nodes/SearchAction.cs
using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;
using Unity.Properties;

// Eylem: son görülen noktaya gider; varınca belleği siler ve Success döner.
[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Search", story: "[Agent] searches last seen position", category: "Action/Us",
    id: "b10a7e5c3d2f4a6b8c9d0e1f2a3b4c54")]
public partial class SearchAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    NavMeshAgent agent;
    Vision vision;

    protected override Status OnStart()
    {
        if (Agent.Value == null) return Status.Failure;
        agent = Agent.Value.GetComponent<NavMeshAgent>();
        vision = Agent.Value.GetComponent<Vision>();
        agent.SetDestination(vision.lastSeenPosition);   // yalnızca bir kez
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            vision.hasLastSeen = false;                  // vardık: belleği sil
            return Status.Success;
        }
        return Status.Running;
    }
}
