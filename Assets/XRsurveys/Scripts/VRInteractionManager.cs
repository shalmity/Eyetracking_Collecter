using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Valve.VR;                                                                                                     //****************** if you are using SteamVR, uncomment this

public class VRInteractionManager : MonoBehaviour /*************** Deals with menu and world interactions - VR player ***************/
{

    private GameObject raycastedObject; //object which was hit by the raycast
    private GameObject oldRaycastedObject = null; //previous raycastedObject
    private GameObject newRaycastedObject = null; //object which was hit by the raycast (new)
    [SerializeField] private LayerMask layerMaskInteraction; //layer mask for the raycast (raycast is solved only within this layer
    private bool isNormal;    
    RaycastHit hit;
    private bool firstHover;
    private Color defaultColor;
    public bool useKeyboards;
    public Keyboard numKeyboard;
    public Keyboard textKeyboard;
    public Menu mainMenu;
    public GameObject player;
    public LineRenderer pointer;
    public Material focusMaterial;
    public Material normalMaterial;

    private void Start() // wait for proper scene load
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
        pointer.SetPosition(1, new Vector3(0, 0, 10000));
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, Mathf.Infinity, layerMask: layerMaskInteraction.value))
        {
            pointer.SetPosition(1, new Vector3(0, 0, hit.distance));
            pointer.material = focusMaterial;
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
            pointer.SetPosition(1, new Vector3(0, 0, 10000));
        }
        if((Input.GetKeyDown(KeyCode.Escape)) || (SteamVR_Actions._default.GrabGrip.GetLastStateDown(SteamVR_Input_Sources.RightHand))) 
        {
            if (Menu.escEnabled)
            {
                MenuStart();
            }

        }
    }
    public void MenuStart()
    {
        AimMenuNoFocus();
        mainMenu.ActivateMenu(gameObject.transform);
        newRaycastedObject = null;
        oldRaycastedObject = null;
    }

    void AimNormal() //no focus
    {
        pointer.material = normalMaterial;
        isNormal = true;
    }
    void AimButton()
    {
        isNormal = false;
        if(SteamVR_Actions._default.GrabPinch.GetLastStateDown(SteamVR_Input_Sources.RightHand)) //press the VR button - you can change it here
        {
            Button btn = raycastedObject.GetComponent<Button>();
            btn.onClick.Invoke();
        }
    }
    void AimInput()
    {
        isNormal = false;
        if(SteamVR_Actions._default.GrabPinch.GetLastStateDown(SteamVR_Input_Sources.RightHand))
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
        isNormal = false;
        if(SteamVR_Actions._default.GrabPinch.GetLastStateDown(SteamVR_Input_Sources.RightHand))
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
        isNormal = false;
        if(SteamVR_Actions._default.GrabPinch.GetLastStateDown(SteamVR_Input_Sources.RightHand))
        {
            string keyInput = raycastedObject.name;
            Keyboard keyboardScript = raycastedObject.transform.parent.parent.GetComponent<Keyboard>();
            keyboardScript.ButtHandle(keyInput);
        }
    }
    void AimToggle()
    {
        isNormal = false;
        if(SteamVR_Actions._default.GrabPinch.GetLastStateDown(SteamVR_Input_Sources.RightHand))
        {
            Toggle tgl = raycastedObject.GetComponent<Toggle>();
            tgl.isOn = !tgl.isOn;
        }
    }
    void AimDropDown()
    {
        isNormal = false;
        if(SteamVR_Actions._default.GrabPinch.GetLastStateDown(SteamVR_Input_Sources.RightHand))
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
    void TeleportToPin()
    {
        isNormal = false;
        if(SteamVR_Actions._default.GrabPinch.GetLastStateDown(SteamVR_Input_Sources.RightHand))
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

        if(SteamVR_Actions._default.GrabPinch.GetLastStateDown(SteamVR_Input_Sources.RightHand))
        {
            Toggle tgl = newRaycastedObject.GetComponent<Toggle>();
            tgl.isOn = !tgl.isOn;
        }
    }
    void AimMenuButton()
    {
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
        if(SteamVR_Actions._default.GrabPinch.GetLastStateDown(SteamVR_Input_Sources.RightHand))
        {
            btn.onClick.Invoke();
        }

    }
    void AimQuestionButton()
    {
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
        if(SteamVR_Actions._default.GrabPinch.GetLastStateDown(SteamVR_Input_Sources.RightHand))
        {
            btn.onClick.Invoke();
        }        
    }
}
