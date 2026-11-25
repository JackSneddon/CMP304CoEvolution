using UnityEngine;
using System.Collections.Generic;
using System;

public class GameState
{
    private Chromosome state;
    public int stateID;

    public GameState(Chromosome state)
    {
        this.state = state;
    }

    public void UpdateState(Chromosome newState)
    {
        state = newState;
        SetID();
    }

    private void SetID()
    {
        stateID = Chromosome.ToID(state);
    }

    public GameState Clone()
    {
        return (GameState)this.MemberwiseClone();
    }
}