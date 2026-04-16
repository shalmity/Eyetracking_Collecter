using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Tutorial : MonoBehaviour
{
    public Material[] m;
    private float time;
    private float maxTime;
    int i = 0;
    void Start()
    {
        time = 0f;
        maxTime = 5.0f;
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;
        if(time >= maxTime)
        {
            i++;
            GetComponent<MeshRenderer>().material = m[i];
            if(i > 6)
                SceneManager.LoadScene("StartScene");
            time = 0;
        }
    }
}
