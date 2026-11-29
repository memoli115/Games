using System.Linq;
using UnityEngine;

public class BankBranch:IEstate
{
    public EstateType Type { get; set; } = EstateType.BankBranch;
    public bool IsActive { get; set; }
    public Player Owner { get; set; }
    public int RentPrice { get; set; }
    public Land Land { get; set; }

   
    public int CalculateRentPrice()
    {
        var baseRentValue = (int)(UIManager.CalculatePlayerNetWorth(AccessUtility.TurnedOnPlayer) / 100);
        baseRentValue = SynergyManager.ApplyRentSynergyMultiplier(Land.Owner, Type, baseRentValue);
        baseRentValue = GlobalEraManager.ApplyEraRentModifier(Type, baseRentValue);
        RentPrice = baseRentValue;
        return baseRentValue;
    }

    public void MyTurnAction()
    {
        TransactionManager.TakeCurrencyFromSafe(Owner, Random.Range(0, AccessUtility.BankBranchMaxCurrency));
    }
}
