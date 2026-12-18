using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class SliderUtil : MonoBehaviour
{
    public Slider slider;
    public TextMeshProUGUI text;

    private void OnValidate()
    {
        slider = GetComponent<Slider>();
        text = transform.GetComponentInChildren<TextMeshProUGUI>();
        slider.onValueChanged.AddListener(UpdateVals);
    }
    private void Awake()
    {
        slider = GetComponent<Slider>();
        text = transform.GetComponentInChildren<TextMeshProUGUI>();
        slider.onValueChanged.AddListener(UpdateVals);
    }

    public void UpdateVals(float val)
    {
        text.text = gameObject.name + ": " + val;
    }
}
