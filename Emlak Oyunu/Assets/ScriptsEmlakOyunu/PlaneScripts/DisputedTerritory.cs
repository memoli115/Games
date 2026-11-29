using System.Collections.Generic;
using UnityEngine;

public class DisputedTerritory : MonoBehaviour, IPlane
{
    public int Index { get; set; }
    public string Name { get; set; }
    public Player HoveredPlayer { get; set; }
    public GameObject GameObject { get; set; }
    public List<Player> TurnedOnPlayers { get; set; }
    public List<Transform> Placements { get; set; }

    public void HoverAction()
    {
        var coupleDiecount = DieManager.Instance.CoupleDieCount;
        DieManager.Instance.DieAndAction(() =>
        {
            var die1 = DieManager.Instance.DIE1;
            var die2 = DieManager.Instance.DIE2;
            var dieValue = die1 + die2;
            int total = dieValue * AccessUtility.DisputedTerritoryMultiplier;

            // Para Kuralı: Toplam çiftse kasadan al, tekse kasaya öde
            if (dieValue % 2 == 0)
                TransactionManager.TakeMoneyFromSafe(HoveredPlayer, total);
            else
                TransactionManager.GiveMoneyToSafe(HoveredPlayer, total);

            DieManager.Instance.CoupleDieCount = coupleDiecount;
            Utilities.EndTurn();
        });
    }

    public void TurnOnAction() => Utilities.DieAndMove();
}