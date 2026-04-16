using System.Collections.Generic;
using UnityEngine;
using System.Text.RegularExpressions;

public class SendAnswers : MonoBehaviour /*************** submits all survey answers to .csv file***************/
{
    GameObject[] answers;
    public GameObject submitOk;
    public GameObject submitWarningMandatory;

    public void findAnswers() //find all answers and send them to .csv + chceck mandatory questions
    {
        List<string> store = new List<string>();
        List<string> header = new List<string>();
        List<string> idHeader = new List<string>();
        int notAnswered = 0;
        answers = GameObject.FindGameObjectsWithTag("Answer");
        foreach (GameObject a in answers)
        {
            StoreAnswer answer = a.GetComponent<StoreAnswer>();
            bool mandatory = answer.mandatoryQuestion;
            bool answered = answer.answered;
            bool mandatoryQ_OK = CheckMandatoryQ(mandatory, answered);
            if (mandatoryQ_OK)
            {
                bool single = answer.single;
                bool multiple = answer.multiple;
                bool grid = answer.grid;
                if (multiple)
                {
                    string multipleText = "";
                    string cellDelimiter = "";
                    List<string> multipleAnswers = answer.multipleAnswer;
                    for (int i = 0; i < multipleAnswers.Count; i++)
                    {
                        if (i == 0)
                        {
                            cellDelimiter = "";
                        }
                        else
                        {
                            cellDelimiter = ",";
                        }
                        multipleText += cellDelimiter + multipleAnswers[i];
                    }
                    store.Add(multipleText);
                    header.Add(answer.questionText);
                    for (int d = 0; d < answer.nameId.Length; d++)
                    {
                        idHeader.Add(answer.nameId[d]);
                    }
                }
                if (grid)
                {
                    List<string> gridAnswers = answer.gridAnswers;
                    List<string> rowNames = answer.gridRows;
                    int w = 0;
                    foreach (string x in gridAnswers)
                    {
                        store.Add(x);
                    }
                    foreach (string y in rowNames)
                    {
                        string gridheader = answer.questionText + " [" + y + "]";
                        header.Add(gridheader);
                        idHeader.Add(answer.nameId[w]);
                        w++;
                    }
                }
                if (single)
                {
                    string textToClean = answer.answer;
                    Regex regex = new Regex(@"[\n\t]");
                    string text = regex.Replace(textToClean, " ");
                    store.Add(text);
                    header.Add(answer.questionText);
                    for (int d = 0; d < answer.nameId.Length; d++)
                    {
                        idHeader.Add(answer.nameId[d]);
                    }
                }
            }
            else
            {
                //Debug.Log("<Color=red> Není vyplněna povinnná otázka číslo " + (answer.questionIndex+1) + "</color>");
                notAnswered++;
            }
        }
        if (notAnswered == 0)
        {
            CSVManager.AppendToResponse(store, header, idHeader);
            //Debug.Log("<Color=green> Odpovědi úspěšně odeslány </color>");            
            submitOk.SetActive(true);
        }
        else
        {
            submitWarningMandatory.SetActive(true); //if there is any unanswered mandatory question, show warning and don´t submit the answers
        }
    }
    private bool CheckMandatoryQ(bool mandatory, bool answered) //check if mandatory question was answered
    {
        if ((mandatory) & (!answered))
        {
            return (false);
        }
        else
        {
            return (true);
        }
    }
}
