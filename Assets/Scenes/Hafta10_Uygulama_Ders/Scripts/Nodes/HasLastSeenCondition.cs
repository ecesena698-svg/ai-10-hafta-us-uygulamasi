// Assets/Scenes/Hafta10_Uygulama_Ders/Scripts/Nodes/HasLastSeenCondition.cs
using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

// Koşul: ajanın belleğinde son görülen nokta var mı?
[Serializable, GeneratePropertyBag]
[Condition(name: "Has Last Seen", story: "[Agent] has last seen position", category: "Conditions/Us",
    id: "b10a7e5c3d2f4a6b8c9d0e1f2a3b4c51")]
public partial class HasLastSeenCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    public override bool IsTrue()
    {
        if (Agent.Value == null) return false;
        Vision vision = Agent.Value.GetComponent<Vision>();
        return vision != null && vision.hasLastSeen;
    }
}
