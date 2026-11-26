using UnityEngine;
using System.Collections.Generic;
using System;

public class Chromosome
{
    public enum Direction { N, NE, E, SE, S, SW, W, NW };
    public enum Distance { Imminent, Near, Medium, Far };


    public Direction NearestEnemyDir;
    public Direction NearestFriendDir;

    public Distance NearestEnemyDist;
    public Distance NearestFriendDist;


    public static int DNALength()
    {
        return Enum.GetNames(typeof(Direction)).Length * Enum.GetNames(typeof(Distance)).Length  * 2;
    }

    public static int ToID(Chromosome c)
    {
        int v1 = Enum.GetNames(typeof(Chromosome.Direction)).Length;
        int v2 = Enum.GetNames(typeof(Chromosome.Distance)).Length;

        int s1a = (int)c.NearestEnemyDir;
        int s1b = (int)c.NearestFriendDir;
        int s2a = (int)c.NearestEnemyDist;
        int s2b = (int)c.NearestFriendDist;

        return (v2  * s1a * s1b) +  s2a * s2b;
    }

    public static Direction ToDir(Vector3 d)
    {
        float angle = Vector2.SignedAngle(new Vector2(0, 1), Vector2.Normalize(new Vector2(d.x, d.y)));
        float n = ((angle % 360) + 360) % 360; // normalize to 360
        return (Direction)((int)((n + 22.5f) / 45) % 8);
    }

    public static Distance ToDist(float d)
    {
        return (Distance)Mathf.FloorToInt((d/400f) * 3f);
    }

    public Chromosome Clone()
    {
        return (Chromosome)this.MemberwiseClone();
    }
}