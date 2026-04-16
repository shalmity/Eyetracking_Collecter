using UnityEngine;

public class Menu_QuestionTeleport : MonoBehaviour /*************** handles the teleporting from (via question tiles) menu ***************/
{
    public Transform teleportLocation;
    public Menu menu;
    private GameObject player;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }
    public void TeleportToLocation()
    {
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
            menu.closeMenu();
        }
    }
}
