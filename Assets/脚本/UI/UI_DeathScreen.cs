using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_DeathScreen : MonoBehaviour
{
    public void GoToCampBTM()
    {
        GameManager.instance.ChangeScene("Level_0", Respawntype.NonSpecific);
    }

    public void GoToCheckpointBTM()
    {
        GameManager.instance.RestartScene();
    }

    public void GoToMainMenuBTM()
    {
        GameManager.instance.ChangeScene("MainMenu", Respawntype.NonSpecific);
    }
}
