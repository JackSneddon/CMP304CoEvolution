using UnityEngine;
using System.Collections.Generic;
using System;
using System.Linq;

public class GeneticPopulation
{
    public List<DNA> population;
    public int generation;
    public float bestFitness;
    public DNA bestGenes;

    public float mutationRate;

    private int DNALength;
    private System.Random random;

    public static float parent1TopPopulationPercent = .75f;
    public static float parent2TopPopulationPercent = .5f;
    public static bool crossoverUsesElitism = false;

    public GeneticPopulation(int populationSize, System.Random random, Func<int, float> fitFun, float mutationRate)
    {
        generation = 0;
        this.mutationRate = mutationRate;
        population = new List<DNA>();
        this.random = random;

        DNALength = Chromosome.DNALength();
        bestGenes = new DNA(DNALength, fitFun,random, false);

        for(int i = 0; i < populationSize; i++)
        {
            population.Add(new DNA(DNALength, fitFun, random, true));
        }
    }

    /// <summary>
    /// Creates the DNA for the next generation for the requried population count
    /// </summary>
    public void NewGeneration()
    {
        generation++;
        if (population.Count <= 0 || generation == 1) return;

        CalculateFitness();

        List<DNA> newPop = new List<DNA>();
        
        for(int i=0; i< population.Count; i++)
        {
            DNA p1 = crossoverUsesElitism ? bestGenes.Clone() : ChooseParent(parent1TopPopulationPercent);
            DNA p2 = ChooseParent(parent2TopPopulationPercent);

            DNA child = p1.Crossover(p2);

            child.Mutate(mutationRate);

            newPop.Add(child);
        }

        population = newPop;
    }

    /// <summary>
    /// Calculates the fitness for each population member then re-orders population by fitness ascending
    /// </summary>
    public void CalculateFitness()
    {
        DNA best = population[0];
        best.CalculateFitness(0);

        for(int i = 0; i < population.Count; i++)
        {
            if(population[i].CalculateFitness(i) > best.fitness)
            {
                best = population[i];
                best.CalculateFitness(i);
            }
        }

        bestFitness = best.fitness;
        bestGenes = best.Clone();

        population = population.OrderBy(ch => ch.fitness).ToList();
        float invPop = 1f / (float)population.Count;
        for (int i = 0; i < population.Count; i++)
        {
            population[i].fitRank = i * invPop;
        }
    }

    /// <summary>
    /// Find the DNA of a parent to be used in reproduction using some heuristic
    /// </summary>
    /// <returns>Parent DNA</returns>
    public DNA ChooseParent(float bestXpercent)
    {
        int frac = Mathf.FloorToInt(population.Count * bestXpercent);
        int randomIndex = random.Next(frac);
        return population[randomIndex + (population.Count-frac)];
    }
}