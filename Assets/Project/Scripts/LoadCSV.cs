using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class LoadCSV : MonoBehaviour
{
    public string filename;
    public CoordManager coordManager;
    string[] text;
    private Manager manager;
    public void Start()
    {
        manager = GameObject.Find("Manager").GetComponent<Manager>();
        coordManager = GameObject.Find("CoordManager").GetComponent<CoordManager>();

        filename = manager.loadedID;
    }

    public void LoadCoordsFromCSV()
    {
        List<string[]> lines = new List<string[]>();
        StreamReader reader = new StreamReader(Application.persistentDataPath + "/" + filename);

        while (!reader.EndOfStream)
        {
            string line = reader.ReadLine();
            string[] values = line.Split(',');
            lines.Add(values);
        }
        reader.Close();
        print(lines.Count);
        for (int i = 1; i < lines.Count; i++)
        {
            float num = float.Parse(lines[i][0]);
            float x = float.Parse(lines[i][1]);
            float y = float.Parse(lines[i][2]);
            
            coordManager.coord_x.Add(x);
            coordManager.coord_y.Add(y);
        }
    }
}

