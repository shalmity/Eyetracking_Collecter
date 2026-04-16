using UnityEngine;
using UnityEngine.UI;

public class Keyboard : MonoBehaviour /*************** Manages the virtual keyboard ***************/
{
    public Text toSubmit;
    public InputField inputTarget;
    public void ButtHandle(string inputText) //handles special keyboard buttons
    {
        if (inputText == "Backspace")
        {
            toSubmit.text = toSubmit.text.Substring(0, toSubmit.text.Length - 1);
        }
        else if (inputText == "Space")
        {
            toSubmit.text += " ";
        }
        else if (inputText == "Mail")
        {
            toSubmit.text += "@";
        }
        else if (inputText == "Carka")
        {
            toSubmit.text += ",";
        }
        else if (inputText == "Tecka")
        {
            toSubmit.text += ".";
        }
        else if (inputText == "Slash")
        {
            toSubmit.text += "/";
        }
        else if (inputText == "Lom1")
        {
            toSubmit.text += ")";
        }
        else if (inputText == "Lom2")
        {
            toSubmit.text += "(";
        }
        else
        {
            toSubmit.text += inputText;
        }
    }
    public void SetDestination(InputField destination) //obtain the invoked inputField
    {
        inputTarget = destination;
    }
    public void SubmitValue() //submit values from keyboard into the inputField
    {
        if (inputTarget != null)
        {
            inputTarget.text = toSubmit.text;
            inputTarget.onEndEdit.Invoke(toSubmit.text);
            toSubmit.text = "";
            inputTarget = null;
            gameObject.SetActive(false);
        }
    }
    public void CloseKeyboard() //deactivate the keyboard
    {
        toSubmit.text = "";
        inputTarget = null;
        gameObject.SetActive(false);
    }
    public void ActivateKeyboard(bool isText) //activate the keyboard on inputField position
    {
        gameObject.transform.position = inputTarget.gameObject.GetComponentInParent<KeyboardPlaceholder>().keyboardPlaceholder.position;
        gameObject.transform.rotation = inputTarget.gameObject.transform.rotation;
        gameObject.SetActive(true);
        if (isText) //if the inputField already contains text, same text will be prefilled into the keyboard
        {
            toSubmit.text = inputTarget.text;
        }
    }
}

