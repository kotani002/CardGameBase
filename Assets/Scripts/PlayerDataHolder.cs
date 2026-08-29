using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CardGame;

/// <summary>
/// プレイヤー単位のデータ保持。デッキを所有する。
/// 複数対戦をする場合はPlayerDataHolderを複数作る必要がある。
/// </summary>
public class PlayerDataHolder : MonoBehaviour
{
    private Deck _deck = new Deck();

    [SerializeField]
    private CardPrefab _cardViewPrefab;
    [SerializeField]
    private Transform _cardParentTransform;
    [SerializeField]
    private List<int> selectedCardIdList = new List<int>(); // 選択されたカードのIDを保持する配列
    private int SELECT_CARD_MAX_VALUE = 5;

    public void Initialize()
    {
        _deck.Initialize();
        _deck.Shuffle();
        DrawCard(5); // 初期手札として5枚引く
        var hand = _deck.GetCardsByLocation(CardLocation.Hand); // 手札のカードを取得
        foreach (var card in hand)
        {
            Debug.Log($"Hand Card: {card.DefinitionId} ({card.Suit} {card.Rank})");
        }
    }

    // ゲームマネージャーから呼ぶための処理類
    public void DrawCard(int count = 1)
    {
        var cards = _deck.DrawToHand(count);
        foreach (var card in cards)
        {
            UpdateCardLocation(card.DefinitionId, CardLocation.Hand);
            CreateCardPrefab(card);
        }
    }
    public void SelectedCard(int id)
    {
        int i = 0;
        foreach(var selectCardId in selectedCardIdList)
        {
            if(selectCardId == id)
            {
                selectedCardIdList.Remove(selectedCardIdList[i]);
                return;
            }
            i++;
        }

        if(selectedCardIdList.Count > SELECT_CARD_MAX_VALUE)
        {
            Debug.Log("これ以上カードの選択は出来ません");
            return;
        }

        selectedCardIdList.Add(id);
    }

    // CardPrefabのクリックイベントを受け取るための処理
    public void OnCardClicked(CardPrefab cardPrefab)
    {
        var cardData = cardPrefab.ReadCardData();
    }

    private void CreateCardPrefab(Card card)
    {
        CardPrefab cardView = Instantiate(_cardViewPrefab, _cardParentTransform);
        cardView.Initialize(this, card);
    }

    /// 生成したカードのLocationを更新する
    public void UpdateCardLocation(int cardId, CardLocation newLocation)
    {
        _deck.UpdateCardLocation(cardId, newLocation);
    }
}

