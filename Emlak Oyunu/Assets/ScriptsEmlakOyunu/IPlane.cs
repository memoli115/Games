using System.Collections.Generic;
using UnityEngine;

public interface IPlane
{
    public int Index { get; set; }
    public string Name { get; set; }
    public GameObject GameObject { get; set; }
    public Player HoveredPlayer { get; set; }
    public List<Player> TurnedOnPlayers { get; set; }
    public List<Transform> Placements { get; set; }
    public void HoverAction();
    public void TurnOnAction();
}

