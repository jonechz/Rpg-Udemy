using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateMachine
{
    public EntityState currenstate {  get; private set; }
    public bool canChangeState;


    public void Initialize(EntityState startstate)
    {
        canChangeState = true;
        currenstate = startstate;
        currenstate.Enter();
    }

    public void ChangeState(EntityState newState)
    {
        if (canChangeState == false)
            return;
        currenstate.Exit();
        currenstate = newState;
        currenstate.Enter();
    }

    public void UpdateActiveState()
    {
        currenstate.Update();
    }

    public void SwitchOffStateMachine() => canChangeState = false;
}
