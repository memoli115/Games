using Assets.ScriptsEmlakOyunu;
using System.Collections.Generic;
using UnityEngine;

public class GoStart : MonoBehaviour, IPlane
{
    public int Index { get; set; }
    public string Name { get; set; }
    public Player HoveredPlayer { get; set; }
    public GameObject GameObject { get; set; }
    public List<Player> TurnedOnPlayers { get; set; }
    public List<Transform> Placements { get; set; }

    public void HoverAction()
    {
        // 0. kareye (Baþlangýç) piyonu yolla. Piyon oraya varýnca StartPlane'in HoverAction'ý sýrayý devredecektir!
        MovementManager.Instance.Move(HoveredPlayer, AccessUtility.Planes[0], AccessUtility.FastStepDelay);
    }

    public void TurnOnAction() => Utilities.DieAndMove();
}