using UnityEditor;
using UnityEngine;

public class AboutWindow : EditorWindow /*************** handles About content ***************/
{
    [MenuItem("XRsurveys/About %F4", false, 100)]
    public static void About()
    {
        EditorWindow.GetWindow<AboutWindow>("About");
    }
    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 300, 100), "XRsurveys Google Forms for Unity \nVersion: 1.0 \nSupport: info@xrsurveys.com \nDocumentation: https://docs.xrsurveys.com \n© 2021 xrsurveys.com", EditorStyles.boldLabel);        
        Texture logo = Resources.Load("Logo_xrsurveys1") as Texture;
        GUI.Label(new Rect(10, 100, 200, 61), logo);
    }
}