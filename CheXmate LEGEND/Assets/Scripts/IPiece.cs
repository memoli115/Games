using UnityEngine;
using System.Collections.Generic;
using Assets.Scripts;

public interface IPiece
{
    void ShowOptionTiles();
    List<Option> GetAllLegalOptions();
    public GameObject CurrentTile { get; set; }
    public string Name { get; set; }
}