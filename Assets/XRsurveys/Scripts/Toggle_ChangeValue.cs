using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Toggle_ChangeValue : MonoBehaviour /*************** handles the question which are using toggle component***************/
{
    public Toggle toggle;
    private Toggle[] main;
    public void ChangeValue()
    {
        StoreAnswer script = GetComponentInParent<StoreAnswer>();
        if (toggle.isOn==true)
        {
            string text = toggle.GetComponentInChildren<Text>().text;
            script.saveAnswer(text);
        }
        else
        {
            script.saveAnswer("");
        }
    }

    public void ChangeValueMultipleChoice()
    {        
        StoreAnswer script = GetComponentInParent<StoreAnswer>();
        main = script.GetComponentsInChildren<Toggle>();
        List<string> checkboxes = new List<string>();
        checkboxes.Clear();
        int trueCount = 0;
        foreach (Toggle check in main)
        {            
            if (check.isOn == true)
            {
                string text = check.GetComponentInChildren<Text>().text;
                checkboxes.Add(text);
                trueCount++;                
            }            
        }
        if (trueCount == 0)
        {
            //checkboxes.Add("No answer");
        }
        script.saveMultipleAnswer(checkboxes);
    }

    
}
