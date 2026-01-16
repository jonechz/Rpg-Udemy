using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_QuestSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI questName;
    [SerializeField] private Image[] rewardQuickPreviwSlots;

    public  QuestDataSO questInSlot {  get; private set; }
    private UI_QuestPreview questPreview;

    public void SetupQuestSlot(QuestDataSO quesrDataSO)
    {
        questPreview = transform.root.GetComponentInChildren<UI_Quest>().GetQuestPreview();

        questInSlot = quesrDataSO;

        questName.text = quesrDataSO.questName;

        foreach(var previwIcon in rewardQuickPreviwSlots)
        {
            previwIcon.gameObject.SetActive(false);
        }

        for(int i=0;i<questInSlot.rewardItems.Length;i++)
        {
            if (quesrDataSO.rewardItems[i] == null || quesrDataSO.rewardItems[i].itemData == null) continue;

            Image slot = rewardQuickPreviwSlots[i];

            slot.gameObject.SetActive(true);
            slot.sprite = quesrDataSO.rewardItems[i].itemData.itemIcon;
            slot.GetComponentInChildren<TextMeshProUGUI>().text = quesrDataSO.rewardItems[i].stackSize.ToString();
        }
    }

    public void UpdateQuestPreviw()
    {
        questPreview.SetupQuestPreviw(questInSlot);
    }
}
