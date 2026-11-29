using Assets.ScriptsEmlakOyunu;
using System.Collections.Generic;
using UnityEngine;

public class LotteryPlane : MonoBehaviour, IPlane
{
    public int Index { get; set; }
    public string Name { get; set; }
    public Player HoveredPlayer { get; set; }
    public GameObject GameObject { get; set; }
    public List<Player> TurnedOnPlayers { get; set; }
    public List<Transform> Placements { get; set; }

    public void HoverAction() => CardManager.Instance.ShowLotteryCard();

    public void TurnOnAction() => Utilities.DieAndMove();
}