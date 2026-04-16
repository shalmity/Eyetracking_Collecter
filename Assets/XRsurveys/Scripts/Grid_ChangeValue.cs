using UnityEngine;
using UnityEngine.UI;

public class Grid_ChangeValue : MonoBehaviour /*************** Change the value in grid-type questions ***************/
{
    public Toggle toggle;
    public Text radekText;
    public Text sloupecText;
    public void ChangeValue() //change value of the item and call the function for storing the answer
    {
        Grid_HandleAnswers script = gameObject.transform.parent.parent.GetComponent<Grid_HandleAnswers>();
        script.HandleAnswers();
    }
}
