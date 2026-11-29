public class ArgiculturalLand : IEstate
{
    public EstateType Type { get; set; } = EstateType.ArgiculturalLand;
    public bool IsActive { get; set; }
    public Player Owner { get; set; }
    public int RentPrice { get; set; }
    public Land Land { get; set; }

    public int CalculateRentPrice()
    {
        var baseRentValue = AccessUtility.EstateCostsByEnum[Type].BuildingCost / 5;
        if (Land.UndergroundResources.WaterAccessibility != Accessibility.Locked && Land.UndergroundResources.Water)
            baseRentValue *= 2;
        baseRentValue = SynergyManager.ApplyRentSynergyMultiplier(Land.Owner, Type, baseRentValue);
        baseRentValue = GlobalEraManager.ApplyEraRentModifier(Type, baseRentValue);
        RentPrice = baseRentValue;
        return baseRentValue;
    }


    public void MyTurnAction()
    {
    }
}
