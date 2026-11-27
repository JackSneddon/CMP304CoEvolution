using System;
using System.Collections.Generic;

public class SwapableFunctions
{
    public Manager man;
    public enum PreyFitFuncs : int
    {
        HEALTH,
        HEALTH_OVER_DAM,
        HEALTH_OVER_DIST,
        HEALTH_BY_DIST,
        HEALTH_BY_DAM_OVER_DIST,
        HEALTH_BY_DAM_BY_DIST,
        HEALTH_SQR_PLUS_DIST
    }

    public enum HunterFitFuncs : int
    {
        EATEN,
        EATEN_OVER_DIST,
        EATEN_BY_DIST,
        EATEN_SQR_PLUS_DIST
    }

    public Dictionary<PreyFitFuncs, Func<int, float>> pFits;
    public Dictionary<HunterFitFuncs, Func<int, float>> hFits;


    public SwapableFunctions()
    {
        pFits = new Dictionary<PreyFitFuncs, Func<int, float>>()
        {
            {PreyFitFuncs.HEALTH, PreyFitness_Health },
            {PreyFitFuncs.HEALTH_OVER_DAM, PreyFitness_HealthOverDamage },
            {PreyFitFuncs.HEALTH_OVER_DIST, PreyFitness_HealthOverDist },
            {PreyFitFuncs.HEALTH_BY_DIST, PreyFitness_HealthByDist },
            {PreyFitFuncs.HEALTH_BY_DAM_OVER_DIST, PreyFitness_HealthByDamOverDist },
            {PreyFitFuncs.HEALTH_BY_DAM_BY_DIST, PreyFitness_HealthByDamByDist },
            {PreyFitFuncs.HEALTH_SQR_PLUS_DIST, PreyFitness_HealthSqrPlusDist },
        };

        hFits = new Dictionary<HunterFitFuncs, Func<int, float>>()
        {
            {HunterFitFuncs.EATEN, HunterFitness_PreyEaten },
            {HunterFitFuncs.EATEN_OVER_DIST, HunterFitness_EatenOverDist },
            {HunterFitFuncs.EATEN_BY_DIST, HunterFitness_EatenByDist },
            {HunterFitFuncs.EATEN_SQR_PLUS_DIST, HunterFitness_EatenSqrPlusDist },
        };
    }


    public float HunterFitness_PreyEaten(int idx)
    {
        return (float)man.allHunters[idx].preyEaten / (float)man.preyPopulationSize;
    }

    public float HunterFitness_EatenOverDist(int idx)
    {
        return ((float)man.allHunters[idx].preyEaten / (float)man.preyPopulationSize) / man.allHunters[idx].distanceTravelled;
    }

    public float HunterFitness_EatenByDist(int idx)
    {
        return ((float)man.allHunters[idx].preyEaten / (float)man.preyPopulationSize) * man.allHunters[idx].distanceTravelled;
    }

    public float HunterFitness_EatenSqrPlusDist(int idx)
    {
        return (MathF.Pow((float)man.allHunters[idx].preyEaten, 2f) / (float)man.preyPopulationSize) + man.allHunters[idx].distanceTravelled;
    }

    public float PreyFitness_Health(int idx)
    {
        return man.allPrey[idx].health;
    }

    public float PreyFitness_HealthOverDamage(int idx)
    {
        return (float)man.allPrey[idx].health / (float)man.allPrey[idx].damage;
    }

    public float PreyFitness_HealthOverDist(int idx)
    {
        return (float)man.allPrey[idx].health / man.allPrey[idx].distanceTravelled;
    }

    public float PreyFitness_HealthByDist(int idx)
    {
        return (float)man.allPrey[idx].health * man.allPrey[idx].distanceTravelled;
    }

    public float PreyFitness_HealthByDamOverDist(int idx)
    {
        return (float)man.allPrey[idx].health * ((float)man.allPrey[idx].damage / man.allPrey[idx].distanceTravelled);
    }

    public float PreyFitness_HealthByDamByDist(int idx)
    {
        return (float)man.allPrey[idx].health * (float)man.allPrey[idx].damage * man.allPrey[idx].distanceTravelled;
    }

    public float PreyFitness_HealthSqrPlusDist(int idx)
    {
        return MathF.Pow((float)man.allPrey[idx].health, 2f) + man.allPrey[idx].distanceTravelled;
    }
}