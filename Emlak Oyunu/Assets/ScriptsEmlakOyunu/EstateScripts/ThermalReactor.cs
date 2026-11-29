public class ThermalReactor : IEstate
{
    public EstateType Type { get; set; } = EstateType.ThermalReactor;
    public bool IsActive { get; set; }
    public bool IsActiveCoal { get; set; }
    public bool IsActiveNaturalGas { get; set; }
    public Player Owner { get; set; }
    public int RentPrice { get; set; }
    public Land Land { get; set; }


    public int CalculateRentPrice()
    {
        var baseRentValue = AccessUtility.EstateCostsByEnum[Type].BuildingCost / 10;
        var result = baseRentValue;
        if (IsActive)
        {
            if (IsActiveCoal) result += baseRentValue * 3;
            if (IsActiveNaturalGas) result += baseRentValue * 3;
        }
        result = SynergyManager.ApplyRentSynergyMultiplier(Land.Owner, Type, result);
        result = GlobalEraManager.ApplyEraRentModifier(Type, result);
        RentPrice = result;
        return result;
    }
    public void MyTurnAction()
    {
        TransactionManager.ThermalReactorAction(this);
    }
}
