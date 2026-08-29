using System;
using System.Collections.Generic;
using System.Linq;

namespace CardGame
{
    /// <summary>
    /// 実体としてのカード。定義(ID)への参照＋実行時ステータスを持つ。
    /// </summary>
    [System.Serializable]
    public class Card
    {
        // 定義への参照（IDで管理）
        public int DefinitionId => Definition.Id;
        public CardDefinition Definition { get; }

        // 定義由来の情報を透過的に参照
        public Suit Suit => Definition.Suit;
        public int Rank => Definition.Rank;
        public CardColor Color => Definition.Color;

        // 実行時ステータス
        public Guid InstanceId { get; }
        public CardLocation Location { get; set; }

        // 強化（Balatro的な拡張要素）
        private readonly List<ICardModifier> _modifiers = new List<ICardModifier>();
        public IReadOnlyList<ICardModifier> Modifiers => _modifiers;

        // 拡張用の汎用データバッグ（新要素追加時にクラス改変を最小化）
        public Dictionary<string, object> ExtraData { get; } = new Dictionary<string, object>();

        public Card(CardDefinition definition, CardLocation location = CardLocation.Deck)
        {
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            InstanceId = Guid.NewGuid();
            Location = location;
        }

        public void AddModifier(ICardModifier modifier)
        {
            if (modifier == null) return;
            _modifiers.Add(modifier);
            modifier.Apply(this);
        }

        public bool HasModifier(string modifierId)
            => _modifiers.Any(m => m.ModifierId == modifierId);
    }
}
