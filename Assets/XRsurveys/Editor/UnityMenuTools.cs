using UnityEditor;
using UnityEngine;

public class UnityMenuTools /*************** handles Unity menu items***************/
{
    [MenuItem("XRsurveys/Import survey description and name from .csv %F1", false, 1)]
    static void DEV_ShowForm()
    {
        ImportSurveyForm.LoadIntroduction();
        EditorApplication.Beep();        
    }

    [MenuItem("XRsurveys/Import survey from .csv %F2", false, 2)]
    static void DEV_Instance()
    {
        ImportSurveyForm.generateQuestions();
        EditorApplication.Beep();
        Debug.Log("Survey imported");
    }

    [MenuItem("XRsurveys/Update survey from .csv %F3", false, 3)]
    static void DEV_Update()
    {
        ImportSurveyForm.updateQuestions();
        EditorApplication.Beep();
        Debug.Log("Survey updated");
    }

    [MenuItem("XRsurveys/Show responses csv. file in explorer (for export to Google drive)", false, 4)]
    static void DEV_ShowResponse()
    {
        EditorUtility.RevealInFinder(Application.dataPath + "/SurveyResponses/XRS_Responses.csv");
    }
}