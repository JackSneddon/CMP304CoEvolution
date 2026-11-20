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


    private IGeneticAlgorithm hunters;
    private IGeneticAlgorithm prey;
    private int generation = 0;


    public void Awake()
    {
        Time.timeScale = timescale;
    }

    public void Update()
    {
        
    }
}
