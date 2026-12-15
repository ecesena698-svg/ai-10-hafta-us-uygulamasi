using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

// Eylem: ajanın balonuna (alt nesnedeki TextMesh) cümleyi yazar (9. hafta karşılığı, sade sürüm)
[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Say", story: "[Agent] says [Sentence]", category: "Action/Bekci",
    id: "b9a1c2d3e4f5a6b7c8d9e0f1a2b3c4d5")]
public partial class SayAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<string> Sentence;

    protected override Status OnStart()
    {
        if (Agent.Value == null) return Status.Failure;
        TextMesh bubble = Agent.Value.GetComponentInChildren<TextMesh>();
        if (bubble != null) bubble.text = Sentence.Value;
        return Status.Success;
    }
}
