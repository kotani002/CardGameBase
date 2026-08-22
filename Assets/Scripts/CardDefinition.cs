using System;

namespace CardGame
{
    /// <summary>
    /// スート・ランク・色などの静的なカード定義（IDで参照する）。
    /// マスタデータとして扱うことで拡張に強くする。
    /// Unityでエディタ管理したい場合は ScriptableObject 化を推奨。
    /// </summary>
    [Serializable]
    public class CardDefinition
    {
        public int Id { get; }
        public Suit Suit { get; }
        public int Rank { get; }          // 1(A)〜13(K)
        public CardColor Color { get; }

        public CardDefinition(int id, Suit suit, int rank)
        {
            Id = id;
            Suit = suit;
            Rank = rank;
            Color = (suit == Suit.Heart || suit == Suit.Diamond)
                ? CardColor.Red
                : CardColor.Black;
        }
    }
}
