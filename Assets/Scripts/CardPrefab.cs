using UnityEngine;
using CardGame;

/// <summary>
/// CardViewでPrefabの見た目を変更しているため、CardPrefabはCardViewを必須コンポーネントとして持つ。
/// </summary>
[RequireComponent(typeof(CardView))]
public class CardPrefab : MonoBehaviour
{
    private Card cardData;
    private CardView _cardView;
    private PlayerDataHolder _playerDataHolder;

    private void Awake()
    {
        _cardView = GetComponent<CardView>();
    }

    public void Initialize(PlayerDataHolder playerDataHolder, Card card)
    {
        _playerDataHolder = playerDataHolder;
        cardData = card;
        _cardView.Initialize((int)cardData.Rank, (int)cardData.Suit, cardData.Color == CardColor.Red ? Color.red : Color.black);
    }

    ///<summary>
    /// カードがクリックされた時の処理
    /// </summary>
    public void OnCardClicked()
    {
        if(_playerDataHolder == null) return;
        _playerDataHolder.SelectedCard(cardData.DefinitionId);
        Debug.Log($"Card clicked: {cardData.DefinitionId} ({cardData.Suit} {cardData.Rank})");
    }

    ///<summary>
    /// カードデータを読み取る
    ///</summary>
    /// <returns>カードデータ</returns>
    public Card ReadCardData()
    {
        return cardData;
    }
}
