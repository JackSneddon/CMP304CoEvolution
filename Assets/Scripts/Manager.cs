using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class Manager : MonoBehaviour
{
    [Header("Simulation Params")]
    public int maxGenerations;
    public float timePerGeneration;
    public float mutationRate;
    public int hunterPopulationSize;
    public int preyPopulationSize;

    [Header("Environment Config")]
    public Transform hunterSpawnpoint;
    public Transform preySpawnpoint;
    public GameObject hunterPrefab;
    public GameObject preyPrefab;
    public GameObject berryPrefab;

    [Header("Util")]
    public float timescale;


    private float timeLeft;
    private GeneticPopulation hunters;
    private GeneticPopulation prey;
    private List<Hunter> allHunters = new List<Hunter>();
    private List<Prey> allPrey = new List<Prey>();
    private List<GameObject> allBerries = new List<GameObject>();

    private int generation = 0;

    private System.Random random;

    public void Awake()
    {
        Time.timeScale = timescale;
        random = new System.Random();

        hunters = new GeneticPopulation(hunterPopulationSize, random, HunterFitness, mutationRate);
        prey = new GeneticPopulation(preyPopulationSize, random, PreyFitness, mutationRate);
    }

    public void Update()
    {
        if(timeLeft > 0) // keep runnign current sim
        {
            timeLeft -= Time.deltaTime;

            UpdateAndMoveCreatures();
        }
        else // sim over, new generation time
        {
            

            float preyGoalAvg = 0f;
            float preyHealthAvg = 0f;
            float huntersGoalAvg = 0f;

            foreach(var p in allPrey)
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

            Debug.Log("Generation " + generation + "avg prey eaten: " + huntersGoalAvg);
            Debug.Log("Generation " + generation + "avg berries eaten: " + preyGoalAvg);
            Debug.Log("Generation " + generation + "avg prey health: " + preyHealthAvg);

            generation++;

            if(generation >= maxGenerations) // end sim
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

    private void SpawnNewBerries()
    {
        for(int i = 0; i < preyPopulationSize * 2; i++)
        {
            allBerries.Add(Instantiate(berryPrefab, new Vector3(random.Next(-10, 10), random.Next(-5, 5), 0), Quaternion.identity));
        }
    }

    private void UpdateAndMoveCreatures()
    {
        Parallel.ForEach(allPrey, p =>
        {
            GameObject closestBerry = FindClosestBerry(p.transform.position, out float berryDist);
            Hunter closestHunter = FindClosestHunter(p.transform.position, out float hunterDist);

            Chromosome state = new Chromosome();
            state.NearestEnemyDir = Chromosome.ToDir(closestHunter.transform.position - p.transform.position);
            state.NearestFriendDir = Chromosome.ToDir(closestBerry.transform.position - p.transform.position);
            state.NearestEnemyDist = Chromosome.ToDist(hunterDist);
            state.NearestFriendDist = Chromosome.ToDist(berryDist);

            p.SetGameState(new GameState(state));
            p.SelectAction();
            
        });

        Parallel.ForEach(allHunters, h =>
        {
            Prey closestPrey = FindClosestPrey(h.transform.position, out float preyDist);
            Hunter closestHunter = FindClosestHunter(h.transform.position, out float hunterDist);

            Chromosome state = new Chromosome();
            state.NearestEnemyDir = Chromosome.ToDir(closestPrey.transform.position - h.transform.position);
            state.NearestFriendDir = Chromosome.ToDir(closestHunter.transform.position - h.transform.position);
            state.NearestEnemyDist = Chromosome.ToDist(preyDist);
            state.NearestFriendDist = Chromosome.ToDist(hunterDist);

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

    private GameObject FindClosestBerry(Vector3 p, out float closestD)
    {
        GameObject closestB = null;
        closestD = float.PositiveInfinity;
        foreach (GameObject b in allBerries)
        {
            var d = Vector3.SqrMagnitude(b.transform.position - p);
            if (d < closestD)
            {
                closestD = d;
                closestB = b;
            }
        }

        return closestB;
    }

    private Prey FindClosestPrey(Vector3 p, out float closestD)
    {
        Prey closestP = null;
        closestD = float.PositiveInfinity;
        foreach(Prey prey in allPrey)
        {
            var d = Vector3.SqrMagnitude(prey.transform.position - p);
            if (d < closestD)
            {
                closestD = d;
                closestP = prey;
            }
        }

        return closestP;
    }

    private Hunter FindClosestHunter(Vector3 p, out float closestD)
    {
        Hunter closestH = null;
        closestD = float.PositiveInfinity;
        foreach (Hunter h in allHunters)
        {
            var d = Vector3.SqrMagnitude(h.transform.position - p);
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
            GameObject g = Instantiate(preyPrefab, preySpawnpoint.position, Quaternion.identity);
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
            GameObject g = Instantiate(hunterPrefab, hunterSpawnpoint.position, Quaternion.identity);
            Hunter h = g.GetComponent<Hunter>();
            h.Init(Chromosome.DNALength());
            h.SetDNA(hunters.population[i]);

            allHunters.Add(h);
        }
    }

    private void StopGame()
    {
        Debug.Log("Complete sim yay");
    }

    public float HunterFitness(int idx)
    {
        return 0f;
    }
    public float PreyFitness(int idx)
    {
        return 0f;
    }
}
