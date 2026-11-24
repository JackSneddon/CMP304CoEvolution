using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEditor.Tilemaps;

public class GeneticPopulation
{
    public List<DNA> population;
    public int generation;
    public float bestFitness;
    public DNA bestGenes;

    public float mutationRate;

    private int DNALength;
    private System.Random random;

    public GeneticPopulation(int populationSize, System.Random random, Func<int, float> fitFun, float mutationRate)
    {
        generation = 1;
        this.mutationRate = mutationRate;
        population = new List<DNA>();
        this.random = random;

        DNALength = Chromosome.DNALength();
        bestGenes = new DNA(DNALength, fitFun, false);

        for(int i = 0; i < populationSize; i++)
        {
            population.Add(new DNA(DNALength, fitFun, true));
        }
    }

    /// <summary>
    /// Creates the DNA for the next generation for the requried population count
    /// </summary>
    public void NewGeneration()
    {
        if (population.Count <= 0) return;

        CalculateFitness();

        List<DNA> newPop = new List<DNA>();
        
        for(int i=0; i< population.Count; i++)
        {
            DNA p1 = ChooseParent();
            DNA p2 = ChooseParent();

            DNA child = p1.Crossover(p2);

            child.Mutate(mutationRate);

            newPop.Add(child);
        }

        population = newPop;
        generation++;
    }

    /// <summary>
    /// Calculates the fitness for each population member then re-orders population by fitness ascending
    /// </summary>
    public void CalculateFitness()
    {

    }

    /// <summary>
    /// Find the DNA of a parent to be used in reproduction using some heuristic
    /// </summary>
    /// <returns>Parent DNA</returns>
    public DNA ChooseParent();
}