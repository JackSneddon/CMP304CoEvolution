
using System;
using System.Collections.Generic;
using UnityEngine;

public class Prey : MonoBehaviour, ICreature
{
    public static float speed = 1f;

    // tracking
    public float berriesEaten = 0;
    public float health = 3;
    public float damage = 0;
    public float distanceTravelled = 1;
    public bool isDead { get { return health <= 0; } }

    // visuals
    public Sprite alive;
    public Sprite dead;

    // actions
    List<ICreature.MoveAction> actions = new List<ICreature.MoveAction>();
    private int actionSize;
    private int stateSize;

    ICreature.MoveAction action;
    ICreature.MoveAction prevAction;

    private GameState state = new GameState();

    public Vector3 lastPos = new Vector3();

    private void Awake()
    {
        lastPos = transform.position;
        actionSize = Enum.GetNames(typeof(ICreature.MoveAction)).Length;
    }

    private void Start()
    {
        action = ICreature.MoveAction.None;
    }

    private void Update()
    {
        lastPos = transform.position;
    }

    public void Init(int stateSize)
    {
        berriesEaten = 0;
        health = 3;

        this.stateSize = stateSize;
    }
    public void SetDNA(DNA dna)
    {
        if(dna.genes.Count != stateSize)
        {
            Debug.LogError("ERROR: provided dna is the wrong size. expected: " + stateSize + ", got: " + dna.genes.Count);
            return;
        }

        actions.Clear();
        foreach(var c in dna.genes)
        {
            actions.Add(c);
        }
    }

    public void SetGameState(GameState state)
    {
        this.state = state.Clone();
    }

    public void SelectAction()
    {
        if(state.stateID >= actions.Count)
        {
            Debug.LogError("ERROR: Cant select action for state id: " + state.stateID);
            return;
        }

        action = actions[state.stateID];
    }

    public void ApplyAction()
    {
        if (isDead || action == ICreature.MoveAction.None) return;

        var dir = new Vector3(0,0,0);
        switch(action)
        {
            case ICreature.MoveAction.Up:
                dir += new Vector3(0, speed * Time.deltaTime, 0);
                break;
            case ICreature.MoveAction.Down:
                dir -= new Vector3(0, speed * Time.deltaTime, 0);
                break;
            case ICreature.MoveAction.Left:
                dir -= new Vector3(speed * Time.deltaTime, 0, 0);
                break;
            case ICreature.MoveAction.Right:
                dir += new Vector3(speed * Time.deltaTime, 0, 0);
                break;
        }


        transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, Mathf.Rad2Deg * -Mathf.Atan2(dir.x, dir.y)));
        var pos = transform.position;
        pos += dir;

        // nmo leaving the arena
        if (Manager.bounds.Contains(new Vector2(pos.x, pos.y)))
        {
            transform.position += dir;

            // don't reward oscilation
            if (action != ICreature.Opposite(prevAction))
            {
                distanceTravelled += Vector3.Magnitude(dir);
            }
        }
        prevAction = action;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;

        if(other.gameObject.CompareTag("Hunter"))
        {
            health--;
            damage++;
            if(isDead) GetComponent<SpriteRenderer>().sprite = dead;
        }
        else if(other.gameObject.CompareTag("Berry"))
        {
            other.gameObject.SetActive(false);
            other.gameObject.GetComponent<Berry>().active = false;
            health++;
            berriesEaten++;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, Chromosome.FromDir(state.state.NearestEnemyDir) * Chromosome.FromDist(state.state.NearestEnemyDist, Hunter.speed + Prey.speed));
        var minDist = Chromosome.FromDir(state.state.NearestEnemyDir) * Chromosome.FromDist((Chromosome.Distance)Mathf.Max((int)state.state.NearestEnemyDist - 1,0), Hunter.speed + Prey.speed);
        Gizmos.DrawWireSphere(transform.position + new Vector3(minDist.x, minDist.y, 0), .025f);


        Gizmos.color = Color.green;
        Gizmos.DrawRay(transform.position, Chromosome.FromDir(state.state.NearestFriendDir) * Chromosome.FromDist(state.state.NearestFriendDist, Prey.speed));
        minDist = Chromosome.FromDir(state.state.NearestFriendDir) * Chromosome.FromDist((Chromosome.Distance)Mathf.Max((int)state.state.NearestFriendDist - 1, 0), Prey.speed);
        Gizmos.DrawWireSphere(transform.position + new Vector3(minDist.x, minDist.y, 0), .025f);


        Gizmos.color = Color.yellowNice;
        Gizmos.DrawRay(transform.position, Chromosome.FromDir(state.state.NearestBerryDir) * Chromosome.FromDist(state.state.NearestBerryDist, Prey.speed));
        minDist = Chromosome.FromDir(state.state.NearestBerryDir) * Chromosome.FromDist((Chromosome.Distance)Mathf.Max((int)state.state.NearestBerryDist - 1, 0), Prey.speed);
        Gizmos.DrawWireSphere(transform.position + new Vector3(minDist.x, minDist.y, 0), .025f);


    }
}