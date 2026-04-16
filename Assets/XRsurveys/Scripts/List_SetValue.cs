using UnityEngine;
using UnityEngine.UI;

public class List_SetValue : MonoBehaviour /*************** List - type question -> handles the text for the main button ***************/
{
    public Text subText;
    public void DDSetText()
    {
        Button mainButton = gameObject.transform.parent.parent.GetComponent<Button>(); //set the text of the main button to the corresponding value
        StoreAnswer save = mainButton.GetComponentInParent<StoreAnswer>();
        Text mainText = mainButton.GetComponentInChildren<Text>();
        List_Visibility script = mainButton.GetComponent<List_Visibility>();
        mainText.text = subText.text;
        script.showHide(); //deactivate the sub-buttons
        save.saveAnswer(mainText.text);
    }
}
