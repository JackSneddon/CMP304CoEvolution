using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Animations;
using static SwapableFunctions;

public class Manager : MonoBehaviour
{
    [Header("Simulation Params")]
    public int maxGenerations;
    public float timePerGeneration;
    public int hunterPopulationSize;
    public int preyPopulationSize;

    [Header("Gene Creation")]
    [SerializeField] SwapableFunctions.FitnessHeuristics preyFitFunc;
    [SerializeField] SwapableFunctions.FitnessHeuristics hunterFitFunc;
    [SerializeField] CrossoverFunctions.CrossoverMethod preyCrossover;
    [SerializeField] CrossoverFunctions.CrossoverMethod hunterCrossover;
    public float mutationRate;
    [Range(0f, 1f)] public float parent1TopPopulationPercent = .75f;
    [Range(0f, 1f)] public float parent2TopPopulationPercent = .5f;
    public bool crossoverUsesElitism = false;


    [Header("Environment Config")]
    public Transform hunterSpawnpoint;
    public Transform preySpawnpoint;
    public GameObject hunterPrefab;
    public GameObject preyPrefab;
    public GameObject berryPrefab;

    [Header("Util")]
    public bool runVarianceTests = false;
    public bool runMutationSweep = false;
    public float mutationSweepStep = 0.01f;
    public bool runSecondParentSweep = false;
    public float parentSweepStep = 0.01f;
    public float timescale;
    public static Rect bounds;

    [Header("Creatures")]
    public List<Hunter> allHunters = new List<Hunter>();
    public List<Prey> allPrey = new List<Prey>();
    public List<Berry> allBerries = new List<Berry>();

    // tracking
    bool reachedEat10P = false;
    int generationsTakenToEat10P = 0;
    bool reachedEat10H = false;
    int generationsTakenToEat10H = 0;

    private float timeLeft = 0;
    private GeneticPopulation hunters;
    private GeneticPopulation prey;
    public static float dt;

    private int generation = 0;
    private bool simulating;

    private System.Random random;

    string path = "./PythonGrapher/LoggedMetrics.csv";

    int settingsPerm = 0;
    List<Tuple<CrossoverFunctions.CrossoverMethod, SwapableFunctions.FitnessHeuristics, SwapableFunctions.FitnessHeuristics>> crossPFitHFitPermutations;
    List<float> mutationSweep;
    List<float> parentSweep;

    public void Awake()
    {
        crossPFitHFitPermutations = new List<Tuple<CrossoverFunctions.CrossoverMethod, FitnessHeuristics, FitnessHeuristics>>();

        foreach(var c in Enum.GetValues(typeof(CrossoverFunctions.CrossoverMethod)))
        {
            foreach (var p in Enum.GetValues(typeof(FitnessHeuristics)))
            {
                foreach (var h in Enum.GetValues(typeof(FitnessHeuristics)))
                {
                    crossPFitHFitPermutations.Add(new Tuple<CrossoverFunctions.CrossoverMethod, SwapableFunctions.FitnessHeuristics, SwapableFunctions.FitnessHeuristics>(
                        (CrossoverFunctions.CrossoverMethod)c,
                        (FitnessHeuristics)p,
                        (FitnessHeuristics)h
                        ));
                }
            }
        }

        mutationSweep = new List<float>();
        for (float s = 0; s <= 1f; s += mutationSweepStep)
        {
            mutationSweep.Add(Mathf.Min(1f, s));
        }

        parentSweep = new List<float>();
        for (float s = parentSweepStep; s <= 1f; s += parentSweepStep)
        {
            parentSweep.Add(Mathf.Min(1f, s));
        }

        // write csv headings
        StreamWriter writer = new StreamWriter(path);
        writer.WriteLine("generation," +
            "median prey fitness," +
            "mean prey fitness," +
            "max prey fitness," +
            "min prey fitness," +
            "prey fitness standard deviation," +
            "prey survival rate," +
            "mean berries eaten," +
            "median berries eaten," +
            "mean distance prey travelled," +
            "median distance prey travelled," +
            "prey population diversity," +
            "prey up action count," +
            "prey down action count," +
            "prey left action count," +
            "prey right action count," +
            "prey fitness function,"
            +
            "median hunter fitness," +
            "mean hunter fitness," +
            "max hunter fitness," +
            "min hunter fitness," +
            "hunter fitness standard deviation," +
            "hunter survival rate," +
            "mean prey eaten," +
            "median prey eaten," +
            "mean distance hunter travelled," +
            "median distance hunter travelled," +
            "hunter population diversity," +
            "hunter up action count," +
            "hunter down action count," +
            "hunter left action count," +
            "hunter right action count," +
            "hunter fitness function,"
            +
            "prey crossover method," +
            "hunter crossover method," +
            "mutation rate," + 
            "second parent selection,"
            );

        writer.Close();
        random = new System.Random();
        
        simulating = false;
    }

    private void Init(CrossoverFunctions.CrossoverMethod cross, SwapableFunctions.FitnessHeuristics preyFit, SwapableFunctions.FitnessHeuristics hunterFit)
    {
        if(!runVarianceTests)
        {
            cross = preyCrossover;
            preyFit = preyFitFunc;
            hunterFit = hunterFitFunc;

            if (runMutationSweep)
            {
                mutationRate = mutationSweep[settingsPerm % mutationSweep.Count];
            }
            else if (runSecondParentSweep)
            {
                parent2TopPopulationPercent = parentSweep[settingsPerm % parentSweep.Count];
            }
        }
        else // catchg incase I didn't update these properly elesewhere
        {
            preyCrossover = cross;
            hunterCrossover = cross;
            preyFitFunc = preyFit;
            hunterFitFunc = hunterFit;
        }

        foreach (var g in allPrey) { Destroy(g.gameObject); }
        foreach(var g in allHunters) { Destroy(g.gameObject); }
        foreach(var g in allBerries) { Destroy(g.gameObject); }

        allPrey.Clear();
        allHunters.Clear();
        allBerries.Clear();

        generation = 0;
        reachedEat10H = false;
        reachedEat10P = false;
        generationsTakenToEat10H = 0;
        generationsTakenToEat10P = 0;
        

        MakeTimescales();

        GeneticPopulation.parent1TopPopulationPercent = parent1TopPopulationPercent;
        GeneticPopulation.parent2TopPopulationPercent = parent2TopPopulationPercent;
        GeneticPopulation.crossoverUsesElitism = crossoverUsesElitism;

        hunters = new GeneticPopulation(hunterPopulationSize, random, HunterFitness, mutationRate);
        prey = new GeneticPopulation(preyPopulationSize, random, PreyFitness, mutationRate);

        hunters.cross = hunterCrossover;
        prey.cross = preyCrossover;

        bounds = GetComponent<RectTransform>().rect;

        timeLeft = timePerGeneration;
        CreatePreyGeneration();
        CreateHunterGeneration();
        SpawnNewBerries();

        simulating = true;

        Debug.Log("Starting simulation unit of Prey Crossover: " + preyCrossover.ToString() + " PreyFit: " + preyFitFunc.ToString() + " | Hunter Crossover: " + hunterCrossover.ToString() + " HunterFit: " + hunterFitFunc.ToString());
    }

    private void MakeTimescales()
    {
        Time.timeScale = timescale;
        dt = Time.fixedDeltaTime;

        Chromosome.distSpeeds = new float[2]
        {
            dt*3f,
            dt*10f,
        };
    }

    public void FixedUpdate()
    {
        if(simulating)
        {
            MakeTimescales();

            if (timeLeft > 0) // keep runnign current sim
            {
                timeLeft -= dt;

                UpdateAndMoveCreatures();
            }
            else // sim over, new generation time
            {
                // update time distance scale incase user changed round tiome
                MakeTimescales();

                prey.CalculateFitness();
                hunters.CalculateFitness();

                LogMetrics();

                generation++;

                if (generation >= maxGenerations) // end sim
                {
                    settingsPerm++;

                    if (runVarianceTests && settingsPerm < crossPFitHFitPermutations.Count)
                    {
                        Init(crossPFitHFitPermutations[settingsPerm].Item1, crossPFitHFitPermutations[settingsPerm].Item2, crossPFitHFitPermutations[settingsPerm].Item3);
                    }
                    else if (runMutationSweep && settingsPerm < mutationSweep.Count)
                    {
                        Init(preyCrossover, preyFitFunc, hunterFitFunc);
                    }
                    else if (runSecondParentSweep && settingsPerm < parentSweep.Count)
                    {
                        Init(preyCrossover, preyFitFunc, hunterFitFunc);
                    }
                    else // finsh the sim
                    {
                        StopGame();
                        return;
                    }
                }
                else // new generation time
                {
                    timeLeft = timePerGeneration;


                    CreatePreyGeneration();
                    CreateHunterGeneration();
                    SpawnNewBerries();
                }
            }
        }
    }

    private void LogMetrics()
    {
        // per gen
        float2 avgFitP = 0f; // mean, median
        float2 avgFitH = 0f; // mean, median
        float maxFitP = 0f; // abs
        float maxFitH = 0f; // abs
        float minFitP = 0f; // abs
        float minFitH = 0f; // abs 
        float SDFitP = 0f; // SD
        float SDFitH = 0f; // SD

        float survivalRateP = 0f; // mean
        float survivalRateH = 0f; // mean

        float2 avgEatenP = 0f; // mean, median
        float2 avgEatenH = 0f; // mean, median


        float2 avgDmgP = 0f; // mean, median
        float2 avgDmgH = 0f; // mean, median

        float2 avgDistP = 0f; // mean, median
        float2 avgDistH = 0f; // mean, median

        // overall
        bool ate10P = false;
        bool ate10H = false;

        float popDiversityP = 0f;
        float popDiversityH = 0f;

        float4 UDLRGeneDistP = 0f;
        float4 UDLRGeneDistH = 0f;

        // temp vlues for running
        int dnaLenth = Chromosome.DNALength();
        float eatenTotal = 0f;
        float dmgTotal = 0f;
        float distTotal = 0f;
        float sumSqrDev = 0f;
        int numDead = 0;

        // prey

        maxFitP = prey.bestFitness;
        minFitP = prey.population[0].fitness;
        avgFitP.y = (preyPopulationSize & 1) == 0 ? (prey.population[preyPopulationSize / 2].fitness + prey.population[(preyPopulationSize / 2) - 1].fitness) / 2f : prey.population[Mathf.CeilToInt(preyPopulationSize / 2)].fitness;
        avgEatenP.y = (preyPopulationSize & 1) == 0 ? (allPrey[prey.population[preyPopulationSize / 2].ogIdx].berriesEaten + allPrey[prey.population[(preyPopulationSize / 2) - 1].ogIdx].berriesEaten) / 2f : allPrey[prey.population[Mathf.CeilToInt(preyPopulationSize / 2)].ogIdx].berriesEaten;
        avgDmgP.y = (preyPopulationSize & 1) == 0 ? (allPrey[prey.population[preyPopulationSize / 2].ogIdx].damage + allPrey[prey.population[(preyPopulationSize / 2) - 1].ogIdx].damage) / 2f : allPrey[prey.population[Mathf.CeilToInt(preyPopulationSize / 2)].ogIdx].damage;
        avgDistP.y = (preyPopulationSize & 1) == 0 ? (allPrey[prey.population[preyPopulationSize / 2].ogIdx].distanceTravelled + allPrey[prey.population[(preyPopulationSize / 2) - 1].ogIdx].distanceTravelled) / 2f : allPrey[prey.population[Mathf.CeilToInt(preyPopulationSize / 2)].ogIdx].distanceTravelled;

        for (int i = 0; i < preyPopulationSize; i++)
        {
            avgFitP.x += prey.population[i].fitness;
            eatenTotal += allPrey[i].berriesEaten;
            dmgTotal += allPrey[i].damage;
            distTotal += allPrey[i].distanceTravelled;
            if (allPrey[i].isDead) numDead++;

            if (allPrey[i].berriesEaten >= 10) ate10P = true;
        }
        avgFitP.x /= preyPopulationSize;
        foreach (var p in prey.population)
        {
            sumSqrDev += (p.fitness - avgFitP.x) * (p.fitness - avgFitP.x);
        }
        SDFitP = Mathf.Sqrt(sumSqrDev / preyPopulationSize);

        avgEatenP.x = eatenTotal / preyPopulationSize;
        avgDmgP.x = dmgTotal/ preyPopulationSize;
        avgDistP.x = distTotal / preyPopulationSize;
        survivalRateP = (float)(preyPopulationSize - numDead) / preyPopulationSize;

        if (!reachedEat10P) { if (ate10P) reachedEat10P = true; else generationsTakenToEat10P++; }

        // per locus mena haming
        Parallel.For(0, dnaLenth, i =>
        {
            int[] nk = new int[Enum.GetValues(typeof(ICreature.MoveAction)).Length];
            foreach (var p in prey.population)
            {
                nk[(int)p.genes[i]]++;
            }

            float sumNk = 0;
            foreach (var n in nk) { sumNk += n * n; }
            popDiversityP += ((preyPopulationSize * preyPopulationSize) - sumNk) * 0.5f;

            UDLRGeneDistP += new float4(nk[0], nk[1], nk[2], nk[3]);
        });

        popDiversityP /= (preyPopulationSize * (preyPopulationSize - 1)) * 0.5f;
        popDiversityP /= dnaLenth;

        // reset temps
        dnaLenth = Chromosome.DNALength();
        eatenTotal = 0f;
        dmgTotal = 0f;
        distTotal = 0f;
        sumSqrDev = 0f;
        numDead = 0;

        // hunters
        maxFitH = hunters.bestFitness;
        minFitH = hunters.population[0].fitness;
        avgFitH.y = (hunterPopulationSize & 1) == 0 ? (hunters.population[hunterPopulationSize / 2].fitness + hunters.population[(hunterPopulationSize / 2) - 1].fitness) / 2f : hunters.population[Mathf.CeilToInt(hunterPopulationSize / 2)].fitness;
        avgEatenH.y = (hunterPopulationSize & 1) == 0 ? (allHunters[hunters.population[hunterPopulationSize / 2].ogIdx].preyEaten + allHunters[hunters.population[(hunterPopulationSize / 2) - 1].ogIdx].preyEaten) / 2f : allHunters[hunters.population[Mathf.CeilToInt(hunterPopulationSize / 2)].ogIdx].preyEaten;
        avgDmgH.y = (hunterPopulationSize & 1) == 0 ? (allHunters[hunters.population[hunterPopulationSize / 2].ogIdx].damage + allHunters[hunters.population[(hunterPopulationSize / 2) - 1].ogIdx].damage) / 2f : allHunters[hunters.population[Mathf.CeilToInt(hunterPopulationSize / 2)].ogIdx].damage;
        avgDistH.y = (hunterPopulationSize & 1) == 0 ? (allHunters[hunters.population[hunterPopulationSize / 2].ogIdx].distanceTravelled + allHunters[hunters.population[(hunterPopulationSize / 2) - 1].ogIdx].distanceTravelled) / 2f : allHunters[hunters.population[Mathf.CeilToInt(hunterPopulationSize / 2)].ogIdx].distanceTravelled;

        for (int i = 0; i < hunterPopulationSize; i++)
        {
            avgFitH.x += hunters.population[i].fitness;
            eatenTotal += allHunters[i].preyEaten;
            dmgTotal += allHunters[i].damage;
            distTotal += allHunters[i].distanceTravelled;
            if (allHunters[i].isDead) numDead++;

            if (allHunters[i].preyEaten >= 10) ate10H = true;
        }
        avgFitH.x /= hunterPopulationSize;
        foreach (var p in hunters.population)
        {
            sumSqrDev += (p.fitness - avgFitH.x) * (p.fitness - avgFitH.x);
        }
        SDFitH = Mathf.Sqrt(sumSqrDev / hunterPopulationSize);

        avgEatenH.x = eatenTotal / hunterPopulationSize;
        avgDmgH.x = dmgTotal / hunterPopulationSize;
        avgDistH.x = distTotal / hunterPopulationSize;
        survivalRateH = (float)(hunterPopulationSize - numDead) / hunterPopulationSize;

        if (!reachedEat10H) { if (ate10H) reachedEat10H = true; else generationsTakenToEat10H++; }

        // per locus mena haming
        Parallel.For(0, dnaLenth, i =>
        {
            int[] nk = new int[Enum.GetValues(typeof(ICreature.MoveAction)).Length];
            foreach (var p in hunters.population)
            {
                nk[(int)p.genes[i]]++;
            }

            float sumNk = 0;
            foreach (var n in nk) { sumNk += n * n; }
            popDiversityH += ((hunterPopulationSize * hunterPopulationSize) - sumNk) * 0.5f;

            UDLRGeneDistH += new float4(nk[0], nk[1], nk[2], nk[3]);
        });

        popDiversityH /= (hunterPopulationSize * (hunterPopulationSize - 1)) * 0.5f;
        popDiversityH /= dnaLenth;

        // write to csv
        StreamWriter writer = new StreamWriter(path, append: true);
        writer.WriteLine(generation.ToString() + "," +
            avgFitP.y + "," +
            avgFitP.x + "," +
            maxFitP + "," +
            minFitP + "," +
            SDFitP + "," +
            survivalRateP + "," +
            avgEatenP.x + "," +
            avgEatenP.y + "," +
            avgDistP.x + "," +
            avgDistP.y + "," +
            popDiversityP + "," +
            UDLRGeneDistP.x + "," +
            UDLRGeneDistP.y + "," +
            UDLRGeneDistP.z + "," +
            UDLRGeneDistP.w + "," +
            preyFitFunc.ToString() + ","
            +
            avgFitH.y + "," +
            avgFitH.x + "," +
            maxFitH + "," +
            minFitH + "," +
            SDFitH + "," +
            survivalRateH + "," +
            avgEatenH.x + "," +
            avgEatenH.y + "," +
            avgDistH.x + "," +
            avgDistH.y + "," +
            popDiversityH + "," +
            UDLRGeneDistH.x + "," +
            UDLRGeneDistH.y + "," +
            UDLRGeneDistH.z + "," +
            UDLRGeneDistH.w + "," +
            hunterFitFunc.ToString() + ","
            +
            preyCrossover.ToString() + "," +
            hunterCrossover.ToString() + "," + 
            mutationRate + "," +
            parent2TopPopulationPercent
            );

        writer.Close();
    }

    private void SpawnNewBerries()
    {
        for(int i =0; i <allBerries.Count; i++)
        {
            Destroy(allBerries[i].gameObject);
        }
        allBerries.Clear();
        for(int i = 0; i < preyPopulationSize * 2; i++)
        {
            GameObject b = Instantiate(berryPrefab, new Vector3(RandInRange(Mathf.FloorToInt(bounds.xMin), Mathf.FloorToInt(bounds.xMax)), RandInRange(Mathf.FloorToInt(bounds.yMin), Mathf.FloorToInt(bounds.yMax)), 0), Quaternion.identity);
            b.SetActive(true);
            allBerries.Add(b.GetComponent<Berry>());
        }
    }

    float RandInRange(int min, int max)
    {
        return random.Next(min * 1000, max * 1000) * 0.001f;
    }

    private void UpdateAndMoveCreatures()
    {
        Parallel.ForEach(allPrey, p =>
        {
            Berry closestBerry = FindClosestBerry(p.lastPos, out float berryDist);
            Hunter closestHunter = FindClosestHunter(p.lastPos, out float hunterDist, null);
            Prey closestPrey = FindClosestPrey(p.lastPos, out float preyDist, p);

            Chromosome state = new Chromosome();
            state.NearestEnemyDir = Chromosome.ToDir(closestHunter.lastPos - p.lastPos);
            state.NearestFriendDir = Chromosome.ToDir(closestPrey.lastPos - p.lastPos);
            state.NearestBerryDir = Chromosome.ToDir(closestBerry.lastPos - p.lastPos);

            state.NearestEnemyDist = Chromosome.ToDist(hunterDist, Hunter.speed + Prey.speed);
            state.NearestFriendDist = Chromosome.ToDist(preyDist, Prey.speed);
            state.NearestBerryDist = Chromosome.ToDist(berryDist, Prey.speed);


            p.SetGameState(new GameState(state));
            p.SelectAction();
            
        });

        Parallel.ForEach(allHunters, h =>
        {
            Prey closestPrey = FindClosestPrey(h.lastPos, out float preyDist, null);
            Hunter closestHunter = FindClosestHunter(h.lastPos, out float hunterDist, h);
            Berry closestBerry = FindClosestBerry(h.lastPos, out float berryDist);


            Chromosome state = new Chromosome();
            state.NearestEnemyDir = Chromosome.ToDir(closestPrey.lastPos - h.lastPos);
            state.NearestFriendDir = Chromosome.ToDir(closestHunter.lastPos - h.lastPos);
            state.NearestBerryDir = Chromosome.ToDir(closestBerry.lastPos - h.lastPos);

            state.NearestEnemyDist = Chromosome.ToDist(preyDist, Hunter.speed + Prey.speed);
            state.NearestFriendDist = Chromosome.ToDist(hunterDist, Hunter.speed);
            state.NearestBerryDist = Chromosome.ToDist(berryDist, Hunter.speed);

            h.SetGameState(new GameState(state));
            h.SelectAction();
            
        });

        foreach(var p in allPrey)
        {
            p.ApplyAction();
        }
        foreach(var h in allHunters)
        {
            h.ApplyAction();
        }
    }

    private Berry FindClosestBerry(Vector3 p, out float closestD)
    {
        Berry closestB = null;
        closestD = float.PositiveInfinity;
        foreach (Berry b in allBerries)
        {
            if (!b.active) continue;
            var d = Vector3.SqrMagnitude(b.lastPos - p);
            if (d < closestD)
            {
                closestD = d;
                closestB = b;
            }
        }

        return closestB;
    }

    private Prey FindClosestPrey(Vector3 p, out float closestD, in Prey caller)
    {
        Prey closestP = null;
        closestD = float.PositiveInfinity;
        foreach(Prey prey in allPrey)
        {
            if (prey.isDead || prey == caller) continue;

            var d = Vector3.SqrMagnitude(prey.lastPos - p);
            if (d < closestD)
            {
                closestD = d;
                closestP = prey;
            }
        }

        return closestP;
    }

    private Hunter FindClosestHunter(Vector3 p, out float closestD, in Hunter caller)
    {
        Hunter closestH = null;
        closestD = float.PositiveInfinity;
        foreach (Hunter h in allHunters)
        {
            if (h.isDead || h==caller) continue;

            var d = Vector3.SqrMagnitude(h.lastPos - p);
            if (d < closestD)
            {
                closestD = d;
                closestH = h;
            }
        }

        return closestH;
    }

    private void CreatePreyGeneration()
    {
        prey.NewGeneration();

        foreach(var p in allPrey)
        {
            Destroy(p.gameObject);
        }
        allPrey.Clear();

        for(int i=0; i<preyPopulationSize; i++)
        {
            GameObject g = Instantiate(preyPrefab, preySpawnpoint.position + new Vector3(random.Next(3), random.Next(3),0), Quaternion.identity);
            Prey p = g.GetComponent<Prey>();
            p.Init(Chromosome.DNALength());
            p.SetDNA(prey.population[i]);

            allPrey.Add(p);
        }
    }

    private void CreateHunterGeneration()
    {
        hunters.NewGeneration();

        foreach (var h in allHunters)
        {
            Destroy(h.gameObject);
        }
        allHunters.Clear();

        for (int i = 0; i < hunterPopulationSize; i++)
        {
            GameObject g = Instantiate(hunterPrefab, hunterSpawnpoint.position + new Vector3(random.Next(3), random.Next(3), 0), Quaternion.identity);
            Hunter h = g.GetComponent<Hunter>();
            h.Init(Chromosome.DNALength());
            h.SetDNA(hunters.population[i]);

            allHunters.Add(h);
        }
    }

    private void StopGame()
    {
        Debug.Log("Complete sim yay");
        simulating = false;
    }

    public float HunterFitness(int idx)
    {
        return SwapableFunctions.funcs[hunterFitFunc](
            allHunters[idx].health,
            allHunters[idx].damage,
            allHunters[idx].distanceTravelled,
            allHunters[idx].preyEaten
            );
    }
    public float PreyFitness(int idx)
    {
        return SwapableFunctions.funcs[preyFitFunc](
            allPrey[idx].health,
            allPrey[idx].damage,
            allPrey[idx].distanceTravelled,
            allPrey[idx].berriesEaten
            );
    }


    // var update functions
    public void StartPlay() { Init(crossPFitHFitPermutations[0].Item1, crossPFitHFitPermutations[0].Item2, crossPFitHFitPermutations[0].Item3); simulating = true; }
    public void SetMaxGens(float v) { maxGenerations = (int)v; }
    public void SetTimePerGen(float v) { timePerGeneration = (int)v; }
    public void SetHunterPop(float v) { hunterPopulationSize = (int)v; }
    public void SetPreyPop(float v) { preyPopulationSize = (int)v; }
    public void SetTimescale(float v) { timescale = v; }
    public void SetMutationRate(float v) { mutationRate = v; }
    public void Set1stParent(float v) { parent1TopPopulationPercent = v; }
    public void Set2ndParent(float v) { parent2TopPopulationPercent = v; }
    public void SetElitism(bool v) { crossoverUsesElitism = v; }
    public void SetPreyHeuristic(int h) { preyFitFunc = (FitnessHeuristics)h; }
    public void SetHunterHeuristic(int h) { hunterFitFunc = (FitnessHeuristics)h; }
    public void SetPreyCrossover(int h) { preyCrossover = (CrossoverFunctions.CrossoverMethod)h; }
    public void SetHunterCrossover(int h) { hunterCrossover = (CrossoverFunctions.CrossoverMethod)h; }
}
