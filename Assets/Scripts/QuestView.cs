using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestView : MonoBehaviour
{
    [SerializeField] private Transform questContainer;
    [SerializeField] private GameObject questItemPrefab;
    [SerializeField] private TMP_Text emptyText;

    [SerializeField] private GameObject activeHeader;
    [SerializeField] private GameObject availableHeader;

    // при инициализации скрываем  emptyText, он будет показан только если нет активных и доступных квестов
    private void Start()
    {
        emptyText.gameObject.SetActive(false);
    }

    // метод обновления UI
    public void UpdateView(QuestList questList)
    {
        foreach (Transform child in questContainer)
        {
            Destroy(child.gameObject);
        }

        var activeQuests = questList.Quests.FindAll(q => q.IsAccepted && !q.IsCompleted);
        var availableQuests = questList.Quests.FindAll(q => !q.IsAccepted);

        if (activeQuests.Count > 0)
        {
            Instantiate(activeHeader, questContainer);

            foreach (var quest in activeQuests)
            {
                CreateQuestItem(quest);
            }
        }

        if (availableQuests.Count > 0)
        {
            Instantiate(availableHeader, questContainer);

            foreach (var quest in availableQuests)
            {
                CreateQuestItem(quest);
            }
        }

        if (activeQuests.Count == 0 && availableQuests.Count == 0)
        {
            emptyText.gameObject.SetActive(true);
        }
    }

    // метод добавления квеста 
    void CreateQuestItem(Quest quest)
    {
        GameObject item = Instantiate(questItemPrefab, questContainer);

        var icon = item.transform.Find("Icon").GetComponent<Image>();
        var name = item.transform.Find("Name").GetComponent<TMP_Text>();
        var desc = item.transform.Find("Description").GetComponent<TMP_Text>();
        var status = item.transform.Find("Status").GetComponent<TMP_Text>();
        var button = item.transform.Find("Button").GetComponent<Button>();
        var buttontext = button.transform.Find("ButtonText").GetComponent<TMP_Text>();

        icon.sprite = quest.Icon;
        name.text = quest.Name;
        desc.text = quest.Description;
        button.onClick.AddListener(() =>
        {
            if (!quest.IsAccepted)
                FindObjectOfType<QuestController>().AcceptQuest(quest);
            else if (quest.IsAccepted && !quest.IsCompleted)
                FindObjectOfType<QuestController>().CompleteQuest(quest);
        });

        if (quest.IsAccepted)
        {
            buttontext.text = "Complete";
            status.text = "Accepted";
        }

        else
        {
            buttontext.text = "Accept";
            status.text = "Available";
        }
    }
}
