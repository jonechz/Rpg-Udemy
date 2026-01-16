using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_QuestManager : MonoBehaviour ,ISaveable
{
    public List<QuestData> activeQuests;
    public List<QuestData> completedQuests;

    private Entity_DropManager dropManager;
    private Inventory_Player inventory;

    [Header("QUEST DATABASE")]
    [SerializeField]private QuestDataBaseSO questDataBase;

    private void Awake()
    {
        dropManager = GetComponent<Entity_DropManager>();
        inventory = GetComponent<Inventory_Player>();

    }
    public void TryGiveRewardFrom(RewardType npcType)
    {
        List<QuestData> getRewardQuests = new List<QuestData>();

        foreach(var quest in activeQuests)
        {

            if(quest.questDataSO.questType == QuestType.Deliver)
            {
                var requiredItem = quest.questDataSO.itemToDeliver;
                var requiredAmount = quest.questDataSO.requiredAmount;

                if(inventory.HasItemAmount(requiredItem,requiredAmount))
                {
                    inventory.RemoveItemAmount(requiredItem, requiredAmount);
                    quest.AddQuestProgress(requiredAmount);
                }
            }

            if (quest.CanGetReward() && quest.questDataSO.rewardType == npcType)
                getRewardQuests.Add(quest);
        }

        foreach(var quest in getRewardQuests)
        {
            GiveQuestReward(quest.questDataSO);
            CompleteQuest(quest);
        }

    }

    public void GiveQuestReward(QuestDataSO questDataSO)
    {
        foreach(var item in questDataSO.rewardItems)
        {
            if (item == null || item.itemData == null) continue;

            for(int i=0;i<item.stackSize;i++)
            {
                dropManager.CreateItemDrop(item.itemData);
            }
        }
    }
    public void AddProgress(string questTargetId,int amount = 1)
    {
        List<QuestData> getRewardQuests = new List<QuestData>();

        foreach (var quest in activeQuests)
        {
            if (quest.questDataSO.quesrTargetId != questTargetId) continue;

            if(quest.CanGetReward() == false)
                quest.AddQuestProgress(amount);

            if(quest.questDataSO.rewardType == RewardType.None && quest.CanGetReward())
            {
                getRewardQuests.Add(quest);
            }
        }

        foreach(var quest in getRewardQuests)
        {
            GiveQuestReward(quest.questDataSO);
            CompleteQuest(quest);
        }
    }

    public int GetQuestProgress(QuestData questToChect)
    {
        QuestData quest = activeQuests.Find(q => q == questToChect);
        return quest != null ? quest.currentAmount : 0;
    }
    public void AcceptQuest(QuestDataSO questDataSO)
    {
        activeQuests.Add(new QuestData(questDataSO));
    }
    public void CompleteQuest(QuestData questData)
    {
        completedQuests.Add(questData);
        activeQuests.Remove(questData);
    }
    public bool QuestIsActive(QuestDataSO questToCheck)
    {
        if (questToCheck == null)
            return false;

        return activeQuests.Find(q => q.questDataSO == questToCheck) != null;
    }

    public void LoadData(GameData data)
    {
        activeQuests.Clear();

        foreach(var entry in data.activeQuests)
        {
            string questSaveId = entry.Key;
            int progress = entry.Value;

            QuestDataSO questDataSO = questDataBase.GetQuestById(questSaveId);

            if (questDataSO == null)
            {
                Debug.Log(questSaveId + "was not found in the database!");
                continue;
            }
            QuestData questToLoad = new QuestData(questDataSO);
            questToLoad.currentAmount = progress;

            activeQuests.Add(questToLoad);
        }
    }

    public void SaveData(ref GameData data)
    {
        data.activeQuests.Clear();

        foreach(var quest in activeQuests)
        {
            data.activeQuests.Add(quest.questDataSO.questSaveId, quest.currentAmount);
        }

        foreach(var quest in completedQuests)
        {
            data.completedQuests.Add(quest.questDataSO.questSaveId, true);
        }
    }
}
