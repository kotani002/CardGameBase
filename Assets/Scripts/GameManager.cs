using UnityEngine;
using CardGame;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private PlayerDataHolder playerDataHolder;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerDataHolder = new PlayerDataHolder();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
