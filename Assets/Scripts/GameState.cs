using UnityEngine;
using System.Collections.Generic;
using System;

public class GameState
{
    public Chromosome state { get; private set; }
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