using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class LoadID : MonoBehaviour
{
    public string[] csvFiles;
    public List<string> csvFileNames = new List<string>();
    string[] text;
    public Dropdown lists;
    private Manager manager;

    void Start()
    {
        lists = GameObject.Find("SelectFiles").GetComponent<Dropdown>();
        manager = GameObject.Find("Manager").GetComponent<Manager>();
        csvFiles = Directory.GetFiles(Application.persistentDataPath, "*.csv");

        for (int i = 0; i < csvFiles.Length; i++)
        {
            text = csvFiles[i].Split('\\');
            csvFileNames.Add(text[1]);
        }

        lists.ClearOptions();
        lists.AddOptions(csvFileNames);
    }

    void Update()
    {
        manager.loadedID = lists.options[lists.value].text;
    }
}
