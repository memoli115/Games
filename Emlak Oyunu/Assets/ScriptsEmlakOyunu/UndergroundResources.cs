using UnityEngine;

public class UndergroundResources
{
    public bool Water { get; set; }
    public Accessibility WaterAccessibility { get; set; }
    public HydrocarbonResources HydrocarbonResources { get; set; }
    public Accessibility HydrocarbonResourcesAccessibility { get; set; }
    public Mines Mines { get; set; }
    public Accessibility MinesAccessibility { get; set; }
}

public class Mines
{
    public int Gold { get; set; }
    public int Phosphate { get; set; }
    public int Uranium { get; set; }
    public int Coal { get; set; }
    public int Iron { get; set; }
}
public class HydrocarbonResources
{
    public int Oil { get; set; }
    public int NaturalGas { get; set; }
}

public enum Accessibility
{
    Public,
    Private,
    Locked
}