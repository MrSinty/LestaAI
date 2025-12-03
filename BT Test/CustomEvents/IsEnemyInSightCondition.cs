using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsEnemyInSight", story: "[Agent] sees [Player]", category: "Conditions", id: "b144d5abb957fc635c170382f0542db3")]
public partial class IsEnemyInSightCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Player;

    public override bool IsTrue()
    {
        RaycastHit hit;
        Vector3 rayDirection = Player.Value.transform.position - Agent.Value.transform.position;
        float rayDistance = Vector3.Distance(Agent.Value.transform.position, Player.Value.transform.position);

        if (Physics.Raycast(Agent.Value.transform.position, rayDirection, out hit, rayDistance))
        {
            Debug.DrawRay(Agent.Value.transform.position, rayDirection * rayDistance, Color.yellow);
            // Debug.Log($"Player is in sight of {Agent.Value.name}");
            return true;
        }
        else
        {
            Debug.DrawRay(Agent.Value.transform.position, rayDirection * 1000f, Color.red);
            // Debug.Log($"Player is NOT in sight of {Agent.Value.name}");
            return false;
        }
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
