using Assets.ScriptsEmlakOyunu;
using System.Collections.Generic;
using UnityEngine;

public class Seaport : MonoBehaviour, IPlane
{
    public int Index { get; set; }
    public string Name { get; set; }
    public Player Owner { get; set; }
    public int Value { get; set; }
    public GameObject GameObject { get; set; }
    public Player HoveredPlayer { get; set; }
    public List<Player> TurnedOnPlayers { get; set; }
    public List<Transform> Placements { get; set; }

    public void HoverAction()
    {
        if (Owner == null || Owner == HoveredPlayer)
        {
            Utilities.EndTurn();
            return;
        }

        var dieManager = DieManager.Instance;
        dieManager.DieAndAction(() =>
        {
            int rent = AccessUtility.SeaportCost.RentCost * Owner.Seaports.Count * (dieManager.DIE1 + dieManager.DIE2);
            TransactionManager.Pay(HoveredPlayer, Owner, rent);
            Utilities.EndTurn();
        });
    }

    public void TurnOnAction() => Utilities.DieAndMove();


    private void OnMouseDown()
    {
        if ((UnityEngine.EventSystems.EventSystem.current != null && UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject()) || UIManager.Instance.IsAnyPanelActive())
            return;

        UIManager.Instance.ShowSeaportCard(AccessUtility.Seaports.IndexOf(this));
    }
}