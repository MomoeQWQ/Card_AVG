using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Level", menuName = "Card Game/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("战斗前剧情")]
    public DialogueData introDialogue;

    [Header("本关Boss数据")]
    public string bossName;
    public int bossMaxHp;
    public Sprite bossSprite; // 美术画的Boss大图

    [Header("战斗后剧情")]
    public DialogueData winDialogue; // 赢了说啥
    public DialogueData loseDialogue; // 输了说啥 (可选)
}