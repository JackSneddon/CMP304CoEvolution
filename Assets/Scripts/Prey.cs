
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Prey : MonoBehaviour, ICreature
{
    public enum Action
    {
        None,
        Up,
        Down,
        Left,
        Right
    };

    private float speed = 1f;

    // tracking
    public int berriesEaten = 0;
    public int health = 10;
    private bool isDead { get { return health > 0; } }

    // visuals
    public Sprite alive;
    public Sprite dead;

    // actions
    List<Action> actions = new List<Action>();
    private int actionSize;
    private int stateSize;

    Action action;

    private GameState state = new GameState();

    private void Awake()
    {
        actionSize = Enum.GetNames(typeof(Action)).Length;
    }

    private void Start()
    {
        action = Action.None;
    }

    public void Init(int stateSize)
    {
        berriesEaten = 0;
        health = 10;

        this.stateSize = stateSize;
    }
    public void SetDNA(DNA dna)
    {
        if(dna.genes.Length != stateSize)
        {
            Debug.LogError("ERROR: provided dna is the wrong size. expected: " + stateSize + ", got: " + dna.genes.Length);
            return;
        }

        actions.Clear();
        foreach(var c in dna.genes)
        {
            actions.Add((Action)Chromosome.ToID(c));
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
        if (health <= 0) return;

        var dir = new Vector3(0,0,0);
        switch(action)
        {
            case Action.Up:
                dir += new Vector3(0, speed * Time.deltaTime, 0);
                break;
            case Action.Down:
                dir -= new Vector3(0, speed * Time.deltaTime, 0);
                break;
            case Action.Left:
                dir -= new Vector3(speed * Time.deltaTime, 0, 0);
                break;
            case Action.Right:
                dir += new Vector3(speed * Time.deltaTime, 0, 0);
                break;
        }


        transform.rotation = Quaternion.LookRotation(transform.position + dir, transform.up);
        transform.position += dir;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Hunter"))
        {
            health -= 10;
            GetComponent<SpriteRenderer>().sprite = dead;
        }
        else if(other.gameObject.CompareTag("Berry"))
        {
            other.gameObject.transform.position = new Vector3(0, 1000, 0);
            berriesEaten++;
        }
    }
}