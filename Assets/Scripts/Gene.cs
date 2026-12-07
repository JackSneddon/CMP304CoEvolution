using UnityEngine;
using System.Collections.Generic;
using System;

public class Chromosome
{
    public enum Direction : int { N, E, S, W };
    public enum Distance : int { Imminent, Medium, Far };

    public Direction NearestEnemyDir;
    public Direction NearestFriendDir;
    public Direction NearestBerryDir;

    public Distance NearestEnemyDist;
    public Distance NearestFriendDist;
    public Distance NearestBerryDist;

    public static float[] distSpeeds;

    static readonly int DirCount = Enum.GetNames(typeof(Direction)).Length;
    static readonly int DistCount = Enum.GetNames(typeof(Distance)).Length;

    public static int DNALength()
    {
        return DirCount * DistCount * DirCount * DistCount * DirCount * DistCount; // 1728
    }

    public static int ToID(Chromosome c)
    {
        // using mixed radix! dirs have base 4, dists have base 3
        // order (most to least significant): EnemyDir, FriendDir, BerryDir, EnemyDist, FriendDist, BerryDist
        int id = (int)c.NearestEnemyDir;
        id = id * DirCount + (int)c.NearestFriendDir;
        id = id * DirCount + (int)c.NearestBerryDir;
        id = id * DistCount + (int)c.NearestEnemyDist;
        id = id * DistCount + (int)c.NearestFriendDist;
        id = id * DistCount + (int)c.NearestBerryDist;
        return id;
    }

    public static Direction ToDir(Vector3 d)
    {
        float angle = -Vector2.SignedAngle(new Vector2(0, 1), Vector2.Normalize(new Vector2(d.x, d.y)));
        float n = ((angle % 360) + 360) % 360; // normalize to 360
        return (Direction)((int)((n + 45f) / 90f) % 4);
    }

    public static Vector2 FromDir(Direction d)
    {
        float rad = (int)d * 90f * Mathf.Deg2Rad;
        return new Vector2(Mathf.Sin(rad), Mathf.Cos(rad));
    }

    public static Distance ToDist(float d, float incomingSpeed)
    {
        float secs = Mathf.Sqrt(d) / incomingSpeed;
        return secs < distSpeeds[0] ? Distance.Imminent : secs < distSpeeds[1] ? Distance.Medium : Distance.Far;
    }

    public static float FromDist(Distance d, float assumedSpeed)
    {
        if (d == Distance.Far) return assumedSpeed * distSpeeds[1] * 2f;

        return distSpeeds[(int)d] * assumedSpeed;
    }

    public Chromosome Clone()
    {
        return (Chromosome)this.MemberwiseClone();
    }
}