using System;
using System.Collections.Generic;
using UnityEngine;

public class CrossoverFunctions
{
    public enum CrossoverMethod
    {
        // None
        FirstParent,
        SecondParent,

        // Binary
        SinglePoint,
        MultiPoint,
        UniformCrossover,
        ShuffleCrossover,

        // Value
        //Average,
        //Heuristic,
    }

    public static CrossoverMethod method = CrossoverMethod.FirstParent;

    private static System.Random random = new System.Random(8);
    private static int crossOvers = 3;

    public static Dictionary<CrossoverMethod, Func<DNA, DNA, DNA>> methods = new Dictionary<CrossoverMethod, Func<DNA, DNA, DNA>>()
    {
        {CrossoverMethod.FirstParent, (DNA a, DNA b) => { return a.Clone(); } },
        {CrossoverMethod.SecondParent, (DNA a, DNA b) => { return b.Clone(); } },

        {CrossoverMethod.SinglePoint, (DNA a, DNA b) => {
            var child = a.Clone();
            child.genes.Clear();
            int c = random.Next(a.genes.Count);
            child.genes.InsertRange(0, a.genes.GetRange(0, c));
            child.genes.InsertRange(c, b.genes.GetRange(c, a.genes.Count-c));
            return child;
        } },
        {CrossoverMethod.MultiPoint, (DNA a, DNA b) => {
            var child = a.Clone();
            child.genes.Clear();
            int rangePerCross = a.genes.Count / crossOvers;
            int leftOver = a.genes.Count % crossOvers;
            for(int i=0; i < crossOvers; i++)
            {
                int idx = Mathf.Clamp(rangePerCross*i,0,a.genes.Count);
                if((i&1)==0)
                {
                    child.genes.InsertRange(idx, a.genes.GetRange(idx, rangePerCross));
                }
                else
                {
                    child.genes.InsertRange(idx, b.genes.GetRange(idx, rangePerCross));
                }   
            }
            if(leftOver > 0)
            {
                int idx = Mathf.Clamp(rangePerCross * crossOvers,0,a.genes.Count);
                child.genes.InsertRange(idx, b.genes.GetRange(idx, leftOver));
            }

            return child;
        } },
        {CrossoverMethod.UniformCrossover, (DNA a, DNA b) => { 
            var child = a.Clone();
            for(int i=0; i <a.genes.Count; i++)
            {
                if((random.Next() & 1) == 0) // 50/50 
                {
                    child.genes[i] = b.genes[i];
                }
            }

            return child;
        } },
        {CrossoverMethod.ShuffleCrossover, (DNA a, DNA b) => {
            int n = a.genes.Count;

            // one permutation shared by both parents
            int[] perm = new int[n];
            for (int i = 0; i < n; i++) perm[i] = i;
            for (int i = n - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                int t = perm[i];
                perm[i] = perm[j];
                perm[j] = t;
            }

            var child = a.Clone();
            int c = random.Next(n); // crossover point in shuffled order

            for (int i = 0; i < n; i++)
            {
                int src = perm[i];
                child.genes[src] = (i < c) ? a.genes[src] : b.genes[src];
            }

            return child;
        } },

        //{CrossoverMethod.Average, (DNA a, DNA b) => { 
        //    var child = a.Clone();
        //    for(int i =0; i < child.genes.Count; i++)
        //    {
        //        child.genes[i] = (ICreature.MoveAction)((int)child.genes[i] + (int)b.genes[i]);
        //        child.genes[i] = (ICreature.MoveAction)((int)child.genes[i] / 2);
        //    }

        //    return child;
        //} },
        //{CrossoverMethod.Heuristic, (DNA a, DNA b) => {
        //    var child = a.Clone();
        //    for(int i =0; i < child.genes.Count;i++)
        //    {
        //        child.genes[i] = (ICreature.MoveAction)Mathf.FloorToInt(a.fitRank *  ((int)a.genes[i] -  (int)b.genes[i]) + (int)b.genes[i]);
        //    }
        //    return child;
        //} },

    };
}

public class DNA
{
    public List<ICreature.MoveAction> genes;
    public float fitness;
    public float fitRank;
    public int ogIdx;

    public Func<int, float> calcFitness;
    public System.Random random;

    public DNA(int size, Func<int, float> fitFunc, System.Random random, bool initGeneToRandom = true)
    {
        this.random = random;
        genes = new List<ICreature.MoveAction>(new ICreature.MoveAction[size] );
        calcFitness = fitFunc;

        if(initGeneToRandom)
        {
            for(int i =0; i < genes.Count; i++)
            {
                genes[i] = (ICreature.MoveAction)(random.Next(Enum.GetValues(typeof(ICreature.MoveAction)).Length));
            }
        }
    }

    public DNA Crossover(DNA otherParent)
    {
        return CrossoverFunctions.methods[CrossoverFunctions.method](this, otherParent);
    }

    public void Mutate(float rate)
    {
        for(int i =0; i <genes.Count; i++)
        {
            if(random.Next(0, 1000) * 0.001f < rate)
            {
                var moves = Enum.GetValues(typeof(ICreature.MoveAction));
                genes[i] = (ICreature.MoveAction)moves.GetValue(random.Next(0, moves.Length));
            }
        }
    }

    public float CalculateFitness(int idx)
    {
        fitness = calcFitness(idx);
        return fitness;
    }

    public DNA Clone()
    {
        DNA c = (DNA)this.MemberwiseClone();
        c.genes = new List<ICreature.MoveAction>(genes);
        return c;
    }
}