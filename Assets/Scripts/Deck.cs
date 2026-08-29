using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CardGame
{
    /// <summary>
    /// Cardの配列を管理する。抽出・シャッフル・初期化を担う。
    /// </summary>
    [System.Serializable]
    public class Deck
    {
        [SerializeField]
        private readonly List<Card> _cards = new List<Card>();
        public IReadOnlyList<Card> Cards => _cards;
        public int Count => _cards.Count;

        /// <summary>
        /// 標準52枚で初期化。全カードをDeck位置に配置。
        /// </summary>
        public void Initialize()
        {
            _cards.Clear();
            int id = 0;
            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                for (int rank = 1; rank <= 13; rank++)
                {
                    var def = new CardDefinition(id++, suit, rank);
                    _cards.Add(new Card(def, CardLocation.Deck));
                }
            }
        }

        /// <summary>
        /// 任意のカードリストで初期化。
        /// </summary>
        public void Initialize(IEnumerable<Card> cards)
        {
            _cards.Clear();
            _cards.AddRange(cards);
        }

        /// <summary>
        /// Fisher-Yatesによるシャッフル。UnityEngine.Random を使用。
        /// Locationを元に、山札、手札、墓地を分けてシャッフルすることも可能。
        /// </summary>
        public void Shuffle(CardLocation location = CardLocation.Deck)
        {
            var cardsToShuffle = _cards.Where(c => c.Location == location).ToList();
            int n = cardsToShuffle.Count;
            for (int i = 0; i < n - 1; i++)
            {
                int j = UnityEngine.Random.Range(i, n);
                var temp = cardsToShuffle[i];
                cardsToShuffle[i] = cardsToShuffle[j];
                cardsToShuffle[j] = temp;
            }
            // シャッフル後の順序を元のリストに反映
            int index = 0;
            for (int i = 0; i < _cards.Count; i++)
            {
                if (_cards[i].Location == location)
                {
                    _cards[i] = cardsToShuffle[index++];
                }
            }
        }
 

        /// <summary>
        /// 山札から1枚引いて手札へ。順序は追加順（先入れ先出し）。
        /// </summary>
        public Card DrawToHand()
        {
            var card = _cards.FirstOrDefault(c => c.Location == CardLocation.Deck);
            if (card != null) card.Location = CardLocation.Hand;
            return card;
        }

        /// <summary>
        /// 指定枚数を手札へ引く。
        /// もしも山札が足りなければ、引ける枚数だけ引く。
        /// 返却される配列の長さは、実際に引けた枚数
        /// </summary>
        public Card[] DrawToHand(int count)
        {
            var drawn = _cards.Where(c => c.Location == CardLocation.Deck)
                              .Take(count).ToArray();
            foreach (var c in drawn) c.Location = CardLocation.Hand;
            return drawn;
        }

        /// <summary>
        /// 指定した場所にあるカードを配列で返す。
        /// </summary>
        public Card[] GetCardsByLocation(CardLocation location)
            => _cards.Where(c => c.Location == location).ToArray();

        public void UpdateCardLocation(int cardId, CardLocation newLocation)
        {
            var card = _cards.FirstOrDefault(c => c.DefinitionId == cardId);
            if (card != null)
            {
                card.Location = newLocation;
            }
        }

        /// <summary>
        /// 任意条件で抽出。
        /// </summary>
        public Card[] GetCards(Func<Card, bool> predicate)
            => _cards.Where(predicate).ToArray();

        public void Add(Card card) => _cards.Add(card);
        public bool Remove(Card card) => _cards.Remove(card);
    }
}
