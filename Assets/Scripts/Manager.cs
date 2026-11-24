using UnityEngine;

public class Manager : MonoBehaviour
{
    [Header("Simulation Params")]
    public float mutationRate;
    public int hunterPopulationSize;
    public int preyPopulationSize;

    [Header("Environment Config")]
    public Transform hunterSpawnpoint;
    public Transform preySpawnpoint;

    [Header("Util")]
    public float timescale;


    private GeneticPopulation hunters;
    private GeneticPopulation prey;
    private int generation = 0;

    private System.Random random;

    public void Awake()
    {
        Time.timeScale = timescale;
        random = new System.Random();


    }

    public void Update()
    {
        
    }
}
