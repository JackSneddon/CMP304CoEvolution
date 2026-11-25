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

    [Header("Util")]
    public float timescale;


    private float timeLeft;
    private GeneticPopulation hunters;
    private GeneticPopulation prey;
    private int generation = 0;

    private System.Random random;

    public void Awake()
    {
        Time.timeScale = timescale;
        random = new System.Random();

        random = new System.Random();

        hunters = new GeneticPopulation(hunterPopulationSize, random, HunterFitness, mutationRate);
        prey = new GeneticPopulation(hunterPopulationSize, random, PreyFitness, mutationRate);
    }

    public void Update()
    {
        if(timeLeft > 0) // keep runnign current sim
        {
            timeLeft -= Time.deltaTime;

            
        }
        else // sim over, new generation time
        {
            

            float preyGoalTotal = 0f;
            float huntersGoalTotal = 0f;

            // for each creature in each set get the total of their goal
            // then display the biggest and the average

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

            }
        }
    }

    private void CreatePreyGeneration()
    {
        prey.NewGeneration();
    }

    private void CreateHunterGeneration()
    {
        hunters.NewGeneration();
    }

    private void StopGame()
    {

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
