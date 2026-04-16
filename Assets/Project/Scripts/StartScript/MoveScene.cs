using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MoveScene : MonoBehaviour
{
    public string sceneName;
    public string saveorload;
    Manager manager;
    void Awake()
    {
        manager = GameObject.Find("Manager").GetComponent<Manager>();
    }
    public void OnClick()
    {
        if (saveorload == "save")
        {
            manager.isSaveScene = true;
            manager.isLoadScene = false;
            manager.isTutorialScene = false;
        }
        else if(saveorload == "load")
        {
            manager.isSaveScene = false;
            manager.isLoadScene = true;
            manager.isTutorialScene = false;
        }
        else if(saveorload == "tutorial")
        {
            manager.isSaveScene = false;
            manager.isLoadScene = false;
            manager.isTutorialScene = true;
        }
        SceneManager.LoadScene(sceneName);
    }
}
