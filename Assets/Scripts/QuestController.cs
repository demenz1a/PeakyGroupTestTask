using UnityEngine;
using System.Linq;

public class QuestController : MonoBehaviour
{
    [SerializeField] private QuestList questList;
    [SerializeField] private QuestView questView;

    void Start()
    {
        // инициализация квестов, состояния ScriptableObject сохраняются между сессиями, поэтому нужно сбросить их при старте
        foreach (var quest in questList.Quests)
        {
            quest.IsAccepted = false;
            quest.IsCompleted = false;
        }

        // вызов обновления UI из questView
        questView.UpdateView(questList);
    }

    // метод принятия квеста. Вызывается из QuestItem/Button если !quest.IsAccepted и !quest.IsCompleted
    public void AcceptQuest(Quest quest)
    {
        int activeQuests = questList.Quests.Count(q => q.IsAccepted && !q.IsCompleted);

        if (activeQuests >= questList.MaxActiveQuests)
        {
            Debug.Log("Достигнут лимит активных квестов");
            return;
        }

        quest.IsAccepted = true;

        questView.UpdateView(questList);
    }

    // метод принятия квеста. Вызывается из QuestItem/Button если quest.IsAccepted 
    public void CompleteQuest(Quest quest)
    {
        if (!quest.IsAccepted)
        {
            Debug.Log("Квест не принят");
            return;
        }

        quest.IsCompleted = true;

        questView.UpdateView(questList);
    }
}