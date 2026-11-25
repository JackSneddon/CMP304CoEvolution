using System;
using Unity.VisualScripting;
using UnityEngine;

public class DNA
{
    public Chromosome[] genes;
    public float fitness;

    private Func<int, float> calcFitness;

    public DNA(int size, Func<int, float> fitFunc, bool initGeneToRandom = true)
    {
        genes = new Chromosome[size];
        calcFitness = fitFunc;

        if(initGeneToRandom)
        {
            for(int i =0; i < genes.Length; i++)
            {
                //genes[i] = getRandomGene();
            }
        }
    }

    public DNA Crossover(DNA otherParent)
    {
        DNA child = new DNA(genes.Length, calcFitness, false);

        // TODO: IMPLEMENT CROSSOVER FUNCTION

        return child;
    }

    public void Mutate(float rate)
    {

    }

    public float CalculateFitness(int idx)
    {
        fitness = calcFitness(idx);
        return fitness;
    }

    public DNA Clone()
    {
        return (DNA)this.MemberwiseClone();
    }
}