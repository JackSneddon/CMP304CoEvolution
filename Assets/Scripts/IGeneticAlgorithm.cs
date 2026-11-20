using UnityEngine;
using System.Collections.Generic;
using System;

public interface IGeneticAlgorithm
{
    /// <summary>
    /// Creates the DNA for the next generation for the requried population count
    /// </summary>
    public void NewGeneration();

    /// <summary>
    /// Calculates the fitness for each population member then re-orders population by fitness ascending
    /// </summary>
    public void CalculateFitness();

    /// <summary>
    /// Find the DNA of a parent to be used in reproduction using some heuristic
    /// </summary>
    /// <returns>Parent DNA</returns>
    private DNA ChooseParent();
}