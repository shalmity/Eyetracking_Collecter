using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Grid_HandleAnswers : MonoBehaviour /*************** Store all answers for grid-type questions ***************/
{
    private ToggleGroup[] rows;
    private Toggle[] columns;

    private void Start()
    {
        HandleAnswers();
    }
    public void HandleAnswers() //handle the grid answers
    {
        List<string> answers = new List<string>();
        List<string> rowNames = new List<string>();
        string answerRow = "";
        string cellDelimiter = "";
        rows = GetComponentsInChildren<ToggleGroup>();
        int answerCount = 0;
        foreach (ToggleGroup row in rows) //loop for each row
        {
            bool firstRun = true;
            columns = row.GetComponentsInChildren<Toggle>();
            Transform rowT = columns[0].gameObject.transform.GetChild(2);
            string rowLabel = rowT.GetComponentInChildren<Text>().text; //obtain the row string
            rowNames.Add(rowLabel);
            bool rowAnswered = false;
            foreach (Toggle check in columns) //loop for each column
            {
                if (check.isOn)
                {
                    rowAnswered = true; //check if the row is answered at any column
                    if (firstRun) //first answer
                    {
                        cellDelimiter = "";
                    }
                    else
                    {
                        cellDelimiter = ",";
                    }
                    firstRun = false;
                    Transform column = check.gameObject.transform.GetChild(1);
                    string text = column.GetComponentInChildren<Text>().text; //obtain the column string
                    answerRow += cellDelimiter + text;
                }
            }
            if (rowAnswered) //+1 if row is answered
            {
                answerCount++;
            }
            answers.Add(answerRow); //add the answer to list of answers
            answerRow = ""; //clear the variable for next loop
        }
        StoreAnswer script = GetComponent<StoreAnswer>();
        script.saveGridAnswer(answers, rowNames, answerCount); //store the whole answer (list)
    }
}
