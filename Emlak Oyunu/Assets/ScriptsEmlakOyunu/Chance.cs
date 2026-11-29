using System;

public class Card
{
    public string Description { get; set; }
    public Action Action { get; set; }
    public Func<(string desc, Action action)> DynamicResolver { get; set; }
}

