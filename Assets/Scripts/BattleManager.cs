using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleManager : MonoBehaviour
{
    [Header("实体引用")]
    public Fighter player;
    public Fighter boss;

    [Header("卡牌与UI系统")]
    public GameObject cardPrefab;   // 拖入刚才的预制体
    public Transform handArea;      // 拖入 HandArea
    public List<CardData> deck;     // 你的牌库（在Inspector里把做好的卡拖进来）
    
    public int maxMana = 3;         // 每回合最大费用
    public int currentMana;
    public Text manaText;           // 新建一个Text显示费用
    public LevelData currentLevel; // 当前正在打哪一关
    public DialogueManager dialogueManager; // 引用对话管理器
    public GameObject battleUIParent; // 整个战斗UI的大父物体
    public void StartBattle(LevelData level)
    {
        currentLevel = level;
        
        // 根据关卡配置初始化 Boss
        boss.fighterName = level.bossName;
        boss.maxHp = level.bossMaxHp;
        boss.currentHp = level.bossMaxHp;
        // 如果你有Boss形象，可以在这里给Boss的Image赋值：bossImage.sprite = level.bossSprite;
        
        boss.UpdateUI();
        player.UpdateUI();

        battleUIParent.SetActive(true);
        StartPlayerTurn();
    }

        // 在每一个可能导致死亡的地方（比如 TakeDamage 之后）调用这个检查
    public void CheckBattleStatus()
    {
        if (boss.currentHp <= 0)
        {
            EndBattle(true);
        }
        else if (player.currentHp <= 0)
        {
            EndBattle(false);
        }
    }

    void EndBattle(bool playerWon)
    {
        // 1. 隐藏战斗UI
        if (battleUIParent != null) battleUIParent.SetActive(false);

        // 2. 停止所有协程（防止Boss回合的延迟逻辑干扰）
        StopAllCoroutines();

        if (playerWon)
        {
            Debug.Log("触发胜利剧情");
            // 调用对话管理器，传入关卡里的【胜利对话】，isIntro 设为 false
            dialogueManager.StartDialogue(currentLevel.winDialogue, currentLevel, false);
        }
        else
        {
            Debug.Log("触发失败剧情");
            // 如果有失败对话就播，没有就打印报错
            if (currentLevel.loseDialogue != null)
                dialogueManager.StartDialogue(currentLevel.loseDialogue, currentLevel, false);
            else
                Debug.LogError("未配置失败对话！");
        }
    }

    void StartPlayerTurn()
    {
        currentMana = maxMana;
        player.ResetBlock(); // 玩家回合开始清空护盾
        UpdateManaUI();
        
        // 抽3张牌
        for (int i = 0; i < 3; i++)
        {
            DrawCard();
        }
    }

    void DrawCard()
    {
        if (deck.Count == 0) return; // 没牌了

        // 随机抽一张（极其简陋版洗牌）
        int randomIndex = Random.Range(0, deck.Count);
        CardData drawnCardData = deck[randomIndex];

        // 在手牌区域生成卡牌实体
        GameObject newCardObj = Instantiate(cardPrefab, handArea);
        CardDisplay display = newCardObj.GetComponent<CardDisplay>();
        display.SetupCard(drawnCardData);

        // 核心：给卡牌按钮绑定点击事件！
        Button btn = newCardObj.GetComponent<Button>();
        btn.onClick.AddListener(() => OnCardClicked(display));
    }

    // 点击卡牌触发的逻辑
    void OnCardClicked(CardDisplay clickedCard)
    {
        CardData data = clickedCard.cardData;

        // 判断费用够不够
        if (currentMana >= data.cost)
        {
            // 扣费
            currentMana -= data.cost;
            UpdateManaUI();

            // 执行卡牌效果 (这就是不需要目标选定的爽感！)
            if (data.damage > 0) boss.TakeDamage(data.damage);
            if (data.block > 0) player.AddBlock(data.block);
            if (data.heal > 0) player.Heal(data.heal);

            Debug.Log($"打出了 {data.cardName}");

            // 打完销毁卡牌
            Destroy(clickedCard.gameObject);
            
            CheckBattleStatus();//检查战斗是否结束
            // // 检查Boss是否死亡（test）
            // if(boss.currentHp <= 0)
            // {
            //     Debug.Log("你赢了！触发后续AVG剧情...");
            // }
        }
        else
        {
            Debug.Log("费用不足！");
        }
    }

    // 玩家点击“结束回合”按钮触发
    public void OnEndTurnButtonClicked()
    {
        // 销毁手里剩下的牌
        foreach (Transform child in handArea)
        {
            Destroy(child.gameObject);
        }

        EnemyTurn();
    }

    void EnemyTurn()
    {
        Debug.Log("Boss回合开始！");
        boss.ResetBlock();

        // 极简Boss AI：每回合固定打5点伤害
        Debug.Log("Boss 攻击了你 5 点伤害！");
        player.TakeDamage(5);

        // 【关键新增】Boss 打完之后，检查玩家是不是死了
        CheckBattleStatus(); 

        // 【修改点】只有在游戏没结束的情况下，才开启玩家回合
        // 注意：我们需要在 CheckBattleStatus 里处理结束逻辑
        if (player.currentHp > 0 && boss.currentHp > 0)
        {
            StartPlayerTurn();
        }
    }

    void UpdateManaUI()
    {
        if (manaText != null) manaText.text = $"费用: {currentMana}/{maxMana}";
    }
}