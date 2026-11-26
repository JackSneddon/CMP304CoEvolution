using UnityEngine;
using System.Collections.Generic;
using System;

public class GameState
{
    private Chromosome state;
    public int stateID;

    public GameState(Chromosome state)
    {
        UpdateState(state);
    }


    public GameState() { }

    public void UpdateState(Chromosome newState)
    {
        state = newState.Clone();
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