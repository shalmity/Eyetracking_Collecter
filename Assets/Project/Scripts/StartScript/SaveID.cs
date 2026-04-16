using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SaveID : MonoBehaviour
{
    private InputField input;
    public string nameId;
    public GameObject manager;

    void Start()
    {
        manager = GameObject.FindGameObjectWithTag("Manager");
        input = gameObject.GetComponent<InputField>();
        var submit = new InputField.SubmitEvent();
        submit.AddListener(SaveNameID);
        if (input != null)
        {
            input.onEndEdit = submit;
        }

    }

    public void SaveNameID(string id)
    {
        manager.GetComponent<Manager>().id = id;
    }
}