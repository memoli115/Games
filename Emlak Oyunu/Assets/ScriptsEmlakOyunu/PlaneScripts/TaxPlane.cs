using System.Collections.Generic;
using Assets.ScriptsEmlakOyunu;
using UnityEngine;

public class TaxPlane : MonoBehaviour, IPlane
{
    public int Index { get; set; }
    public string Name { get; set; }
    public Player HoveredPlayer { get; set; }
    public GameObject GameObject { get; set; }
    public List<Player> TurnedOnPlayers { get; set; }
    public List<Transform> Placements { get; set; }
    public void HoverAction()
    {
        TransactionManager.GiveMoneyToCentralBank(HoveredPlayer, AccessUtility.TaxToCentralBankMoney);
        Utilities.EndTurn(); // Güvenli bitiriþ!
    }


    public void TurnOnAction() => Utilities.DieAndMove();
}
