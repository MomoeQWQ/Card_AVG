using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 定义立绘位置的枚举
public enum PortraitPosition { Left, Right, HideAll }

// 这个类用来定义“每一句话”包含什么
[System.Serializable] // 必须加这个，Unity编辑器才能显示它
public class DialogueLine
{
    public string characterName; // 角色名字
    public Sprite portrait;      // 角色立绘（美术画的图）
    
    public PortraitPosition position; // 【新增 1】这句台词时，立绘出现在哪？
    public Sprite background; // 【新增 2】这句台词时，背景是否切换？（如果不填，就保持上一张背景）

    [TextArea(3, 5)] 
    public string sentence;      // 台词内容
}

// 这个就是一整段剧情（比如：第一关开场剧情）
[CreateAssetMenu(fileName = "New Dialogue", menuName = "Card Game/Dialogue Data")]
public class DialogueData : ScriptableObject
{
    public List<DialogueLine> dialogueLines; // 这一段剧情包含的所有句子
}