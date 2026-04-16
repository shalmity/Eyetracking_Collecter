using UnityEngine;

public class List_Visibility : MonoBehaviour /*************** List - type question -> hides the submenus (drop-down menu) ***************/
{
    public GameObject arrow;
    Vector3 rotace = new Vector3(0, 0, 180);
    public void showHide() //change the active state of the group of choices and rotate the arrow
    {
        Transform group = gameObject.transform.GetChild(2);
        group.gameObject.SetActive(!group.gameObject.activeSelf);
        arrow.transform.Rotate(rotace);
    }
}
