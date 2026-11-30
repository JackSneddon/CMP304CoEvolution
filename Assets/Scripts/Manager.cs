using System;
using System.Collections.Generic;
using System.Threading.Tasks;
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
    [SerializeField] CrossoverFunctions.CrossoverMethod crossoverMethod;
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
    public float timescale;
    public static Rect bounds;

    [Header("Creatures")]
    public List<Hunter> allHunters = new List<Hunter>();
    public List<Prey> allPrey = new List<Prey>();
    public List<Berry> allBerries = new List<Berry>();

    private float timeLeft = 0;
    private GeneticPopulation hunters;
    private GeneticPopulation prey;
    public static float dt;

    private int generation = 0;
    private bool simulating;

    private System.Random random;

    public void Awake()
    {
        CrossoverFunctions.method = crossoverMethod;
        MakeTimescales();

        GeneticPopulation.parent1TopPopulationPercent = parent1TopPopulationPercent;
        GeneticPopulation.parent2TopPopulationPercent = parent2TopPopulationPercent;
        GeneticPopulation.crossoverUsesElitism = crossoverUsesElitism;

        random = new System.Random();

        hunters = new GeneticPopulation(hunterPopulationSize, random, HunterFitness, mutationRate);
        prey = new GeneticPopulation(preyPopulationSize, random, PreyFitness, mutationRate);

        bounds = GetComponent<RectTransform>().rect;

        timeLeft = timePerGeneration;
        CreatePreyGeneration();
        CreateHunterGeneration();
        SpawnNewBerries();

        simulating = true;
    }

    private void MakeTimescales()
    {
        Time.timeScale = timescale;
        dt = Time.deltaTime;

        float scale = timePerGeneration / 30f;
        Chromosome.distSpeeds = new float[3]
        {
            scale*1.5f,
            scale*9f,
            scale*15f,
        };
    }

    public void Update()
    {
        if(simulating)
        {
            MakeTimescales();

            if (timeLeft > 0) // keep runnign current sim
            {
                timeLeft -= Time.deltaTime;

                UpdateAndMoveCreatures();
            }
            else // sim over, new generation time
            {
                // update time distance scale incase user changed round tiome
                MakeTimescales();

                float preyGoalAvg = 0f;
                float preyHealthAvg = 0f;
                float huntersGoalAvg = 0f;

                foreach (var p in allPrey)
                {
                    preyGoalAvg += p.berriesEaten;
                    preyHealthAvg += p.health;
                }
                foreach (var p in allHunters)
                {
                    huntersGoalAvg += p.preyEaten;
                }

                huntersGoalAvg /= hunterPopulationSize;
                preyGoalAvg /= preyPopulationSize;
                preyHealthAvg /= preyPopulationSize;

                Debug.Log("Generation " + generation + " avg prey eaten: " + huntersGoalAvg);
                //Debug.Log("Generation " + generation + " avg berries eaten: " + preyGoalAvg);
                Debug.Log("Generation " + generation + " avg prey health: " + preyHealthAvg);

                generation++;

                if (generation >= maxGenerations) // end sim
                {
                    StopGame();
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
}
