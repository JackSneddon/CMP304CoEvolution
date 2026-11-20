using System;
using Unity.VisualScripting;
using UnityEngine;

public class DNA
{
    public Chromosome[] genes;
    public float fitness;

    public DNA(int size, bool initGeneToRandom = true)
    {
        genes = new Chromosome[size];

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
        DNA child = new DNA(genes.Length, false);

        // TODO: IMPLEMENT CROSSOVER FUNCTION

        return child;
    }
}