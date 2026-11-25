using UnityEngine;

public class ChaseState : State
{
    Agent owner;
    public ChaseState(Agent owner) { this.owner = owner; }

    public override void Enter()
    {
        Debug.Log("Entering Chase");
    }
    public override void Execute()
    {
        Debug.Log("Entering Chase");
        owner.FollowPlayer();
    }
    public override void Exit()
    {
        Debug.Log("Entering Chase");
    }
}
