using UnityEngine;
using UnityEngine.UI;

public class Input_SaveText : MonoBehaviour /*************** Store the input text to answer ***************/
{
    public InputField input;

    public void IFSave() 
    {
        StoreAnswer script = GetComponentInParent<StoreAnswer>();
        script.saveAnswer(input.text);
        PlayerMove_Movement.canMove = true; //enable movement (PC player)
    }
}
