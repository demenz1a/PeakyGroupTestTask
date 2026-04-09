using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Quest System/Quest List")]
public class QuestList : ScriptableObject
{
    // список квестов
    public List<Quest> Quests = new List<Quest>();

    // макс кол-во активных квестов
    public int MaxActiveQuests = 3;
}