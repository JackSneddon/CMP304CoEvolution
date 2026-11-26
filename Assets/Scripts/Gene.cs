using UnityEngine;
using System.Collections.Generic;
using System;

public class Chromosome
{
    public enum Direction : int{ N, NE, E, SE, S, SW, W, NW };
    public enum Distance : int{ Imminent, Near, Medium, Far };


    public Direction NearestEnemyDir;
    public Direction NearestFriendDir;

    public Distance NearestEnemyDist;
    public Distance NearestFriendDist;


    public static int DNALength()
    {
        return Enum.GetNames(typeof(Direction)).Length * Enum.GetNames(typeof(Distance)).Length * Enum.GetNames(typeof(Direction)).Length * Enum.GetNames(typeof(Distance)).Length;
    }

    public static int ToID(Chromosome c)
    {
        return (((int)c.NearestEnemyDir * 8 + (int)c.NearestFriendDir) * 4 + (int)c.NearestEnemyDist) * 4 + (int)c.NearestFriendDist;
    }

    public static Direction ToDir(Vector3 d)
    {
        float angle = -Vector2.SignedAngle(new Vector2(0, 1), Vector2.Normalize(new Vector2(d.x, d.y)));
        float n = ((angle % 360) + 360) % 360; // normalize to 360
        return (Direction)((int)((n + 22.5f) / 45) % 8);
    }

    public static Distance ToDist(float d)
    {
        return (Distance)Mathf.Clamp(Mathf.FloorToInt((d/Mathf.Pow(Mathf.Max(Manager.bounds.xMax, Manager.bounds.yMax),2)) * 3f),0,3);
    }

    public Chromosome Clone()
    {
        return (Chromosome)this.MemberwiseClone();
    }
}