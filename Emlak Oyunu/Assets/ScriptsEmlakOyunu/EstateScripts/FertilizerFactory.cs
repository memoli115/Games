using UnityEngine;

public class FertilizerFactory:IEstate
{
    public EstateType Type { get; set; } = EstateType.FertilizerFactory;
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
        TransactionManager.FertilizerFactoryAction(this);
    }
}
