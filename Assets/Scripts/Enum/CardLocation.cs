namespace CardGame
{
    /// <summary>
    /// カードの現在の存在場所。
    /// </summary>
    public enum CardLocation
    {
        Deck,       // 山札
        Hand,       // 手札
        Field,      // 場
        Discard,    // 捨て札
        Removed     // 除外
    }
}
