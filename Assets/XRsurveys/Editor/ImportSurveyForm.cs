using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using System.IO;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static class ImportSurveyForm /*************** handles the survey import from .csv ***************/
{
    public static List<Question_properties> survey = new List<Question_properties>();
    public static List<GameObject> existing;
    public static void LoadIntroduction()
    {
        string firstLine = File.ReadLines(Application.dataPath + "/Scripts/Resources/XRS_ExportedForm.csv").First();
        string[] polozka = firstLine.Split(new char[] { '\t' });
        GameObject introductionText = GameObject.FindGameObjectWithTag("Introduction");
        GameObject surveyNameText = GameObject.FindGameObjectWithTag("SurveyName");

        if ((introductionText != null) && (surveyNameText != null))
        {
            Undo.RecordObject(introductionText.GetComponent<Text>(), "Change introduction");
            introductionText.GetComponent<Text>().text = polozka[1];
            EditorUtility.SetDirty(introductionText);
            PrefabUtility.RecordPrefabInstancePropertyModifications(introductionText.gameObject);
            Undo.RecordObject(surveyNameText.GetComponent<Text>(), "Change Survey Name");
            surveyNameText.GetComponent<Text>().text = polozka[0];
            EditorUtility.SetDirty(surveyNameText);
            PrefabUtility.RecordPrefabInstancePropertyModifications(surveyNameText.gameObject);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
            Debug.Log("Survey info imported");
        }
        else
        {
            Debug.LogError("Menu prefab is missing -> please insert the Menu prefab (or Main prefab) first");
        }
    }
    
    public static void loadForm()
    {
        string[] radka = File.ReadAllLines(Application.dataPath + "/Scripts/Resources/XRS_ExportedForm.csv");
        for (int i = 1; i < radka.Length; i++)//divide the row with ,
        {
            string[] polozka = radka[i].Split(new char[] { '\t' }); //Tab separator
            for (int t = 0; t < polozka.Length; t++) //Trim of the special or invisible chars
            {
                polozka[t] = polozka[t].Trim();
            }
            if (polozka[0] != "")   //if the first item contains some text        
            {
                Question_properties a = new Question_properties();  //fill the list with data which are common for all question-types
                a.id = ConvertToInt(polozka[0]);
                Debug.Log(polozka[1]);
                a.nameId = polozka[1].Split(new char[] { '*' });
                a.index = ConvertToInt(polozka[2]);
                a.typ = polozka[3];
                a.povinnost = ConvertToBool(polozka[4]);
                a.helpText = polozka[5];
                a.otazka = polozka[6];
                int position = 7; // next positions are dedicated for specialized question types
                if ((a.typ == "DATE") || (a.typ == "DATETIME")) //date specific question type an so on...
                {
                    a.includeYear = ConvertToBool(polozka[position]);
                }
                if ((a.typ == "MULTIPLE_CHOICE") || (a.typ == "CHECKBOX"))
                {
                    a.hasOtherOption = ConvertToBool(polozka[7]);
                    for (int x = position+1; x < polozka.Length; x++)
                    {
                        if (polozka[x] != "")
                        {
                            a.moznost.Add(polozka[x]);
                        }
                    }
                }
                if (a.typ == "LIST")
                {
                    for (int x = position; x < polozka.Length; x++)
                    {
                        if (polozka[x] != "")
                        {
                            a.moznost.Add(polozka[x]);
                        }
                    }
                }
                if (a.typ == "SCALE")
                {
                    a.lNazev = polozka[position];
                    a.pNazev = polozka[position+1];
                    a.dolniHranice = ConvertToInt(polozka[position+2]);
                    a.horniHranice = ConvertToInt(polozka[position+3]);
                }
                if ((a.typ == "GRID") || (a.typ == "CHECKBOX_GRID"))
                {
                    a.pocetSloupcu = ConvertToInt(polozka[position]);
                    int poziceSloupcu = position+1; //position where columns begin
                    int pozicePoctuRadku = poziceSloupcu + a.pocetSloupcu;
                    a.pocetRadku = ConvertToInt(polozka[pozicePoctuRadku]);
                    for (int p = poziceSloupcu; p < (a.pocetSloupcu + poziceSloupcu); p++)
                    {
                        if (polozka[p] != "")
                        {
                            a.moznostSl.Add(polozka[p]);
                        }
                    }
                    for (int rd = pozicePoctuRadku + 1; rd < polozka.Length; rd++)
                    {
                        if (polozka[rd] != "")
                        {
                            a.moznostRd.Add(polozka[rd]);
                        }
                    }
                }
                survey.Add(a);
            }
            else
            {
                Debug.Log("<Color=red> Question error </color>");
            }
        }
    }
    
    public static void generateQuestions() //survey question generation into the scene
    {
        loadForm();
        GameObject questions = new GameObject(); //create main group
        questions.name = "Questions";
        questions.tag = "Survey";
        foreach (Question_properties a in survey)
        {
            MainGeneration(a, questions);
        }
        survey.Clear();
    }
    public static void updateQuestions() //survey question update - information and text will be overwritten, question positions will remain the same. Brand new questions will be added to the scene
    {
        GameObject questions = new GameObject(); //create main group
        questions.name = "NewQuestions";
        loadForm();
        existing = new List<GameObject>(GameObject.FindGameObjectsWithTag("Answer"));
        foreach (Question_properties a in survey)
        {
            bool found = false;
            foreach (GameObject x in existing)
            {
                StoreAnswer answer = x.GetComponent<StoreAnswer>();
                if ((answer.questionId == a.id) & (answer.questionType == a.typ))
                {                    
                    FillQInfo(answer, a); //overwrite the basic informations
                    GameObject question = answer.transform.parent.GetComponent<Question_Teleport>().mainParent;
                    FillQuestion(question, a, true);                   
                    EditorUtility.SetDirty(answer); //needed for changes to show in the scene
                    if ((a.typ == "DATETIME")||(a.typ == "DATE"))
                    {
                        answer.GetComponentInChildren<Date_Handler>().includeYear = a.includeYear;
                        EditorUtility.SetDirty(answer.GetComponentInChildren<Date_Handler>());
                    }
                    if ((a.typ == "MULTIPLE_CHOICE") || (a.typ == "CHECKBOX") || (a.typ == "LIST") || (a.typ == "GRID") || (a.typ == "CHECKBOX_GRID"))
                    {                        
                        if (answer.transform.childCount > 0)
                        {
                            for (int i = answer.transform.childCount - 1; i >= 0; i--)
                            {
                                Object.DestroyImmediate(answer.transform.GetChild(i).gameObject);
                            }                           
                        }
                    }                    
                    if (a.typ == "MULTIPLE_CHOICE")
                    {
                        ToggleGroup skupinaMoznosti = answer.GetComponent<ToggleGroup>();
                        CreateMultipleChoice(answer.gameObject, skupinaMoznosti, a);
                    }
                    if (a.typ == "CHECKBOX")
                    {
                        CreateCheckBox(answer.gameObject, a);                        
                    }
                    if (a.typ == "LIST")
                    {
                        CreateList(answer.gameObject, a);
                    }
                    if (a.typ == "SCALE")
                    {
                        if (answer.transform.childCount > 0)
                        {                            
                            for (int i = answer.transform.childCount - 2; i >= 1; i--)
                            {
                                Object.DestroyImmediate(answer.transform.GetChild(i).gameObject);
                            }
                        }
                        ToggleGroup skupinaMoznosti = answer.GetComponent<ToggleGroup>();
                        CreateScale(answer.gameObject, skupinaMoznosti, a);
                        Text[] labels =answer.GetComponentsInChildren<Text>();
                        foreach (var label in labels)
                        {
                            EditorUtility.SetDirty(label);
                        }
                    }
                    if (a.typ == "GRID")
                    {
                        CreateGrid(answer.gameObject, a);
                    }
                    if (a.typ == "CHECKBOX_GRID")
                    {
                        CreateCheckBox_Grid(answer.gameObject, a);
                    }
                    found = true;                
                }
                if ((answer.questionId == a.id) & (answer.questionType != a.typ))
                {
                    Debug.Log("Changing questionType");
                    GameObject question = answer.transform.parent.gameObject;
                    Object.DestroyImmediate(answer.gameObject);
                    HandleQTypes(a, question);
                    found = true;
                }
            }
            if (!found) //if the question in survey is new, new question will be added to the scene
            {                 
                MainGeneration(a,questions);
            }
        }
        if (questions.transform.childCount==0)
        {
            Object.DestroyImmediate(questions);//no new questions
        }        
        survey.Clear();
        existing.Clear();
    }
    public static void MainGeneration(Question_properties a, GameObject questions) //main question generator
    {
        GameObject question = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/Question.prefab", typeof(GameObject))); //insert the prefab
        HandleQuestionItems handleQ = question.GetComponent<HandleQuestionItems>();
        GameObject answerLoc = handleQ.answerLocation;
        FillQuestion(question, a, false);
        question.transform.SetParent(questions.transform, false);
        HandleQTypes(a, answerLoc);
    }
    public static void FillQuestion(GameObject question, Question_properties a, bool update) //fill in common question info
    {
        question.name = "Question " + (a.index + 1);
        HandleQuestionItems handleQ = question.GetComponent<HandleQuestionItems>();
        Text qText = handleQ.questionText;
        Text qIndex = handleQ.index;
        Text qHelp = handleQ.helpText;
        GameObject helpLoc = handleQ.helpLocation;
        qText.text = a.otazka;
        if (a.povinnost)
        {
            qIndex.text = (a.index + 1).ToString() + "*";
        }
        else
        {
            qIndex.text = (a.index + 1).ToString();
        }
        qHelp.text = a.helpText;
        if (a.helpText =="0")
        {
            helpLoc.SetActive(false);
        }
        else
        {
            helpLoc.SetActive(true);
        }
        if (update)
        {
            EditorUtility.SetDirty(qText);
            EditorUtility.SetDirty(qIndex);
            EditorUtility.SetDirty(qHelp);
        }
    }
    public static void HandleQTypes(Question_properties a, GameObject question) //handle diffrent question-types
    {
        if (a.typ == "DATETIME")
        {
            GameObject moznosti = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/TimeAnswer.prefab", typeof(GameObject)));
            StoreAnswer store = moznosti.GetComponent<StoreAnswer>();
            FillQInfo(store, a);
            store.single = true;
            moznosti.transform.SetParent(question.transform, false);
            GameObject input = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/DateTimeInput.prefab", typeof(GameObject)));
            input.transform.SetParent(moznosti.transform, false);
            Date_Handler dateScript = input.GetComponent<Date_Handler>();
            dateScript.includeYear = a.includeYear;
        }
        if (a.typ == "DATE")
        {
            GameObject moznosti = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/TimeAnswer.prefab", typeof(GameObject)));
            StoreAnswer store = moznosti.GetComponent<StoreAnswer>();
            FillQInfo(store, a);
            store.single = true;
            moznosti.transform.SetParent(question.transform, false);
            GameObject input = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/DateInput.prefab", typeof(GameObject)));
            input.transform.SetParent(moznosti.transform, false);
            Date_Handler dateScript = input.GetComponent<Date_Handler>();
            dateScript.includeYear = a.includeYear;
        }
        if (a.typ == "TIME")
        {
            GameObject moznosti = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/TimeAnswer.prefab", typeof(GameObject)));
            StoreAnswer store = moznosti.GetComponent<StoreAnswer>();
            FillQInfo(store, a);
            store.single = true;
            moznosti.transform.SetParent(question.transform, false);
            GameObject input = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/TimeInput.prefab", typeof(GameObject)));
            input.transform.SetParent(moznosti.transform, false);
        }
        if (a.typ == "DURATION")
        {
            GameObject moznosti = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/TimeAnswer.prefab", typeof(GameObject)));
            StoreAnswer store = moznosti.GetComponent<StoreAnswer>();
            FillQInfo(store, a);
            store.single = true;
            moznosti.transform.SetParent(question.transform, false);
            GameObject input = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/DurationInput.prefab", typeof(GameObject)));
            input.transform.SetParent(moznosti.transform, false);
        }
        if ((a.typ == "TEXT")|| (a.typ == "PARAGRAPH_TEXT"))
        {
            GameObject moznosti = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/InputText.prefab", typeof(GameObject)));
            StoreAnswer store = moznosti.GetComponent<StoreAnswer>();
            FillQInfo(store, a);
            store.single = true;
            moznosti.transform.SetParent(question.transform, false);
        }
        if (a.typ == "MULTIPLE_CHOICE")
        {
            GameObject moznosti = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/MultiAnswer.prefab", typeof(GameObject)));
            StoreAnswer store = moznosti.GetComponent<StoreAnswer>();
            FillQInfo(store, a);
            store.single = true;
            moznosti.transform.SetParent(question.transform, false);
            ToggleGroup skupinaMoznosti = moznosti.AddComponent<ToggleGroup>();
            skupinaMoznosti.allowSwitchOff=true;
            CreateMultipleChoice(moznosti, skupinaMoznosti, a);
        }
        if (a.typ == "CHECKBOX")
        {
            GameObject moznosti = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/MultiAnswer.prefab", typeof(GameObject)));
            moznosti.transform.SetParent(question.transform, false);
            StoreAnswer store = moznosti.GetComponent<StoreAnswer>();
            FillQInfo(store, a);
            store.multiple = true;
            CreateCheckBox(moznosti, a);
        }
        if (a.typ == "LIST")
        {
            GameObject moznosti = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/ListAnswer.prefab", typeof(GameObject)));
            moznosti.transform.SetParent(question.transform, false);
            StoreAnswer store = moznosti.GetComponent<StoreAnswer>();
            FillQInfo(store, a);
            store.single = true;
            CreateList(moznosti, a);
        }
        if (a.typ == "SCALE")
        {
            GameObject moznosti = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/ScaleMain.prefab", typeof(GameObject)));
            StoreAnswer store = moznosti.GetComponent<StoreAnswer>();
            FillQInfo(store, a);
            store.single = true;
            moznosti.transform.SetParent(question.transform, false);
            ToggleGroup skupinaMoznosti = moznosti.AddComponent<ToggleGroup>();
            skupinaMoznosti.allowSwitchOff = true;
            CreateScale(moznosti, skupinaMoznosti, a);
        }
        if (a.typ == "GRID")
        {
            GameObject moznosti = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/GridMain.prefab", typeof(GameObject)));
            StoreAnswer store = moznosti.GetComponent<StoreAnswer>();
            FillQInfo(store, a);
            store.grid = true;
            moznosti.transform.SetParent(question.transform, false);
            CreateGrid(moznosti, a);
        }
        if (a.typ == "CHECKBOX_GRID")
        {
            GameObject moznosti = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/GridMain.prefab", typeof(GameObject)));
            StoreAnswer store = moznosti.GetComponent<StoreAnswer>();
            FillQInfo(store, a);
            store.grid = true;
            moznosti.transform.SetParent(question.transform, false);
            CreateCheckBox_Grid(moznosti, a);
        }
    }
    
    public static void CreateCheckBox(GameObject parent, Question_properties a) //cretae checkboxes
    {        
        for (int i = 0; i < a.moznost.Count; i++)
        {
            Toggle moznost = (Toggle)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/Check.prefab", typeof(Toggle)));                   
            moznost.GetComponentInChildren<Text>().text = a.moznost[i]; //set the text with corresponding choice
            moznost.transform.SetParent(parent.transform, false);
        }
        if (a.hasOtherOption) //create input item for filling in the other option
        {
            GameObject otherOption = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/CheckOther.prefab", typeof(GameObject)));
            otherOption.transform.SetParent(parent.transform, false);
        }
    }

    public static void CreateMultipleChoice(GameObject parent,ToggleGroup skupinaMoznosti, Question_properties a)
    {
        for (int i = 0; i < a.moznost.Count; i++)
        {
            Toggle moznost = (Toggle)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/Radio.prefab", typeof(Toggle)));
            moznost.GetComponentInChildren<Text>().text = a.moznost[i];
            moznost.transform.SetParent(parent.transform, false);
            moznost.group = skupinaMoznosti;
        }
        if (a.hasOtherOption)
        {
            GameObject otherOption = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/RadioOther.prefab", typeof(GameObject)));
            otherOption.transform.SetParent(parent.transform, false);
        }
    }

    public static void CreateList(GameObject parent, Question_properties a)
    {
        GameObject rozbalovaci = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/DDMain.prefab", typeof(GameObject))); //main drop down button
        rozbalovaci.transform.SetParent(parent.transform, false);        
        GameObject group = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/DDGroup.prefab", typeof(GameObject)));        
        group.transform.SetParent(rozbalovaci.transform, false);
        group.SetActive(false);        
        for (int i = 0; i < a.moznost.Count; i++)
        {
            Button moznost = (Button)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/DDSub.prefab", typeof(Button))); //choice item
            moznost.GetComponentInChildren<Text>().text = a.moznost[i]; 
            moznost.transform.SetParent(group.transform, false);
        }
    }

    public static void CreateScale(GameObject parent, ToggleGroup skupinaMoznosti, Question_properties a)
    {
        Transform lastLabel;
        lastLabel = parent.transform.GetChild(1);
        parent.GetComponent<Scale_Labels>().fillLabels(a.lNazev, a.pNazev); //fill in the labels                                                                                       
        for (int i = a.dolniHranice; i <= a.horniHranice; i++)
        {
            Toggle moznost = (Toggle)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/Scale.prefab", typeof(Toggle)));                                        
            moznost.GetComponentInChildren<Text>().text = i.ToString(); 
            moznost.transform.SetParent(parent.transform, false);
            moznost.group = skupinaMoznosti;
        }
        lastLabel.SetAsLastSibling();
    }

    public static void CreateGrid(GameObject parent, Question_properties a)
    {
        for (int i = 0; i < a.pocetRadku; i++)
        {
            GameObject radek = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/GridRow.prefab", typeof(GameObject)));
            radek.name = "Row " + (i + 1);
            radek.transform.SetParent(parent.transform, false);
            ToggleGroup radekGroup = radek.AddComponent<ToggleGroup>();
            radekGroup.allowSwitchOff = true;
            for (int x = 0; x < a.pocetSloupcu; x++) //for all columns
            {
                Toggle moznost = (Toggle)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/GridRadio.prefab", typeof(Toggle))); 
                moznost.transform.SetParent(radek.transform, false);
                Text[] textPopisku; //text for column[0] and row[1]
                textPopisku = moznost.GetComponentsInChildren<Text>();
                textPopisku[0].text = a.moznostSl[x];
                textPopisku[1].text = a.moznostRd[i];
                if (i != 0)//column text visible only with first row
                {
                    textPopisku[0].enabled = false;
                }
                if (x != 0) //rowtext visible only with first column
                {
                    textPopisku[1].enabled = false;
                }
                moznost.group = radekGroup;
            }
        }
    }

    public static void CreateCheckBox_Grid(GameObject parent, Question_properties a)
    {
        for (int i = 0; i < a.pocetRadku; i++)
        {
            GameObject radek = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/GridRow.prefab", typeof(GameObject)));
            radek.name = "Row " + (i + 1);
            radek.transform.SetParent(parent.transform, false);
            ToggleGroup radekGroup = radek.AddComponent<ToggleGroup>();
            for (int x = 0; x < a.pocetSloupcu; x++)
            {
                Toggle moznost = (Toggle)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath("Assets/Prefabs/GridCheck.prefab", typeof(Toggle)));                   
                moznost.transform.SetParent(radek.transform, false);
                Text[] sloupecText;
                sloupecText = moznost.GetComponentsInChildren<Text>();
                sloupecText[0].text = a.moznostSl[x];
                sloupecText[1].text = a.moznostRd[i];
                if (i != 0)
                {
                    sloupecText[0].enabled = false;
                }
                if (x != 0)
                {
                    sloupecText[1].enabled = false;
                }
            }
        }
    }

    public static void FillQInfo(StoreAnswer store, Question_properties a) //fill the basic question info
    {
        store.questionId = a.id;
        store.nameId = a.nameId;
        store.questionIndex = a.index;
        store.mandatoryQuestion = a.povinnost;
        store.questionType = a.typ;        
        store.helpText = a.helpText;
        store.questionText = a.otazka;        
    }    
    
    public static int ConvertToInt(string prevod) //convert string to int
    {
        int prevodInt;
        bool uspesnyPrevod = int.TryParse(prevod, out prevodInt);
        if (uspesnyPrevod)
        {
            return (prevodInt);
        }
        else
        {
            return (0);
        }
    }

    public static bool ConvertToBool(string prevod) //simple string to boolean converter
    {
        if (prevod == "1")
        {
            return (true);
        }
        else
        {
            return (false);
        }
    }
}
