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

    public void Awake()
    {
        Time.timeScale = timescale;
    }

    public void Update()
    {
        
    }
}
