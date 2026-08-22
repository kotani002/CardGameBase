using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CardGame;
/// <summary>
/// プレイヤー単位のデータ保持。デッキを所有する。
/// </summary>
public class PlayerDataHolder : MonoBehaviour
{
    public Deck Deck { get; } = new Deck();

    public void Initialize()
    {
        Deck.Initialize();
    }
}

