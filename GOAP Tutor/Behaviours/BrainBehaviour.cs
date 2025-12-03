using CrashKonijn.Agent.Core;
using CrashKonijn.Agent.Runtime;
using CrashKonijn.Goap.Runtime;
using UnityEngine;

namespace CrashKonijn.Docs.GettingStarted.Behaviours
{
    public class BrainBehaviour : MonoBehaviour
    {
        private AgentBehaviour agent;
        private GoapActionProvider provider;
        private GoapBehaviour goap;
        private DataBehaviour data;
        
        private void Awake()
        {
            goap = FindAnyObjectByType<GoapBehaviour>();
            agent = GetComponent<AgentBehaviour>();
            provider = GetComponent<GoapActionProvider>();
            data = GetComponent<DataBehaviour>();
            
            // This only applies to the code demo
            if (provider.AgentTypeBehaviour == null)
                provider.AgentType = goap.GetAgentType("ScriptDemoAgent");
        }

        private void Start()
        {
            provider.RequestGoal<IdleGoal, PickupPearGoal>();
        }

        private void OnEnable()
        {
            agent.Events.OnActionEnd += OnActionEnd;
        }

        private void OnDisable()
        {
            agent.Events.OnActionEnd -= OnActionEnd;
        }

        private void OnActionEnd(IAction action)
        {
            if (data.hunger > 50)
            {
                provider.RequestGoal<EatGoal>();
                return;
            }

            provider.RequestGoal<IdleGoal, PickupPearGoal>();
        }
    }
}