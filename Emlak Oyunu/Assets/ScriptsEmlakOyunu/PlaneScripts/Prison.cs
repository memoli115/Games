using Assets.ScriptsEmlakOyunu;
using System.Collections.Generic;
using UnityEngine;

public class Prison : MonoBehaviour, IPlane
{
    public int Index { get; set; }
    public string Name { get; set; }
    public Player HoveredPlayer { get; set; }
    public GameObject GameObject { get; set; }
    public List<Player> TurnedOnPlayers { get; set; }
    public List<Transform> Placements { get; set; }
    public int TourCounter { get; set; }


    public void HoverAction()
    {
        Utilities.EndTurn();
    }

    // Sýrasý gelen oyuncu cezaevindeyse zar atýp çýkmaya çalýþýr:
    public void TurnOnAction()
    {
        var dieManager = DieManager.Instance;
        dieManager.DieAndAction(() =>
        {
            // Ziyaretçiysem normal oyna
            if (!Utilities.PlayerIsMe(TurnedOnPlayers[0]))
            {
                MovementManager.Instance.Move(AccessUtility.TurnedOnPlayer, dieManager.DIE1 + dieManager.DIE2, AccessUtility.DefaultStepDelay);
                return;
            }

            if (dieManager.DIE1 == dieManager.DIE2) // Çift atarsa çýkar
            {
                TourCounter = 0;
                Utilities.DieAndMove();
            }
            else // Tek atarsa tur sayacý artar
            {
                TourCounter++;
                if (TourCounter >= 3)
                {
                    TransactionManager.GiveMoneyToSafe(AccessUtility.TurnedOnPlayer, 5000);
                    TourCounter = 0;
                    Utilities.DieAndMove();
                }
                else
                {
                    TurnManager.Instance.SwitchTurn();
                }
            }
        });
    }
}