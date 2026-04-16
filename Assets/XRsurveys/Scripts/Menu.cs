using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class Menu : MonoBehaviour /*************** Manages the menu ***************/
{
    public Vector3 diffPos = new Vector3(0f, 0f, 1.0f);
    public GameObject menu;
    public GameObject qTileMenu;
    public GameObject qTile;
    public bool openedMenu = false;
    public bool qTileGenerated = false;
    public Color answeredColor;
    public Color unansweredColor;
    public bool filterUnanswered = false;
    public Text filterAll;
    public Text filterIncomplete;
    public static bool escEnabled = true;
    public int numOfQTilesPerPage; //there you can change number of tiles per page
    public Button butPageNext;
    public Button butPagePrev;
    public Text pageCounter;
    public GameObject clona;
    GameObject questions;
    Canvas[] canvases;
    BoxCollider[] colliders;
    BoxCollider[] menuColliders;
    GameObject[] qTiles;
    Button[] qTileButt;
    List<Button> allQtiles;
    List<Button> unans;
    private int completed = 0;
    private int incompleted = 0;
    int actualQTilesPage = 0;
    int pageNum;
    private void Awake()
    {
        questions = GameObject.FindGameObjectWithTag("Survey"); //all questions
        if (questions!=null)
        {
            canvases = questions.GetComponentsInChildren<Canvas>();
            colliders = questions.GetComponentsInChildren<BoxCollider>();
        }        
        menuColliders = menu.GetComponentsInChildren<BoxCollider>();
    }

    public void ActivateMenu(Transform playerPos) //activate menu on player position
    {
        openedMenu = !openedMenu;
        MapQuestions();
        FilterQs(filterUnanswered);
        CheckSelectablesState();
        Transform menuPos = gameObject.transform;
        menuPos.position = playerPos.TransformPoint(diffPos);
        Vector3 playerP = playerPos.rotation.eulerAngles;
        menuPos.rotation = Quaternion.Euler(playerP.x, playerP.y, 0);
        clona.transform.rotation = Quaternion.identity;
        gameObject.SetActive(openedMenu);
        if (canvases!=null)
        {
            foreach (var canvas in canvases) //disable all question canvases and colliders -> questin will dissapear and player can focus only on menu
            {
                canvas.enabled = !openedMenu;
            }
        }        
        if (colliders!=null)
        {
            foreach (var collider in colliders)
            {
                collider.enabled = !openedMenu;
            }
        }        
    }

    public void closeMenu() //disable menu and enable all canvases and colliders back to normal state
    {
        gameObject.SetActive(false);
        openedMenu = false;
        if (canvases != null)
        {
            foreach (var canvas in canvases)
            {
                canvas.enabled = true;
            }
        }        
        if (colliders != null)
        {
            foreach (var collider in colliders)
            {
                collider.enabled = true;
            }
        }        
    }

    public void SelectButton(Toggle btn)
    {
        if (btn.isOn)
        {

            btn.image.color = btn.colors.selectedColor;
        }
        else
        {
            btn.image.color = Color.clear;
        }
    }
    public void MapQuestions() //map and instantiate question-tiles to question tab according to questions in scene
    {
        qTiles = GameObject.FindGameObjectsWithTag("Answer").OrderBy(tile => tile.GetComponentInChildren<StoreAnswer>().questionIndex).ToArray();
        if (!qTileGenerated)
        {
            foreach (GameObject a in qTiles)
            {
                StoreAnswer answer = a.GetComponent<StoreAnswer>();
                bool mandatory = answer.mandatoryQuestion;
                bool answered = answer.answered;
                int index = answer.questionIndex;
                GameObject tile = Instantiate(qTile) as GameObject;
                tile.transform.SetParent(qTileMenu.transform, false);
                Menu_QuestionTeleport tileScript = tile.GetComponent<Menu_QuestionTeleport>();
                tileScript.teleportLocation = a.transform.parent.GetComponent<Question_Teleport>().teleport;
                tileScript.menu = this;
                if (mandatory) //if question is mandatory, there will be * char next to the question number
                {
                    tile.GetComponentInChildren<Text>().text = ((index + 1).ToString()) + " *";
                }
                else
                {
                    tile.GetComponentInChildren<Text>().text = (index + 1).ToString();
                }
                CheckQTiles(tile.GetComponentInChildren<Button>(), mandatory, answered);
            }
            qTileButt = qTileMenu.GetComponentsInChildren<Button>();
            allQtiles = new List<Button>(qTileButt);
            qTileGenerated = true; //tiles will generate only once per run
        }
        else //check survey questions and existing question-tiles
        {
            for (int i = 0; i < qTiles.Length; i++)
            {
                StoreAnswer answer = qTiles[i].GetComponent<StoreAnswer>();
                bool mandatory = answer.mandatoryQuestion;
                bool answered = answer.answered;
                CheckQTiles(qTileButt[i], mandatory, answered);
            }
        }
        ShowNumbers();
        CheckSize(allQtiles);
    }

    public void CheckSize(List<Button> qTilesList) //check the questions count for page-making -> you can change the count of tiles per page with  "numOfQTilesPerPage" public variable
    {
        pageNum = qTilesList.Count / numOfQTilesPerPage;
        int zbytek = qTilesList.Count % numOfQTilesPerPage;
        if (zbytek > 0)
        {
            pageNum += 1;
        }
        if (qTilesList.Count > numOfQTilesPerPage) //if there are more tiles than page limit => paging is needed
        {
            for (int i = 0; i < qTilesList.Count; i++)
            {
                qTilesList[i].gameObject.SetActive(false);
            }
            if (((numOfQTilesPerPage * actualQTilesPage) + numOfQTilesPerPage) > qTilesList.Count)
            {
                for (int i = (actualQTilesPage * numOfQTilesPerPage); i < qTilesList.Count; i++)
                {
                    qTilesList[i].gameObject.SetActive(true);
                }
            }
            else
            {
                for (int i = (actualQTilesPage * numOfQTilesPerPage); i < ((numOfQTilesPerPage * actualQTilesPage) + numOfQTilesPerPage); i++)
                {
                    qTilesList[i].gameObject.SetActive(true);
                }
            }
        }
        CheckQTilePages();
        SetPageCount();
    }

    private void SetPageCount() //show the page count
    {
        pageCounter.text = (actualQTilesPage + 1) + " (" + pageNum + ")";
    }

    private void CheckQTilePages() //enable or disable prev and next functions for paging
    {
        if (actualQTilesPage >= pageNum - 1)
        {
            butPageNext.gameObject.SetActive(false);
        }
        else
        {
            butPageNext.gameObject.SetActive(true);
        }
        if (actualQTilesPage <= 0)
        {
            butPagePrev.gameObject.SetActive(false);
        }
        else
        {
            butPagePrev.gameObject.SetActive(true);
        }
    }

    public void PageRight()
    {
        actualQTilesPage++;
        if (filterUnanswered)
        {
            CheckSize(unans);
        }
        else
        {
            CheckSize(allQtiles);
        }
    }

    public void PageLeft()
    {
        actualQTilesPage--;
        if (filterUnanswered)
        {
            CheckSize(unans);
        }
        else
        {
            CheckSize(allQtiles);
        }
    }

    public void CheckQTiles(Button tile, bool mandatory, bool answered) //set the correct color to each tile
    {
        if (answered)
        {
            tile.image.color = answeredColor;
            completed++;
        }
        else
        {
            tile.image.color = unansweredColor;
            incompleted++;
        }
    }
    public void SetFilter(Toggle setFilter) // set filter - unanswered questions
    {
        FilterQs(setFilter.isOn);
    }

    public void FilterQs(bool filterOn) //filter - unanswered questions
    {
        filterUnanswered = filterOn;
        if (filterUnanswered)
        {
            actualQTilesPage = 0;
            unans = new List<Button>();
            foreach (var tile in qTileButt)
            {
                if (tile.image.color == answeredColor)
                {
                    tile.gameObject.SetActive(false);
                }
                else
                {
                    tile.gameObject.SetActive(true);
                    unans.Add(tile);
                }
            }
            CheckSize(unans);
        }
        else
        {
            foreach (var tile in qTileButt)
            {
                tile.gameObject.SetActive(true);
            }
            CheckSize(allQtiles);
        }
    }

    public void CheckSelectablesState()
    {
        Toggle[] selectables = gameObject.GetComponentsInChildren<Toggle>(true);
        foreach (var selectable in selectables) //set proper color if selected
        {
            if (selectable.isOn)
            {
                selectable.image.color = selectable.colors.selectedColor;
            }
        }
    }

    private void ShowNumbers() //deal with filter numbers
    {

        filterAll.text = "(" + (completed + incompleted).ToString() + ")";
        filterIncomplete.text = "(" + incompleted.ToString() + ")";
        completed = 0;
        incompleted = 0;
    }
    public void EnableMenuColliders(bool colliderEnabled)
    {
        foreach (var col in menuColliders)
        {
            col.enabled = colliderEnabled;
            SetEsc(colliderEnabled);
        }
    }

    public void QuitApp()
    {
        Application.Quit();
        Debug.Log("Application quit");
    }

    public void SetEsc(bool enabled)
    {
        escEnabled = enabled;
    }

}
