using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    // 这里放你第一关的数据文件
    public LevelData level1; 
    
    // 引用场景里的对话管理器
    public DialogueManager dialogueManager;

    void Start()
    {
        // 游戏启动瞬间，命令对话管理器开始播放第一关的战前剧情
        if (level1 != null && dialogueManager != null)
        {
            dialogueManager.StartDialogue(level1.introDialogue, level1, true);
        }
    }
}