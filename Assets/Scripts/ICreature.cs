using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using UnityEngine;

public interface ICreature
{
    public void Init(int stateSize);
    public void SetDNA(DNA dna);
    protected void ApplyDNAStateRange();
    public void SetGameState(GameState state);
    public void SelectAction();

}