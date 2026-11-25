
using System;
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
    private int berriesEaten = 0;
    private int health = 10;
    private bool isDead { get { return health > 0; } }

    // visuals
    public Sprite alive;
    public Sprite dead;

    // actions
    DNA actionSet;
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

        actionSet = dna.Clone();
        ApplyDNAStateRange();
    }
    public void ApplyDNAStateRange()
    {
    }
    public void SetGameState(GameState state)
    {

    }
    public void SelectAction()
    {

    }
}