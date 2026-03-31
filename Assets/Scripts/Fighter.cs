using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Fighter : MonoBehaviour
{
    public string fighterName;
    public int maxHp;
    public int currentHp;
    public int currentBlock; // 护盾

    [Header("UI引用")]
    public Text hpText;      // 稍后在Unity里拖拽血条文字进来

    void Start()
    {
        currentHp = maxHp;
        UpdateUI();
    }

    // 受伤逻辑
    public void TakeDamage(int amount)
    {
        // 先扣护盾
        if (currentBlock > 0)
        {
            if (currentBlock >= amount)
            {
                currentBlock -= amount;
                amount = 0;
            }
            else
            {
                amount -= currentBlock;
                currentBlock = 0;
            }
        }
        
        // 再扣血量
        currentHp -= amount;
        if (currentHp < 0) currentHp = 0;
        
        UpdateUI();

        if (currentHp == 0)
        {
            Debug.Log(fighterName + " 死亡！");
        }
    }

    // 增加护盾
    public void AddBlock(int amount)
    {
        currentBlock += amount;
        UpdateUI();
    }
    
    // 恢复生命
    public void Heal(int amount)
    {
        currentHp += amount;
        if (currentHp > maxHp) currentHp = maxHp;
        UpdateUI();
    }

    // 回合开始时清空护盾
    public void ResetBlock()
    {
        currentBlock = 0;
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (hpText != null)
        {
            hpText.text = $"{fighterName} HP: {currentHp}/{maxHp} (护盾:{currentBlock})";
        }
    }
}