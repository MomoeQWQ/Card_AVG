using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 这一行魔法代码让你能在Unity右键菜单里直接创建卡牌数据！
[CreateAssetMenu(fileName = "New Card", menuName = "Card Game/Card Data")]
public class CardData : ScriptableObject
{
    public string cardName;      // 卡牌名称
    [TextArea] 
    public string description;   // 卡牌描述（TextArea能让输入框变大）
    public int cost;             // 费用
    
    [Header("效果数值")]
    public int damage;           // 造成的伤害
    public int block;            // 增加的护盾
    public int heal;             // 恢复的生命
}