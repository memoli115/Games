using Assets.ScriptsEmlakOyunu;
using System.Collections.Generic;
using UnityEngine;


public class TaxDiePlane : MonoBehaviour, IPlane
{
    public int Index { get; set; }
    public string Name { get; set; }
    public Player HoveredPlayer { get; set; }
    public GameObject GameObject { get; set; }
    public List<Player> TurnedOnPlayers { get; set; }
    public List<Transform> Placements { get; set; }

    public void HoverAction()
    {
        DieManager.Instance.DieAndAction(() =>
        {
            var payment = AccessUtility.TaxDieToCentralBankMoney * (DieManager.Instance.DIE1 + DieManager.Instance.DIE2);
            TransactionManager.GiveMoneyToCentralBank(HoveredPlayer, payment);
            Utilities.EndTurn();
        });
    }

    public void TurnOnAction() => Utilities.DieAndMove();
}
