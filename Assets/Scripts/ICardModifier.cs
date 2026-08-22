namespace CardGame
{
    /// <summary>
    /// カードに付与する強化・効果の基底インターフェース。
    /// これを実装したクラスを追加していくことで拡張に対応する。
    /// </summary>
    public interface ICardModifier
    {
        string ModifierId { get; }
        void Apply(Card card);
    }
}
