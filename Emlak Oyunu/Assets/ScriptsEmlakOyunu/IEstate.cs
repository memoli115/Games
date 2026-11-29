using UnityEngine;

public interface IEstate
{
    public EstateType Type { get; set; }
    public bool IsActive { get; set; }
    public Player Owner { get; set; }
    public int RentPrice { get; set; }
    public Land Land { get; set; }
    public int CalculateRentPrice();
    public void MyTurnAction();
}
