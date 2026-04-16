using UnityEngine;
using UnityEngine.UI;

public class PlayerMove_Look : MonoBehaviour /*************** Manages the look around movement ***************/
{
    public float mouseSensitivity = 1000f; //Nastaveni citlivosti mysi
    public Transform firstPersonPlayer;
    float rotaceX = 0f;
    public Image uiAim;
    public static bool isMouse = false;
    bool isLocked = true;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; //lock cursor
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftAlt)) //if left alt-key is pressed, you can use mouse cursor instead of crosshair (looking around is disabled)
        {
            isMouse = !isMouse;
            if (!(Cursor.lockState == CursorLockMode.Confined))
            {
                Cursor.lockState = CursorLockMode.Confined;
                uiAim.gameObject.SetActive(false);
                isLocked = false;
            }
        }
        if (!isMouse)
        {
            if (!isLocked) //enable the crosshair and normal look-around style
            {
                Cursor.lockState = CursorLockMode.Locked;
                uiAim.gameObject.SetActive(true);
                isLocked = true;
            }
            float mysX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
            float mysY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
            firstPersonPlayer.Rotate(Vector3.up * mysX); //horizontal view          
            rotaceX -= mysY;
            rotaceX = Mathf.Clamp(rotaceX, -90f, 90f); //Vertical view with up and down 90 degrees limitations
            transform.localRotation = Quaternion.Euler(rotaceX, 0f, 0f);
        }
    }
}
