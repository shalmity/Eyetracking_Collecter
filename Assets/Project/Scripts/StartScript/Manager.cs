using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Manager : MonoBehaviour
{
    public string id;
    public bool isLoadScene = false;
    public bool isSaveScene = false;
    public bool isTutorialScene = false;
    public string mode;
    public string loadedID;
    public Material[] savedMaterials;
    public Material[] loadedMaterials;
    public AudioClip[] audios;

    void Awake()
    {
        var obj = GameObject.FindGameObjectsWithTag("Manager");
        if (obj.Length == 1)
        {
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (isLoadScene || isSaveScene || isTutorialScene)
        {
            if (Input.GetKeyDown(KeyCode.P))
            {
                SceneManager.LoadScene("StartScene");
                isLoadScene = false;
                isSaveScene = false;
            }
        }
    }
}
