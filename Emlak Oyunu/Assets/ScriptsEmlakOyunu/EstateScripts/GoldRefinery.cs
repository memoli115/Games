using UnityEngine;

public class GoldRefinery : IEstate
{
    public EstateType Type { get; set; } = EstateType.GoldRefinery;
    public bool IsActive { get; set; }
    public Player Owner { get; set; }
    public int RentPrice { get; set; }
    public Land Land { get; set; }


    public int CalculateRentPrice()
    {
        var baseRentValue = AccessUtility.EstateCostsByEnum[Type].BuildingCost / 10;
        if (IsActive) baseRentValue *= 3;
        baseRentValue = SynergyManager.ApplyRentSynergyMultiplier(Land.Owner, Type, baseRentValue);
        baseRentValue = GlobalEraManager.ApplyEraRentModifier(Type, baseRentValue);
        RentPrice = baseRentValue;
        return baseRentValue;
    }

    public void MyTurnAction()
    {
        TransactionManager.GoldRefineryAction(this);
        TransactionManager.TakeGoldFromSafe(Owner, Random.Range(0, AccessUtility.GoldRefineryMaxGold));

    }
}
