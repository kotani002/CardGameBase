using UnityEngine;
using TMPro;

public class CardView : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI[] _cardRankText;
    [SerializeField]
    private TextMeshProUGUI[] _cardSuitText;
    public Color _cardColor{get;set;}

    public void Initialize(int rank, int suit, Color color)
    {
        foreach (var text in _cardRankText)
        {
            text.text = RankToSymbol(rank);
            text.color = color;
        }
        foreach (var text in _cardSuitText)
        {
            text.text = SuitToSymbol(suit);
            text.color = color;
        }
    }
    private string SuitToSymbol(int suit)
    {
        switch (suit)
        {
            case 0:
                return "♠"; // Spades
            case 1:
                return "♥"; // Hearts
            case 2:
                return "♦"; // Diamonds
            case 3:
                return "♣"; // Clubs
            default:
                return "?";
        }
    }

    private string RankToSymbol(int rank)
    {
        switch (rank)
        {
            case 1:
                return "A";
            case 11:
                return "J";
            case 12:
                return "Q";
            case 13:
                return "K";
            default:
                return rank.ToString();
        }
    }
}
