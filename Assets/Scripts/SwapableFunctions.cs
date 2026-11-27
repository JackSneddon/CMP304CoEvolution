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
        HEALTH_BY_DAM_OVER_DIST
    }

    public enum HunterFitFuncs : int
    {
        EATEN,
        EATEN_OVER_DIST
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
            {PreyFitFuncs.HEALTH_BY_DAM_OVER_DIST, PreyFitness_HealthByDamOverDist },
        };

        hFits = new Dictionary<HunterFitFuncs, Func<int, float>>()
        {
            {HunterFitFuncs.EATEN, HunterFitness_PreyEaten },
            {HunterFitFuncs.EATEN_OVER_DIST, HunterFitness_EatenOverDist },
        };
    }


    public float HunterFitness_PreyEaten(int idx)
    {
        return man.allHunters[idx].preyEaten;
    }

    public float HunterFitness_EatenOverDist(int idx)
    {
        return (float)man.allHunters[idx].preyEaten / man.allHunters[idx].distanceTravelled;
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

    public float PreyFitness_HealthByDamOverDist(int idx)
    {
        return (float)man.allPrey[idx].health * ((float)man.allPrey[idx].damage / man.allPrey[idx].distanceTravelled);
    }
}