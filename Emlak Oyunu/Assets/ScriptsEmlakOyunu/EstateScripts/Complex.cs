using UnityEngine;

public class Complex:IEstate
{
    public EstateType Type { get; set; } = EstateType.Complex;
    public bool IsActive { get; set; }
    public Player Owner { get; set; }
    public int RentPrice { get; set; }
    public Land Land { get; set; }


    public int CalculateRentPrice()
    {
        var baseRentValue = (int)(UIManager.CalculatePlayerNetWorth(Land.Owner) / 20);
        baseRentValue = SynergyManager.ApplyRentSynergyMultiplier(Land.Owner, Type, baseRentValue);
        baseRentValue = GlobalEraManager.ApplyEraRentModifier(Type, baseRentValue);
        RentPrice = baseRentValue;
        return baseRentValue;
    }


    public void MyTurnAction()
    {
    }
}
