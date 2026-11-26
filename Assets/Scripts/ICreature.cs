using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using UnityEngine;

public interface ICreature
{
    public enum MoveAction
    {
        None,
        Up,
        Down,
        Left,
        Right
    };
    public void Init(int stateSize);
    public void SetDNA(DNA dna);
    public void SetGameState(GameState state);
    public void SelectAction();
    public void ApplyAction();
}