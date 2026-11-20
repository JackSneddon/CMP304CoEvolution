using UnityEngine;

public class Manager : MonoBehaviour
{
    public float mutationRate;
    public float timescale;

    public int hunterPopulationSize;
    public int preyPopulationSize;

    public Transform hunterSpawnpoint;
    public Transform preySpawnpoint;

    public void Awake()
    {
        Time.timeScale = timescale;
    }
}
