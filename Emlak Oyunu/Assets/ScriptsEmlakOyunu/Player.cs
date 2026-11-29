using System.Collections.Generic;
using UnityEngine;

public class Player
{
    public bool IsBot { get; set; }
    public int ActorNumber { get; set; }
    public int Index { get; set; }
    public string Name { get; set; }
    public Color Color { get; set; }
    public List<Land> Lands { get; set; }
    public List<Seaport> Seaports { get; set; }
    public PlayerPosition Position { get; set; }
    public GameObject PieceObject { get; set; }
    public Entities Entities { get; set; }
}

public class Entities
{
    public int Tl { get; set; }
    public int Gold { get; set; }
    public int Currency { get; set; }
}

public class PlayerPosition
{
    public IPlane PlacedPlane { get; set; }
    public int PositionOnPlane { get; set; }
}