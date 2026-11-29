using System.Collections.Generic;
using UnityEngine;

public class Land : MonoBehaviour, IPlane
{
    public int Index { get; set; }
    public int LandIndex { get; set; }
    public string Name { get; set; }
    public Player Owner { get; set; }
    public int Value { get; set; }
    public IEstate Estate { get; set; }
    public Color Color { get; set; }
    public UndergroundResources UndergroundResources { get; set; }
    public GameObject GameObject { get; set; }
    public Player HoveredPlayer { get; set; }
    public List<Player> TurnedOnPlayers { get; set; }
    public List<Transform> Placements { get; set; }

    public void HoverAction()
    {
        if (Owner == HoveredPlayer || Owner == null)
        {
            Utilities.EndTurn();
            return;
        }

        if (Estate != null && Estate.Owner != null)
        {
            if (Estate.Owner.Equals(Owner))
            {
                TransactionManager.Pay(HoveredPlayer, Owner, Estate.CalculateRentPrice() + GetBaseLandRentValue());
            }
            else
            {
                TransactionManager.Pay(HoveredPlayer, Owner, GetBaseLandRentValue());
                TransactionManager.Pay(HoveredPlayer, Estate.Owner, Estate.CalculateRentPrice());
            }
        }
        else
        {
            TransactionManager.Pay(HoveredPlayer, Owner, GetBaseLandRentValue());
        }
        Utilities.EndTurn();
    }

    public void TurnOnAction() => Utilities.DieAndMove();


    public int GetBaseLandValue()
    {
        return Value;
    }


    public int GetBaseLandRentValue()
    {
        return GetBaseLandValue() / 5;
    }
    private void OnMouseDown()
    {
        if ((UnityEngine.EventSystems.EventSystem.current != null && UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject()) || UIManager.Instance.IsAnyPanelActive())
            return;

        UIManager.Instance.ShowLandCard(LandIndex);
    }
}

