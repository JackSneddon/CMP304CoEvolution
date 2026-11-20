using UnityEngine;
using System.Collections.Generic;
using System;

public class Chromosome
{
    public enum Direction { N, NE, E, SE, S, SW, W, NW };
    public enum Distance { Imminent, Near, Medium, Far };
    public enum Speed { Slow, Medium, Fast };


    public Direction NearestEnemyDir;
    public Direction NearestFriendDir;

    public Distance NearestEnemyDist;
    public Distance NearestFriendDist;

    public Speed NearestEnemySpeed;
    public Speed NearestFriendSpeed;

    public static int DNALength()
    {
        return Enum.GetNames(typeof(Direction)).Length * Enum.GetNames(typeof(Distance)).Length * Enum.GetNames(typeof(Speed)).Length * 2;
    }
}