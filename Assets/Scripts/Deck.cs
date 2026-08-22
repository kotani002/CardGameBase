using System;
using System.Collections.Generic;
using System.Linq;

namespace CardGame
{
    /// <summary>
    /// Cardの配列を管理する。抽出・シャッフル・初期化を担う。
    /// </summary>
    public class Deck
    {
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
        /// </summary>
        public void Shuffle()
        {
            for (int i = _cards.Count - 1; i > 0; i--)
            {
                // UnityEngine.Random.Range(int, int) は max 排他
                int j = UnityEngine.Random.Range(0, i + 1);
                (_cards[i], _cards[j]) = (_cards[j], _cards[i]);
            }
        }

        /// <summary>
        /// 指定した場所にあるカードを配列で返す。
        /// </summary>
        public Card[] GetCardsByLocation(CardLocation location)
            => _cards.Where(c => c.Location == location).ToArray();

        /// <summary>
        /// 任意条件で抽出。
        /// </summary>
        public Card[] GetCards(Func<Card, bool> predicate)
            => _cards.Where(predicate).ToArray();

        public void Add(Card card) => _cards.Add(card);
        public bool Remove(Card card) => _cards.Remove(card);
    }
}
