using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_ActiveQuestPreviw : MonoBehaviour
{
    private Player_QuestManager questManager;

    [SerializeField] private TextMeshProUGUI questNmae;
    [SerializeField] private TextMeshProUGUI description;
    [SerializeField] private TextMeshProUGUI progress;
    [SerializeField] private UI_QuestRewardSlot[] questRewardSlots;

    public void SetupQuestPreviw(QuestData questData)
    {
        questManager = Player.Instance.questManager;
        QuestDataSO questSO = questData.questDataSO;

        questNmae.text = questSO.name;
        description.text = questSO.description;

        progress.text = questSO.questGoal + " "+ questManager.GetQuestProgress(questData) + "/" + questSO.requiredAmount;

        foreach(var obj in questRewardSlots)
            obj.gameObject.SetActive(false);

        for(int i=0;i<questSO.rewardItems.Length; i++)
        {
            questRewardSlots[i].gameObject.SetActive(true);
            questRewardSlots[i].UpdateSlot(questSO.rewardItems[i]);
        }
    }
}
