using System;
using System.Collections.Generic;
using static SwapableFunctions;

public class SwapableFunctions
{
    public Manager man;
    public enum FitnessHeuristics
    {
        foragingEfficiency,
        survivalWeightedForaging,
        logBalanced,
        geometricMean,
        effectiveHealthTimesFood,
        resilienceTimesFood,
        netEnergyBalance,
        saturatingFood,
        maximin,
        explorationAdjustedSurvival,
        huntingMachine
    }

    const float EPS = 1e-4f;
    public static Dictionary<FitnessHeuristics, Func<float,float,float,float, float>> funcs = new Dictionary<FitnessHeuristics, Func<float, float, float, float, float>>()
    {
        {
            FitnessHeuristics.foragingEfficiency, (float health, float damage, float distance, float eaten) => {
            // food per unit travelled, scaled by remaining health
            return (eaten / (distance + EPS)) * health;
        } },
        {
        FitnessHeuristics.survivalWeightedForaging, (float health, float damage, float distance, float eaten) => {
            return health * (1f + eaten);
        } },
        {
        FitnessHeuristics.logBalanced, (float health, float damage, float distance, float eaten) => {
            // log compresses each term so no single one dominates
            return (float)(Math.Log(1 + health) + Math.Log(1 + distance) + Math.Log(1 + eaten));
        } },
        {
        FitnessHeuristics.geometricMean, (float health, float damage, float distance, float eaten) => {
            // zero in any term gives zero fitness, forcing balanced creatures
            return (float)Math.Pow(health * distance * eaten, 1.0 / 3.0);
        } },
        {
        FitnessHeuristics.effectiveHealthTimesFood, (float health, float damage, float distance, float eaten) => {
            // clamped so fitness is never negative
            return Math.Max(0f, health - damage) * (1f + eaten);
        } },
        {
        FitnessHeuristics.resilienceTimesFood, (float health, float damage, float distance, float eaten) => {
            // like healthOverDamage but bounded at damage = 0
            return (health / (1f + damage)) * (1f + eaten);
        } },
        {
        FitnessHeuristics.netEnergyBalance, (float health, float damage, float distance, float eaten) => {
            // energy in (food) minus movement cost
            return eaten - 0.1f * distance + health;
        } },
        {
        FitnessHeuristics.saturatingFood, (float health, float damage, float distance, float eaten) => {
            // diminishing returns on eating
            return health * (float)Math.Tanh(eaten * 0.1f) + distance;
        } },
        {
        FitnessHeuristics.maximin, (float health, float damage, float distance, float eaten) => {
            // fitness = weakest objective
            return Math.Min(health, Math.Min(distance, eaten));
        } },
        {
        FitnessHeuristics.explorationAdjustedSurvival, (float health, float damage, float distance, float eaten) => {
            return ((health + eaten) / (1f + damage)) * (float)Math.Sqrt(distance);
        } },
        {
        FitnessHeuristics.huntingMachine, (float health, float damage, float distance, float eaten) => {
            // exponential returns on eating
            return health * (float)Math.Sinh(eaten * 0.1f) + distance;
        } },
    };
}