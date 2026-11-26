using System;
using UnityEngine;

public class DNA
{


    public ICreature.MoveAction[] genes;
    public float fitness;

    private Func<int, float> calcFitness;
    private System.Random random;

    public DNA(int size, Func<int, float> fitFunc, System.Random random, bool initGeneToRandom = true)
    {
        this.random = random;
        genes = new ICreature.MoveAction[size];
        calcFitness = fitFunc;

        if(initGeneToRandom)
        {
            for(int i =0; i < genes.Length; i++)
            {
                genes[i] = (ICreature.MoveAction)random.Next(Enum.GetNames(typeof(ICreature.MoveAction)).Length);
            }
        }
    }

    public DNA Crossover(DNA otherParent)
    {
        DNA child = this.Clone();

        for(int i =0; i < child.genes.Length; i++)
        {
            child.genes[i] = (i & 1) == 1 ? child.genes[i] : otherParent.genes[i];
        }

        return child;
    }

    public void Mutate(float rate)
    {
        for(int i =0; i <genes.Length; i++)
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
        c.genes = (ICreature.MoveAction[])genes.Clone();
        return c;
    }
}