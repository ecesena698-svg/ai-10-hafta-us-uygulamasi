// Assets/Scenes/Hafta10_Uygulama_Ders/Scripts/Nodes/RunAfterAction.cs
using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;
using Unity.Properties;

// Eylem: hedefi görebildiği sürece NavMesh ile kovalar (Running); kaybedince Success.
[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Run After", story: "[Agent] runs after [Target] at [Speed]", category: "Action/Us",
    id: "b10a7e5c3d2f4a6b8c9d0e1f2a3b4c53")]
public partial class RunAfterAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> Speed = new BlackboardVariable<float>(3.5f);

    NavMeshAgent agent;
    Vision vision;

    protected override Status OnStart()
    {
        if (Agent.Value == null || Target.Value == null) return Status.Failure;
        agent = Agent.Value.GetComponent<NavMeshAgent>();
        vision = Agent.Value.GetComponent<Vision>();
        agent.speed = Speed.Value;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Transform target = Target.Value.transform;
        if (!vision.CanSee(target)) return Status.Success;   // kaybetti: Ara dalına geç
        agent.SetDestination(target.position);
        return Status.Running;
    }
}
