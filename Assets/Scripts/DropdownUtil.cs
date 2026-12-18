using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class DropdownUtil : MonoBehaviour
{
    public enum SupportedEnums
    {
        Crossover,
        Heuristic
    }

    public TMP_Dropdown dropdown;
    public SupportedEnums selecting;

    private void OnValidate()
    {
        dropdown = GetComponent<TMP_Dropdown>();
        switch (selecting)
        {
            case SupportedEnums.Crossover:
                MakeOptions(CrossoverFunctions.CrossoverMethod.FirstParent);
                break;
            case SupportedEnums.Heuristic:
                MakeOptions(SwapableFunctions.FitnessHeuristics.effectiveHealthTimesFood);
                break;
        }
    }

    private void Awake()
    {
        dropdown = GetComponent<TMP_Dropdown>();
        switch (selecting)
        {
            case SupportedEnums.Crossover:
                MakeOptions(CrossoverFunctions.CrossoverMethod.FirstParent);
                break;
            case SupportedEnums.Heuristic:
                MakeOptions(SwapableFunctions.FitnessHeuristics.effectiveHealthTimesFood);
                break;
        }
    }

    void MakeOptions(Enum type)
    {
        Type t = type.GetType();
        List<TMP_Dropdown.OptionData> opts = new List<TMP_Dropdown.OptionData>();

        var names = Enum.GetNames(t);
        foreach ( var name in names)
        {
            opts.Add(new TMP_Dropdown.OptionData(name));
        }

        dropdown.ClearOptions();
        dropdown.AddOptions(opts);
     
    }
}
