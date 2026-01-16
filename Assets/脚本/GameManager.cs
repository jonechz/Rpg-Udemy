using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour,ISaveable
{
    public static GameManager instance;
    private Vector3 lastPlayerPosition;

    private string lastScenePlayed;
    private bool dataLoaded;

    private void Awake()
    {
        if(instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    //public void SetLastPlayerPosition(Vector3 position) => lastPlayerPosition = position;
    public void ContinuePlay()
    {
        ChangeScene(lastScenePlayed, Respawntype.NonSpecific);
    }
    public void RestartScene()
    {

        string  sceneName = SceneManager.GetActiveScene().name;
        ChangeScene(sceneName, Respawntype.NonSpecific);
    }
    public void ChangeScene(string sceneName, Respawntype respawntype)
    {
        SaveManager.instance.SaveGame();
        Time.timeScale = 1;
        StartCoroutine(ChangeSceneCo(sceneName, respawntype));
    }

    private IEnumerator ChangeSceneCo(string sceneName,Respawntype respawnType)
    {
        UI_FadeScreen fadeScreen = FindFadeScreenUI();
        fadeScreen.DoFadeOut();

        yield return fadeScreen.fadeEffectCo;

        SceneManager.LoadScene(sceneName);

        dataLoaded = false;
        yield return null;

        while(dataLoaded == false)
        {
            yield return null;
        }

        fadeScreen = FindFadeScreenUI();
        fadeScreen.DoFadeIn();

        Player player = Player.Instance;

        if (player == null) yield break;

        Vector3 position = GetNewPlayerPosition(respawnType);

        if(position != Vector3.zero)
            Player.Instance.TeleportPlayer(position);
    }

    private UI_FadeScreen FindFadeScreenUI()
    {
        if (UI.instance != null)
            return UI.instance.fadeScreenUI;
        else
            return FindFirstObjectByType<UI_FadeScreen>();
    }
    private Vector3 GetNewPlayerPosition(Respawntype type)
    {
        if(type == Respawntype.Portal)
        {
            Object_Portal portal = Object_Portal.instnace;

            Vector3 position = portal.GetPosition();

            portal.SetTrigger(false);
            portal.DisableIfNeeded();

            return position;
        }


        if(type == Respawntype.NonSpecific)
        {
            var data = SaveManager.instance.GetGameData();
            var checkpoints = FindObjectsByType<Object_Checkpoint>(FindObjectsSortMode.None);
            var unlockedcheckpoints = checkpoints
            .Where(cp => data.unlockedCheckpoints.TryGetValue(cp.GetCheckpointId(), out bool unlocked) && unlocked)
            .Select(cp => cp.GetPosition())
            .ToList();

            var enterWaypoints = FindObjectsByType<Object_Waypoint>(FindObjectsSortMode.None)
            .Where(wp => wp.GetWaypointType() == Respawntype.Enter)
            .Select(wp => wp.GetPositionAmdSetTriggerFalse())
            .ToList();

            var selectedPositions = unlockedcheckpoints.Concat(enterWaypoints).ToList();

            if(selectedPositions.Count == 0)
                return Vector3.zero;

            return selectedPositions.
                OrderBy(position => Vector3.Distance(position,lastPlayerPosition))
                .First();
        }

        return GetWaypointPosition(type);
    }

    private Vector3 GetWaypointPosition(Respawntype type)
    {
        var waypoints = FindObjectsByType<Object_Waypoint>(FindObjectsSortMode.None);

        foreach(var point in waypoints)
        {
            if(point.GetWaypointType() == type)
                return point.GetPositionAmdSetTriggerFalse();
        }

        return Vector3.zero;
    }

    public void LoadData(GameData data)
    {
        lastScenePlayed = data.lastScenePlayed;
        lastPlayerPosition = data.lastPayerPosition;
        if (string.IsNullOrEmpty(lastScenePlayed))
            lastScenePlayed = "Level_0";

        dataLoaded = true;
    }

    public void SaveData(ref GameData data)
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (currentScene == "MainMenu")
            return;

        data.lastPayerPosition = Player.Instance.transform.position;
        data.lastScenePlayed = currentScene;
        dataLoaded = false;
    }
}
