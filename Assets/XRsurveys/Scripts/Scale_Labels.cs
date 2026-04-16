using UnityEngine;
using UnityEngine.UI;

public class Scale_Labels : MonoBehaviour /*************** Scale - type question -> handles the text ***************/
{
    public Text leftText;
    public Text rightText;
    public void fillLabels(string left, string right)
    {
        leftText.text = left;
        rightText.text = right;
    }
}
