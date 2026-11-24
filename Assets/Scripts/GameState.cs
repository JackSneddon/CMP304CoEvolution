using UnityEngine;
using System.Collections.Generic;
using System;

public class GameState
{
    private Chromosome state;
    public int stateID;

    public void UpdateState(Chromosome newState)
    {
        state = newState;
        SetID();
    }

    private void SetID()
    {
        int v1 = Enum.GetNames(typeof(Chromosome.Direction)).Length;
        int v2 = Enum.GetNames(typeof(Chromosome.Distance)).Length;
        int v3 = Enum.GetNames(typeof(Chromosome.Speed)).Length;

        int s1a = (int)state.NearestEnemyDir;
        int s1b = (int)state.NearestFriendDir;
        int s2a = (int)state.NearestEnemyDist;
        int s2b = (int)state.NearestFriendDist;
        int s3a = (int)state.NearestEnemySpeed;
        int s3b = (int)state.NearestFriendSpeed;

        stateID = (v2 * v3 * s1a * s1b) + (v3 * s2a * s2b) + s3a * s3b;
    }
}