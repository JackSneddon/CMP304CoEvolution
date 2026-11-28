using UnityEngine;
using System.Collections.Generic;
using System;

public class Chromosome
{
    public enum Direction : int{ N, NE, E, SE, S, SW, W, NW };
    public enum Distance : int{ Imminent, Near, Medium, Far };


    public Direction NearestEnemyDir;
    public Direction NearestFriendDir;
    public Direction NearestBerryDir;

    public Distance NearestEnemyDist;
    public Distance NearestFriendDist;
    public Distance NearestBerryDist;

    public static float[] distSpeeds;

    public static int DNALength()
    {
        return Enum.GetNames(typeof(Direction)).Length * Enum.GetNames(typeof(Distance)).Length * Enum.GetNames(typeof(Direction)).Length * Enum.GetNames(typeof(Distance)).Length * Enum.GetNames(typeof(Direction)).Length * Enum.GetNames(typeof(Distance)).Length;
    }

    public static int ToID(Chromosome c)
    {
        // using mixed radix
        return (int)c.NearestEnemyDir * 4096 + (int)c.NearestFriendDir * 512 + (int)c.NearestBerryDir * 64 + (int)c.NearestEnemyDist * 16 + (int)c.NearestFriendDist * 4 + (int)c.NearestBerryDist;
    }

    public static Direction ToDir(Vector3 d)
    {
        float angle = -Vector2.SignedAngle(new Vector2(0, 1), Vector2.Normalize(new Vector2(d.x, d.y)));
        float n = ((angle % 360) + 360) % 360; // normalize to 360
        return (Direction)((int)((n + 22.5f) / 45) % 8);
    }

    public static Vector2 FromDir(Direction d)
    {
        float rad = (int)d * 45f * Mathf.Deg2Rad;
        return new Vector2(Mathf.Sin(rad), Mathf.Cos(rad));
    }

    public static Distance ToDist(float d, float incomingSpeed)
    {
        float secs = Mathf.Sqrt(d) /(incomingSpeed * Manager.dt);
        return secs < distSpeeds[0] ? Distance.Imminent : secs < distSpeeds[1] ? Distance.Near : secs < distSpeeds[2] ? Distance.Medium : Distance.Far;
    }

    public static float FromDist(Distance d, float assumedSpeed)
    {
        if (d == Distance.Far) return assumedSpeed * distSpeeds[2] * 2f * Manager.dt;

        return distSpeeds[(int)d] * assumedSpeed * Manager.dt;
    }

    public Chromosome Clone()
    {
        return (Chromosome)this.MemberwiseClone();
    }
}