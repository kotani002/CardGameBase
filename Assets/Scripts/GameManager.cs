using UnityEngine;
using CardGame;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private PlayerDataHolder _playerDataHolder;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _playerDataHolder.Initialize();
    }
    public void PlayerDrawCard(int count = 1)
    {
        _playerDataHolder.DrawCard(count);
    }
}
