using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class InteractionManager : MonoBehaviour /*************** Deals with menu and world interactions - PC player ***************/
{
    private GameObject raycastedObject; //object which was hit by the raycast
    private GameObject oldRaycastedObject = null; //previous raycastedObject
    private GameObject newRaycastedObject = null; //object which was hit by the raycast (new)
    [SerializeField] private int rayLength = 100; //length of the ray
    [SerializeField] private LayerMask layerMaskInteraction; //layer mask for the raycast (raycast is solved only within this layer
    public Image uiAim; //image for the crosshair
    private bool isNormal;
    private bool firstHover;
    private Color defaultColor;
    public bool useKeyboards;
    public Keyboard numKeyboard;
    public Keyboard textKeyboard;
    public Menu mainMenu;
    public GameObject player;

    private void Start()    // wait for proper scene load
    {
        firstHover = true;
        StartCoroutine(LateStart(0.5f));
    }

    IEnumerator LateStart(float sec)
    {
        yield return new WaitForSeconds(sec);
        MenuStart();
    }

    void Update() //deal with raycast and identify hitted objects
    {
        if (!PlayerMove_Look.isMouse)
        {
            RaycastHit hit;
            Vector3 rayDirection = transform.TransformDirection(Vector3.forward);
            if (Physics.Raycast(transform.position, rayDirection, out hit, rayLength, layerMask: layerMaskInteraction.value)) //raycast interaction only for specific layer
            {
                if (!mainMenu.openedMenu) //only if menu isn´t opened
                {
                    if (hit.collider.CompareTag("Interactable"))
                    {
                        raycastedObject = hit.collider.gameObject;
                        TeleportToPin();
                    }
                    if (hit.collider.CompareTag("InputField"))
                    {
                        raycastedObject = hit.collider.gameObject;
                        AimInput();
                    }
                    if (hit.collider.CompareTag("InputFieldText"))
                    {
                        raycastedObject = hit.collider.gameObject;
                        AimInputText();
                    }
                    if (hit.collider.CompareTag("Toggle"))
                    {
                        raycastedObject = hit.collider.gameObject;
                        AimToggle();
                    }                   
                    if (hit.collider.CompareTag("Button"))
                    {
                        raycastedObject = hit.collider.gameObject;
                        AimButton();
                    }
                    if (hit.collider.CompareTag("Keyboard"))
                    {
                        raycastedObject = hit.collider.gameObject;
                        AimKeyboard();
                    }

                }
                if (mainMenu.openedMenu) //menu interactions
                {
                    if (hit.collider.CompareTag("MenuButton"))
                    {
                        newRaycastedObject = hit.collider.gameObject;
                        if (oldRaycastedObject == null)
                        {
                            oldRaycastedObject = newRaycastedObject;
                        }
                        AimMenuButton();
                    }
                    if (hit.collider.CompareTag("QuestionButton"))
                    {
                        newRaycastedObject = hit.collider.gameObject;
                        if (oldRaycastedObject == null)
                        {
                            oldRaycastedObject = newRaycastedObject;
                        }
                        AimQuestionButton();
                    }
                    if (hit.collider.CompareTag("Toggle"))
                    {
                        newRaycastedObject = hit.collider.gameObject;
                        if (oldRaycastedObject == null)
                        {
                            oldRaycastedObject = newRaycastedObject;
                        }
                        AimMenuToggle();
                    }
                }
            }
            else //nothing important is hitted
            {
                if (!isNormal)
                {
                    AimNormal();
                    if (mainMenu.openedMenu)
                    {
                        AimMenuNoFocus();
                    }
                }
            }
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (Menu.escEnabled)
                {
                    MenuStart();
                }
            }
        }
    }
    public void MenuStart() //open menu
    {
        AimMenuNoFocus();
        mainMenu.ActivateMenu(gameObject.transform);
        newRaycastedObject = null;
        oldRaycastedObject = null;
    }

    void AimNormal() //no focus
    {
        uiAim.color = Color.white;
        isNormal = true;
    }

    void AimButton()
    {
        uiAim.color = Color.red;
        isNormal = false;
        if (Input.GetKeyDown("e") || (Input.GetMouseButtonDown(0)))
        {
            Button btn = raycastedObject.GetComponent<Button>();    //identify object
            btn.onClick.Invoke();                                   //run given onClick function
        }
    }
    void AimInput()
    {
        uiAim.color = Color.red;
        isNormal = false;
        if (Input.GetKeyDown("e") || (Input.GetMouseButtonDown(0)))
        {
            InputField input = raycastedObject.GetComponent<InputField>();
            if (useKeyboards)
            {
                numKeyboard.SetDestination(input);
                numKeyboard.ActivateKeyboard(false);
            }
            else
            {
                input.ActivateInputField();
                PlayerMove_Movement.canMove = false;
            }
        }
    }
    void AimInputText()
    {
        uiAim.color = Color.red;
        isNormal = false;
        if (Input.GetKeyDown("e") || (Input.GetMouseButtonDown(0)))
        {
            InputField input = raycastedObject.GetComponent<InputField>();
            if (useKeyboards)
            {
                textKeyboard.SetDestination(input);
                textKeyboard.ActivateKeyboard(true);
            }
            else
            {

                input.ActivateInputField();
                PlayerMove_Movement.canMove = false;
            }
        }
    }
    void AimKeyboard()
    {
        uiAim.color = Color.red;
        isNormal = false;
        if (Input.GetKeyDown("e") || (Input.GetMouseButtonDown(0)))
        {
            string keyInput = raycastedObject.name;
            Keyboard keyboardScript = raycastedObject.transform.parent.parent.GetComponent<Keyboard>();
            keyboardScript.ButtHandle(keyInput);
        }
    }
    void AimToggle()
    {
        uiAim.color = Color.red;
        isNormal = false;
        if (Input.GetKeyDown("e") || (Input.GetMouseButtonDown(0)))
        {
            Toggle tgl = raycastedObject.GetComponent<Toggle>();
            tgl.isOn = !tgl.isOn;
        }
    }
    void AimDropDown()
    {
        uiAim.color = Color.red;
        isNormal = false;
        if (Input.GetKeyDown("e") || (Input.GetMouseButtonDown(0)))
        {
            Dropdown drop = raycastedObject.GetComponent<Dropdown>();
            drop.Show();
        }
    }
    void AimMenuNoFocus()
    {
        firstHover = true;
        if (newRaycastedObject != null)
        {
            if (newRaycastedObject.GetComponent<Toggle>() != null)
            {
                Toggle btn = newRaycastedObject.GetComponent<Toggle>();
                if (!btn.isOn)
                {
                    btn.image.color = Color.clear;
                }
            }
            if (newRaycastedObject.GetComponent<Button>() != null)
            {
                Button btn = newRaycastedObject.GetComponent<Button>();
                if (newRaycastedObject.CompareTag("QuestionButton"))
                {
                    btn.image.color = defaultColor;
                    btn.gameObject.transform.localScale = new Vector3(1, 1, 1);
                }
                else
                {
                    btn.image.color = Color.clear;
                }
            }
        }
    }
    void TeleportToPin() //teleport player to question position by clicking on it´s pin
    {
        uiAim.color = Color.red;
        isNormal = false;
        if (Input.GetKeyDown("e") || (Input.GetMouseButtonDown(0))) //change here if you want to change the main interaction key
        {
            Transform teleportLocation = raycastedObject.transform.parent.parent.GetComponentInChildren<Question_Teleport>().teleport;
            if (player != null)
            {
                if (player.GetComponent<CharacterController>() != null)
                {
                    CharacterController control = player.GetComponent<CharacterController>();
                    control.enabled = false;
                    player.transform.position = teleportLocation.position;
                    player.transform.rotation = teleportLocation.rotation;
                    control.enabled = true;
                }
                else
                {
                    player.transform.position = teleportLocation.position;
                    player.transform.rotation = teleportLocation.rotation;
                }
            }
        }
    }
    void AimMenuToggle()
    {
        uiAim.color = Color.red;
        isNormal = false;
        Toggle btn = newRaycastedObject.GetComponent<Toggle>();
        if (!btn.isOn)
        {
            if ((oldRaycastedObject == null) || (oldRaycastedObject.GetComponent<Toggle>() == null))
            {
                oldRaycastedObject = newRaycastedObject;
                btn.image.color = btn.colors.highlightedColor;
            }
            if ((newRaycastedObject.GetInstanceID() == oldRaycastedObject.GetInstanceID()) && (firstHover))
            {
                btn.image.color = btn.colors.highlightedColor;
                firstHover = false;
            }
        }
        if ((newRaycastedObject.GetInstanceID() != oldRaycastedObject.GetInstanceID()))
        {
            if (oldRaycastedObject.CompareTag("QuestionButton"))
            {
                Button oldQBtn = oldRaycastedObject.GetComponent<Button>();
                oldQBtn.image.color = defaultColor;
                oldQBtn.gameObject.transform.localScale = new Vector3(1, 1, 1);
            }
            else if (oldRaycastedObject.GetComponent<Toggle>() != null)
            {
                Toggle oldBtn = oldRaycastedObject.GetComponent<Toggle>();
                if (!oldBtn.isOn)
                {
                    oldBtn.image.color = Color.clear;
                }
                if (!btn.isOn)
                {
                    btn.image.color = btn.colors.highlightedColor;
                }
            }
        }
        oldRaycastedObject = newRaycastedObject;
        if (Input.GetKeyDown("e") || (Input.GetMouseButtonDown(0)))
        {
            Toggle tgl = newRaycastedObject.GetComponent<Toggle>();
            tgl.isOn = !tgl.isOn;
        }
    }
    void AimMenuButton()
    {
        uiAim.color = Color.red;
        isNormal = false;
        Button btn = newRaycastedObject.GetComponent<Button>();
        if ((oldRaycastedObject == null) || (oldRaycastedObject.GetComponent<Button>() == null))
        {
            oldRaycastedObject = newRaycastedObject;
            btn.image.color = btn.colors.highlightedColor;
        }
        if ((newRaycastedObject.GetInstanceID() != oldRaycastedObject.GetInstanceID()) && (oldRaycastedObject.CompareTag("Button")))
        {
            Button oldBtn = oldRaycastedObject.GetComponent<Button>();
            oldBtn.image.color = Color.clear;
            btn.image.color = btn.colors.highlightedColor;
        }
        if ((newRaycastedObject.GetInstanceID() == oldRaycastedObject.GetInstanceID()) && (firstHover))
        {
            btn.image.color = btn.colors.highlightedColor;
            firstHover = false;
        }
        oldRaycastedObject = newRaycastedObject;
        if (Input.GetKeyDown("e") || (Input.GetMouseButtonDown(0)))
        {
            btn.onClick.Invoke();
        }
    }
    void AimQuestionButton()
    {
        uiAim.color = Color.red;
        isNormal = false;
        Button btn = newRaycastedObject.GetComponent<Button>();
        if (((oldRaycastedObject == null) || (oldRaycastedObject.GetComponent<Button>() == null)) || (((newRaycastedObject.GetInstanceID() == oldRaycastedObject.GetInstanceID()) && (firstHover))))
        {
            oldRaycastedObject = newRaycastedObject;
            defaultColor = btn.image.color;
            btn.image.color = btn.image.color * 1.5f;
            btn.gameObject.transform.localScale = new Vector3(1.2f, 1.2f, 1);
            firstHover = false;
        }
        else if ((newRaycastedObject.GetInstanceID() != oldRaycastedObject.GetInstanceID()) && (oldRaycastedObject.CompareTag("QuestionButton")))
        {
            Button oldBtn = oldRaycastedObject.GetComponent<Button>();
            oldBtn.image.color = defaultColor;
            oldBtn.gameObject.transform.localScale = new Vector3(1, 1, 1);
            defaultColor = btn.image.color;
            btn.image.color = btn.image.color * 1.5f;
            firstHover = false;
            btn.gameObject.transform.localScale = new Vector3(1.2f, 1.2f, 1);
        }
        oldRaycastedObject = newRaycastedObject;
        if (Input.GetKeyDown("e") || (Input.GetMouseButtonDown(0)))
        {
            btn.onClick.Invoke();
        }
    }
}
