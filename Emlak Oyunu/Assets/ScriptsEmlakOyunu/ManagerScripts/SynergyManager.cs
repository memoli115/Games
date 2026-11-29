using System.Linq;

public static class SynergyManager
{
    // ========================================================
    // YARDIMCI KONTROL FONKSÝYONU
    // ========================================================
    private static bool HasEstate(Player player, EstateType type,int count = 1, bool mustBeActive = false)
    {
        if (player == null || player.Lands == null) return false;

        return AccessUtility.Lands.Count(l => l.Estate != null && l.Estate.Owner != null && l.Estate.Owner == player && l.Estate.Type == type && (!mustBeActive || l.Estate.IsActive)) >= count;
    }

    public static bool HasAnySynergy(Player player) => HasAgroSynergy(player) || HasHeavyIndustrySynergy(player) ||
                                                HasOilExportSynergy(player) || HasEnergyMonopolySynergy(player)
                                                || HasZeroCommissionSynergy(player) || HasGoldStandardSynergy(player);

    // ========================================================
    // GÜNCEL KOMBÝNASYONLAR
    // ========================================================

    // 1. Tarým & Gýda Karteli: Gübre Fabrikasý + Tarým Arazisi
    public static bool HasAgroSynergy(Player player)
    {
        return HasEstate(player, EstateType.FertilizerFactory,1,true) &&
               HasEstate(player, EstateType.ArgiculturalLand,3);
    }

    // 2. [YENÝ] Aðýr Sanayi Devi: Demir Çelik Fabrikasý + Petrol Rafinerisi
    public static bool HasHeavyIndustrySynergy(Player player)
    {
        return HasEstate(player, EstateType.IronSteelFactory,1,true) &&
               HasEstate(player, EstateType.FertilizerFactory,1,true) &&
               HasEstate(player, EstateType.OilRefinery,1,true);
    }

    // 3. Lojistik & Petrol Ýhracatý: Aktif Petrol Rafinerisi + En az 1 Liman
    public static bool HasOilExportSynergy(Player player)
    {
        bool hasActiveRefinery = HasEstate(player, EstateType.OilRefinery, mustBeActive: true);
        bool hasSeaport = AccessUtility.Seaports != null && AccessUtility.Seaports.Count(s => s.Owner == player) >= 2;
        return hasActiveRefinery && hasSeaport;
    }

    // 4. Enerji Þebekesi Tekeli: Termik Reaktör + Nükleer Reaktör
    public static bool HasEnergyMonopolySynergy(Player player)
    {
        return HasEstate(player, EstateType.ThermalReactor, 1, true) &&
               HasEstate(player, EstateType.NuclearReactor,1, true);
    }

    // 5. Finans Devi: Banka Þubesi + Finans Merkezi (Borsada %0 Komisyon)
    public static bool HasZeroCommissionSynergy(Player player)
    {
        return HasEstate(player, EstateType.BankBranch, 2) &&
               HasEstate(player, EstateType.FinancialCenter, 1);
    }

    // 6. Hazine Altýn Standardý: Aktif Altýn Rafinerisi + Banka Þubesi
    public static bool HasGoldStandardSynergy(Player player)
    {
        return HasEstate(player, EstateType.GoldRefinery, mustBeActive: true) &&
               HasEstate(player, EstateType.BankBranch,2);
    }


    // ========================================================
    // TEK BÝR MERKEZDEN KÝRA ÇARPANLARI
    // ========================================================
    public static int ApplyRentSynergyMultiplier(Player owner, EstateType type, int baseRent)
    {
        if (owner == null || baseRent <= 0) return baseRent;

        float multiplier = 1.0f;

        // 1. TARIM KARTELÝ (Tarým Arazisi +%50, Gübre Fabrikasý +%30)
        if (HasAgroSynergy(owner))
        {
            if (type == EstateType.ArgiculturalLand) multiplier *= 1.5f;
            Utilities.Notification(NotificationType.SynergyArgo);
        }

        // 2. AÐIR SANAYÝ DEVÝ (Demir Çelik +%35, Petrol Rafinerisi +%35)
        if (HasHeavyIndustrySynergy(owner))
        {
            if (type is EstateType.IronSteelFactory or EstateType.FertilizerFactory) multiplier *= 2f;
            Utilities.Notification(NotificationType.SynergyHeavyIndustry);
        }

        // 3. PETROL ÝHRACAT AÐI (Petrol Rafinerisi +%35)
        if (HasOilExportSynergy(owner))
        {
            if (type == EstateType.OilRefinery) multiplier *= 2f;
            Utilities.Notification(NotificationType.SynergyOilExport);
        }

        // 4. ENERJÝ ÞEBEKESÝ TEKELÝ (Termik +%30, Nükleer +%30)
        if (HasEnergyMonopolySynergy(owner))
        {
            if (type is EstateType.ThermalReactor or EstateType.NuclearReactor)
                multiplier *= 1.5f;
            Utilities.Notification(NotificationType.SynergyEnergyMonopoly);
        }

        // 5. FÝNANS DEVÝ (Finans Merkezi +%25, Banka Þubesi +%25)
        if (HasZeroCommissionSynergy(owner))
        {
            if (type is EstateType.BankBranch)
                multiplier *= 3f;
            Utilities.Notification(NotificationType.SynergyZeroCommission);
        }

        // 6. HAZÝNE ALTIN REZERVÝ (Altýn Rafinerisi +%30, Banka Þubesi +%25)
        if (HasGoldStandardSynergy(owner))
        {
            if (type is EstateType.GoldRefinery)
                multiplier *= 2f;
            Utilities.Notification(NotificationType.SynergyGoldStandard);
        }

        return (int)(baseRent * multiplier);
    }
}