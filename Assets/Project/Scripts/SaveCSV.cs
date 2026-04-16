using System.IO;
using System.Text;
using UnityEngine;

public class SaveCSV : MonoBehaviour
{
    CoordManager coordManager;
    public StreamWriter sw;

    private float time_Repeat;
    private float timeDelay_Repeat;
    private float time_limit;
    public float time;
    public float Num_Count;
    

    void Start()
    {
        coordManager = GameObject.Find("CoordManager").GetComponent<CoordManager>();
        time_Repeat = 0f;
        timeDelay_Repeat = 0.02f;
    }


    void Update()
    {
        time_Repeat += Time.deltaTime;

        if (time_Repeat >= timeDelay_Repeat)
        {
            if (coordManager.IsTransfferAbled == true)
            {
                Num_Count++;
                SaveXYtoCSV(Num_Count.ToString(), coordManager.Coord_X.ToString(), coordManager.Coord_Y.ToString());
            }
            time_Repeat = 0f;
        }
    }

    public void SaveXYtoCSV(string txt1, string txt2, string txt3)
    {
        string[] s1 = {txt1,txt2,txt3};
        string s2 = string.Join(",", s1);

        sw.WriteLine(s2);
    }
}
