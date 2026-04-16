using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectMode : MonoBehaviour
{
    public List<string> modes = new List<string>();
    public Dropdown lists;
    private Manager manager;

    void Start()
    {
        lists = GameObject.Find("SelectMode").GetComponent<Dropdown>();
        manager = GameObject.Find("Manager").GetComponent<Manager>();

        modes.Add("Heatmap");
        modes.Add("Numbers");
        modes.Add("Both");

        lists.ClearOptions();
        lists.AddOptions(modes);
    }

    void Update()
    {
        manager.mode = lists.options[lists.value].text;
    }
}
