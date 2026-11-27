
using System;
using System.Collections.Generic;
using UnityEngine;

public class Hunter : MonoBehaviour, ICreature
{

    private float speed = 1f;

    // tracking
    public int preyEaten = 0;
    public float distanceTravelled = 1;


    // actions
    List<ICreature.MoveAction> actions = new List<ICreature.MoveAction>();
    private int actionSize;
    private int stateSize;

    ICreature.MoveAction action;

    private GameState state = new GameState();

    public Vector3 lastPos = new Vector3();

    private void Awake()
    {
        actionSize = Enum.GetNames(typeof(ICreature.MoveAction)).Length;
    }

    private void Start()
    {
        action = ICreature.MoveAction.None;
        lastPos = transform.position;
    }

    private void Update()
    {
        lastPos = transform.position;
    }

    public void Init(int stateSize)
    {
        preyEaten = 0;

        this.stateSize = stateSize;
    }
    public void SetDNA(DNA dna)
    {
        if (dna.genes.Count != stateSize)
        {
            Debug.LogError("ERROR: provided dna is the wrong size. expected: " + stateSize + ", got: " + dna.genes.Count);
            return;
        }

        actions.Clear();
        foreach (var c in dna.genes)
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
        if (state.stateID >= actions.Count)
        {
            Debug.LogError("ERROR: Cant select action for state id: " + state.stateID);
            return;
        }

        action = actions[state.stateID];
    }

    public void ApplyAction()
    {
        if (action == ICreature.MoveAction.None) return;
        var dir = new Vector3(0, 0, 0);
        switch (action)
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


        transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, Mathf.Rad2Deg * Mathf.Atan2(dir.x,dir.y)));
        var pos = transform.position;
        transform.position += dir;

        // nmo leaving the arena
        if(!Manager.bounds.Contains(new Vector2(pos.x,pos.y)))
        {
            transform.position = pos;
        }

        distanceTravelled += Vector3.Magnitude(dir);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Prey"))
        {
            if (other.gameObject.GetComponent<Prey>().isDead) return;
            preyEaten++;
        }
        else if (other.gameObject.CompareTag("Berry"))
        {
            preyEaten--;
            //berriesEaten++;
        }
    }
}