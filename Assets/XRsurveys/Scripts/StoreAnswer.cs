using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoreAnswer : MonoBehaviour /*************** Store answer of the survey question **************/
{
    public int questionId;
    public string[] nameId;
    public int questionIndex;
    public bool mandatoryQuestion;
    public string questionType;
    public string helpText;    
    public string questionText;
    public string answer;
    public bool single;
    public bool multiple;    
    public bool grid;
    public bool answered;
    public List<string> multipleAnswer;
    public List<string> gridAnswers;
    public List<string> gridRows;

    private void Awake()
    {
        answered = false;
    }
    public void saveAnswer(string a) //single answer question
    {
        answer = a;
        single = true;
        if (a!="")
        {
            answered = true;
        }
        else
        {
            answered = false;
        }
    }
    public void saveMultipleAnswer(List<string> a) //multiple-choice question
    {
        multipleAnswer = a;
        multiple = true;
        if (a.Count !=0)
        {
            answered = true;
        }
        else
        {
            answered = false;
        }
    }    
    public void saveGridAnswer(List<string> a, List<string> b, int answerCount) //gridy-type question
    {
        gridAnswers = a;
        gridRows = b;
        grid = true;
        if (answerCount==nameId.Length)
        {
            answered = true;
        }
        else
        {
            answered = false;
        }
    }
}
