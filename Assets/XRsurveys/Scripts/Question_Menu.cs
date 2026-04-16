using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Question_Menu : MonoBehaviour /*************** Question menu button -> Determine, which interaction manager is in use - (VR/non VR) and open menu***************/
{
    InteractionManager im;
    VRInteractionManager vrim;
    bool VRinUse = false;

    private void Start() //determine if PC mode is used
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player.GetComponentInChildren<InteractionManager>() != null)
        {
            im = player.GetComponentInChildren<InteractionManager>();
        }
        else
        {
            vrim = player.GetComponentInChildren<VRInteractionManager>();
            VRinUse = true;
        }
    }
    public void OpenMenu()
    {
        if (VRinUse)
        {
            vrim.MenuStart();
        }
        else
        {
            im.MenuStart();
        }
    }
}
