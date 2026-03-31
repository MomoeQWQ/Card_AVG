using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardDisplay : MonoBehaviour
{
    public CardData cardData; // 存它的数据

    public Text nameText;
    public Text costText;
    public Text descText;

    // 当抽到这张牌时，用数据填充UI
    public void SetupCard(CardData data)
    {
        cardData = data;
        nameText.text = data.cardName;
        costText.text = "费: " + data.cost.ToString();
        descText.text = data.description;
    }
}