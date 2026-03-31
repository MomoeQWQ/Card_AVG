using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class DialogueManager : MonoBehaviour
{
    [Header("UI 组件")]
    public GameObject dialoguePanel; // 整个对话面板
    public Image leftPortrait;       // 左侧立绘组件
    public Image rightPortrait;      // 右侧立绘组件
    public Image backgroundImg;      // 背景图组件
    public Text nameText;            // 名字文字
    public Text dialogueText;        // 台词文字

    [Header("视觉设置")]
    public Color activeColor = Color.white;         // 说话人的颜色
    public Color inactiveColor = new Color(0.5f, 0.5f, 0.5f); // 不说话人的颜色（灰色）

    [Header("打字机设置")]
    public float typingSpeed = 0.05f; // 每个字弹出的时间间隔

    private DialogueData currentDialogue;
    private int currentLineIndex = 0;
    private bool isTyping = false;
    private LevelData currentLevel; 

    // 引用你昨天的战斗管理器
    public BattleManager battleManager; 
    public GameObject battleUI; // 把昨天的HandArea、回合结束按钮等打包放进一个空物体里，拖到这里

    private bool isIntroDialogue = true; // 标志位：当前是战前还是战后剧情
    
    public void StartDialogue(DialogueData data, LevelData level, bool isIntro = true)
    {
        currentDialogue = data;
        currentLevel = level; // 在这里直接存下来！
        isIntroDialogue = isIntro;
        
        dialoguePanel.SetActive(true);
        currentLineIndex = 0;
        DisplayNextLine();
    }


    // 玩家点击屏幕时调用
    public void OnPanelClicked()
    {
        // 如果正在打字，点击就直接显示全句（跳过打字动画）
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueText.text = currentDialogue.dialogueLines[currentLineIndex].sentence;
            isTyping = false;
        }
        else
        {
            // 如果打完了，点击就进入下一句
            currentLineIndex++;
            DisplayNextLine();
        }
    }

    void DisplayNextLine()
    {
        if (currentLineIndex >= currentDialogue.dialogueLines.Count)
        {
            EndDialogue();
            return;
        }

        DialogueLine line = currentDialogue.dialogueLines[currentLineIndex];

        // 1. 处理背景切换 (如果不填就不变)
        if (line.background != null)
        {
            backgroundImg.sprite = line.background;
        }

        // 2. 处理文字
        nameText.text = line.characterName;

        // 3. 处理立绘逻辑 (左右切换 + 压暗效果)
        HandlePortraits(line);

        // 4. 打字机
        StopAllCoroutines();
        StartCoroutine(TypeSentence(line.sentence));
    }

    // 打字机协程（高级感来源！）
    IEnumerator TypeSentence(string sentence)
    {
        isTyping = true;
        dialogueText.text = ""; // 先清空文本

        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter; // 一个字一个字加
            yield return new WaitForSeconds(typingSpeed); // 等待零点几秒
        }

        isTyping = false;
    }

    // 在 EndDialogue 里做区分
    void EndDialogue()
    {
        dialoguePanel.SetActive(false);

        if (isIntroDialogue)
        {
            // 剧情结束，把记录好的关卡数据传给战斗管理器
            // 【修改这里】把 testLevel 改成 currentLevel
            if(currentLevel != null)
            {
                battleManager.StartBattle(currentLevel); 
            }
            else
            {
                Debug.LogError("DialogueManager 找不到关卡数据！请检查 currentLevel 是否赋值。");
            }
        }
        else
        {
            Debug.Log("关卡彻底结束！");
        }
    }

    void HandlePortraits(DialogueLine line)
    {
        // 如果设置为隐藏所有
        if (line.position == PortraitPosition.HideAll)
        {
            leftPortrait.gameObject.SetActive(false);
            rightPortrait.gameObject.SetActive(false);
            return;
        }

        // 如果立绘是空的，隐藏对应的图片
        if (line.portrait == null)
        {
            if (line.position == PortraitPosition.Left) leftPortrait.gameObject.SetActive(false);
            else rightPortrait.gameObject.SetActive(false);
            return;
        }

        // 核心逻辑：根据位置显示立绘，并处理高亮
        if (line.position == PortraitPosition.Left)
        {
            leftPortrait.gameObject.SetActive(true);
            leftPortrait.sprite = line.portrait;
            leftPortrait.color = activeColor; // 左侧变亮

            // 右侧如果原本有图，就变暗，没图就不管
            if (rightPortrait.sprite != null) rightPortrait.color = inactiveColor;
        }
        else if (line.position == PortraitPosition.Right)
        {
            rightPortrait.gameObject.SetActive(true);
            rightPortrait.sprite = line.portrait;
            rightPortrait.color = activeColor; // 右侧变亮

            // 左侧如果原本有图，就变暗
            if (leftPortrait.sprite != null) leftPortrait.color = inactiveColor;
        }
    }
}

