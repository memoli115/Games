using System.Collections.Generic;
using System.Linq;
using static AccessUtility;

public static class BotManager
{
    static List<Player> BotList = new();

    private static void Start()
    {
        BotList = PlayerList.Where(p => p.IsBot).ToList();
    }

    public static int LandValue(Land land, Player player)
    {
        if (player == null || land == null) return 0;

        var ur = land.UndergroundResources;

        int CountEstate(EstateType type) =>
            player.Lands.Count(l =>
                l.Estate != null &&
                l.Estate.Owner == player &&
                l.Estate.Type == type);

        int agriculturalLandCount = CountEstate(EstateType.ArgiculturalLand);
        int fertilizerCount = CountEstate(EstateType.FertilizerFactory);
        int ironSteelCount = CountEstate(EstateType.IronSteelFactory);
        int oilRefineryCount = CountEstate(EstateType.OilRefinery);
        int thermalReactorCount = CountEstate(EstateType.ThermalReactor);
        int nuclearReactorCount = CountEstate(EstateType.NuclearReactor);
        int goldRefineryCount = CountEstate(EstateType.GoldRefinery);
        int bankBranchCount = CountEstate(EstateType.BankBranch);
        int seaportCount = player.Seaports.Count;
        int eraAddition = 30;

        int result = 0;

        if (ur.Water)
        {
            result += 20;
            result += agriculturalLandCount * 50;
            result += fertilizerCount > 0 ? 50 : 0;
            result += GlobalEraManager.CurrentEra is GlobalEra.ConstructionBoom or GlobalEra.FinancialFrenzy ? eraAddition : 0;
        }

        if (ur.HydrocarbonResources.Oil > 0)
        {
            result += ur.HydrocarbonResources.Oil * UndergroundResourcesRaritiesDefault.oil / 5;
            result += fertilizerCount > 0 ? 50 : 0;
            result += ironSteelCount > 0 ? 50 : 0;
            result += seaportCount * 50;
            result += GlobalEraManager.CurrentEra is GlobalEra.Famine or GlobalEra.EnergyCrisis ? eraAddition : 0;
        }

        if (ur.HydrocarbonResources.NaturalGas > 0)
        {
            result += ur.HydrocarbonResources.NaturalGas * UndergroundResourcesRaritiesDefault.ngas / 5;
            result += thermalReactorCount > 0 ? 100 : 0;
            result += nuclearReactorCount > 0 ? 150 : 0;
            result += GlobalEraManager.CurrentEra is GlobalEra.Famine ? eraAddition : 0;
        }

        if (ur.Mines.Coal > 0)
        {
            result += ur.Mines.Coal * UndergroundResourcesRaritiesDefault.coal / 5;
            result += thermalReactorCount > 0 ? 100 : 0;
            result += nuclearReactorCount > 0 ? 150 : 0;
            result += GlobalEraManager.CurrentEra is GlobalEra.Famine ? eraAddition : 0;
        }

        if (ur.Mines.Gold > 0)
        {
            result += ur.Mines.Gold * UndergroundResourcesRaritiesDefault.gold / 5;
            result += goldRefineryCount * 70;
            result += bankBranchCount > 0 ? eraAddition : 0;
            result += GlobalEraManager.CurrentEra is GlobalEra.Industry or GlobalEra.FinancialFrenzy ? eraAddition : 0;
        }

        if (ur.Mines.Iron > 0)
        {
            result += ur.Mines.Iron * UndergroundResourcesRaritiesDefault.iron / 5;
            result += ironSteelCount * 50;
            result += fertilizerCount > 0 ? 50 : 0;
            result += oilRefineryCount > 0 ? 100 : 0;
            result += GlobalEraManager.CurrentEra is GlobalEra.EnergyCrisis ? 30 : 0;
        }

        if (ur.Mines.Phosphate > 0)
        {
            result += ur.Mines.Phosphate * UndergroundResourcesRaritiesDefault.pspt / 5;
            result += fertilizerCount * 50;
            result += ironSteelCount > 0 ? 50 : 0;
            result += oilRefineryCount > 0 ? 100 : 0;
            result += GlobalEraManager.CurrentEra is GlobalEra.ConstructionBoom or GlobalEra.FinancialFrenzy ? eraAddition : 0;
        }

        if (ur.Mines.Uranium > 0)
        {
            result += ur.Mines.Uranium * UndergroundResourcesRaritiesDefault.uran / 5;
            result += nuclearReactorCount > 0 ? 150 : 0;
            result += thermalReactorCount > 0 ? 150 : 0;
            result += GlobalEraManager.CurrentEra is GlobalEra.Famine ? eraAddition : 0;
        }

        return result;
    }

    public static int EstateValue(IEstate estate, Player player)
    {
        var result = 0;
        var estateCost = EstateCostsByEnum[estate.Type].BuildingCost / 5000;
        var ur = estate.Land.UndergroundResources;
        int synergyMultiplyer = 1;
        if (estate.Type is EstateType.ThermalReactor)
        {
            synergyMultiplyer = SynergyManager.HasEnergyMonopolySynergy(player) ? 2 : 1;
            result += ((ThermalReactor)estate).IsActiveCoal ? ur.Mines.Coal * estateCost * synergyMultiplyer : 0;
            result += ((ThermalReactor)estate).IsActiveNaturalGas ? ur.HydrocarbonResources.NaturalGas * estateCost * synergyMultiplyer : 0;
            return result;
        }
        int reserv = 0;
        if (estate.Type is EstateType.ArgiculturalLand)
        {
            reserv = ur.Water ? 50 : 0;
            synergyMultiplyer = SynergyManager.HasAgroSynergy(player) ? 2 : 1;
        }
        else if (estate.Type is EstateType.OilRefinery)
        {
            reserv = ur.HydrocarbonResources.Oil;
            synergyMultiplyer = SynergyManager.HasHeavyIndustrySynergy(player) ? 2 : 1;
            synergyMultiplyer = SynergyManager.HasOilExportSynergy(player) ? 2 : 1;
        }
        else if (estate.Type is EstateType.GoldRefinery)
        {
            reserv = ur.Mines.Gold;
            synergyMultiplyer = SynergyManager.HasAgroSynergy(player) ? 2 : 1;
            synergyMultiplyer = SynergyManager.HasGoldStandardSynergy(player) ? 2 : 1;
        }
        else if (estate.Type is EstateType.IronSteelFactory)
        {
            reserv = ur.Mines.Iron;
            synergyMultiplyer = SynergyManager.HasHeavyIndustrySynergy(player) ? 2 : 1;
        }
        else if (estate.Type is EstateType.FertilizerFactory)
        {
            reserv = ur.Mines.Phosphate;
            synergyMultiplyer = SynergyManager.HasAgroSynergy(player) ? 2 : 1;
            synergyMultiplyer = SynergyManager.HasHeavyIndustrySynergy(player) ? 2 : 1;
        }
        else if (estate.Type is EstateType.NuclearReactor)
        {
            reserv = ur.Mines.Uranium;
            synergyMultiplyer = SynergyManager.HasEnergyMonopolySynergy(player) ? 2 : 1;
        }
        else if (estate.Type is EstateType.Complex)
        {
            reserv = 50;
        }
        else if (estate.Type is EstateType.FinancialCenter)
        {
            reserv = 50;
            synergyMultiplyer = SynergyManager.HasZeroCommissionSynergy(player) ? 2 : 1;
        }
        else if (estate.Type is EstateType.BankBranch)
        {
            reserv = 50;
            synergyMultiplyer = SynergyManager.HasZeroCommissionSynergy(player) ? 2 : 1;
        }

        result += estate.IsActive ? reserv * estateCost * synergyMultiplyer : estateCost;

        return result;
    }
    public static int SeaportValue(Seaport seaport, Player player)
    {
        var result = seaport.Value / 100;
        result += player.Seaports.Count * 200;
        result *= player.Lands.Count(l => l.Estate != null && l.Estate.Owner == player && l.Estate.Type is EstateType.OilRefinery) > 0 ? 2 : 1;
        return result;
    }
}

