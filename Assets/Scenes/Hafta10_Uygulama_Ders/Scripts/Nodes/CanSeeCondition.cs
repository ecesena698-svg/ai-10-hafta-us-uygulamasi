// Assets/Scenes/Hafta10_Uygulama_Ders/Scripts/Nodes/CanSeeCondition.cs
using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

// Koşul: ajan hedefi görüyor mu? (Görürse Vision belleğe yazar.)
[Serializable, GeneratePropertyBag]
[Condition(name: "Can See", story: "[Agent] can see [Target]", category: "Conditions/Us",
    id: "b10a7e5c3d2f4a6b8c9d0e1f2a3b4c50")]
public partial class CanSeeCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    public override bool IsTrue()
    {
        if (Agent.Value == null || Target.Value == null) return false;
        Vision vision = Agent.Value.GetComponent<Vision>();
        return vision != null && vision.CanSee(Target.Value.transform);
    }
}
