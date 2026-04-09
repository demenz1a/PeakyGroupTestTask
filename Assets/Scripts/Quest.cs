using UnityEngine;

[CreateAssetMenu(menuName = "Quest System/Quest")]
public class Quest : ScriptableObject
{
    // название, описание, иконка квеста
    public string Name;
    public string Description;
    public Sprite Icon;

    // состояния квеста
    public bool IsAccepted;
    public bool IsCompleted;
}