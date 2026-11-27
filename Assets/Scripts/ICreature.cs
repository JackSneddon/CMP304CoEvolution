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

    public static MoveAction Opposite(MoveAction action)
    {
        switch(action)
        {
            case MoveAction.Up:
                return MoveAction.Down;
            case MoveAction.Down:
                return MoveAction.Up;
            case MoveAction.Left:
                return MoveAction.Right;
            case MoveAction.Right:
                return MoveAction.Left;
        }

        return MoveAction.None;
    }

    public void Init(int stateSize);
    public void SetDNA(DNA dna);
    public void SetGameState(GameState state);
    public void SelectAction();
    public void ApplyAction();
}