// Assets/Scenes/Hafta10_Uygulama_Ders/Scripts/Nodes/PatrolAction.cs
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

// Eylem: PatrolRoute ile devriye gezer. Hiç bitmez; üst dal keser.
[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Patrol", story: "[Agent] patrols", category: "Action/Us",
    id: "b10a7e5c3d2f4a6b8c9d0e1f2a3b4c52")]
public partial class PatrolAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    PatrolRoute route;

    protected override Status OnStart()
    {
        if (Agent.Value == null) return Status.Failure;
        route = Agent.Value.GetComponent<PatrolRoute>();
        return route != null ? Status.Running : Status.Failure;
    }

    protected override Status OnUpdate()
    {
        route.Patrol();
        return Status.Running;
    }
}
