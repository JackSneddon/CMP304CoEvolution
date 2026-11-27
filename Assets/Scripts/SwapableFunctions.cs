using System;
using System.Collections.Generic;

public class SwapableFunctions
{
    public Manager man;
    public enum FitnessHeuristics
    {
        health,
        healthOverDamage,
        healthOverDistance,
        healthTimesDistance,
        healthTimes_DamageOverDistance,
        healthTimesInverseDamageTimesDistance,
        healthSquaredPlusDistance,
        healthMinusDamage_TimesDistanceTimesEaten
    }

    public static Dictionary<FitnessHeuristics, Func<float,float,float,float, float>> funcs = new Dictionary<FitnessHeuristics, Func<float, float, float, float, float>>()
    {
        {FitnessHeuristics.health, (float health, float damage, float distance, float eaten) => {
            return health;
        } },
        {FitnessHeuristics.healthOverDamage, (float health, float damage, float distance, float eaten) => {
            return health/damage;
        } },
        {FitnessHeuristics.healthOverDistance, (float health, float damage, float distance, float eaten) => {
            return health/distance;
        } },
        {FitnessHeuristics.healthTimesDistance, (float health, float damage, float distance, float eaten) => {
            return health * distance;
        } },
        {FitnessHeuristics.healthTimes_DamageOverDistance, (float health, float damage, float distance, float eaten) => {
            return health * (damage/distance);
        } },
        {FitnessHeuristics.healthTimesInverseDamageTimesDistance, (float health, float damage, float distance, float eaten) => {
            return health * (1f/damage) * distance;
        } },
        {FitnessHeuristics.healthSquaredPlusDistance, (float health, float damage, float distance, float eaten) => {
            return health * health + distance;
        } },
        {FitnessHeuristics.healthMinusDamage_TimesDistanceTimesEaten, (float health, float damage, float distance, float eaten) => {
            return (health - damage) * distance * eaten;
        } },
    };
}