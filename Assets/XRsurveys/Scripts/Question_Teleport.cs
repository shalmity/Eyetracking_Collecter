using UnityEngine;
using UnityEngine.UI;

public class Question_Teleport : MonoBehaviour   /*************** handles the teleporting from (next/prev button) questions ***************/
{
    public Transform teleport;
    public GameObject mainParent;
    public GameObject teleportNext;
    public GameObject teleportPrev;
    int siblingIndex;
    int siblingsCount;
    private GameObject player;

    private void Start()
    {
        siblingIndex = mainParent.transform.GetSiblingIndex();
        siblingsCount = mainParent.transform.parent.childCount;
        player = GameObject.FindGameObjectWithTag("Player");
        checkTeleports();
        LayoutRebuilder.ForceRebuildLayoutImmediate(teleportNext.transform.parent.GetComponent<RectTransform>()); // layout refresh
    }
    public void teleportToNextQuestion() //teleport the player to the next question
    {
        if (siblingIndex + 1 != siblingsCount)            
        {
            Transform nextTeleport = mainParent.transform.parent.GetChild(siblingIndex + 1).GetComponentInChildren<Question_Teleport>().teleport;
            if (player != null)
            {
                if (player.GetComponent<CharacterController>() != null)
                {
                    CharacterController control = player.GetComponent<CharacterController>();
                    control.enabled = false;
                    player.transform.position = nextTeleport.position;
                    player.transform.rotation = nextTeleport.rotation;
                    control.enabled = true;
                }
                else
                {
                    player.transform.position = nextTeleport.position;
                    player.transform.rotation = nextTeleport.rotation;
                }
            }
        }
    }

    public void teleportToPrevQuestion()
    {
        if (siblingIndex != 0)
        {
            Transform prevTeleport = mainParent.transform.parent.GetChild(siblingIndex - 1).GetComponentInChildren<Question_Teleport>().teleport;
            if (player != null)
            {
                if (player.GetComponent<CharacterController>() != null)
                {
                    CharacterController control = player.GetComponent<CharacterController>();
                    control.enabled = false;
                    player.transform.position = prevTeleport.position;
                    player.transform.rotation = prevTeleport.rotation;
                    control.enabled = true;
                }
                else
                {
                    player.transform.position = prevTeleport.position;
                    player.transform.rotation = prevTeleport.rotation;
                }
            }
        }
    }

    private void checkTeleports() //check if the question is the first/last => disable the corresponding buttons for next/prev teleports
    {
        if (siblingIndex + 1 == siblingsCount)
        {
            teleportNext.SetActive(false);
        }
        else if (siblingIndex == 0)
        {
            teleportPrev.SetActive(false);
        }
        else
        {
            teleportNext.SetActive(true);
            teleportPrev.SetActive(true);
        }
    }
}
