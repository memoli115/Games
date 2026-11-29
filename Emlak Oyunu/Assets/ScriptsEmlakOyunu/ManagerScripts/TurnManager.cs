using Photon.Pun;
using System.Linq;
using UnityEngine;
using static AccessUtility;

public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance;
    private PhotonView pv;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        pv = GetComponent<PhotonView>();
    }

    public void SwitchTurn(Player constPlayer = null)
    {
        pv.RPC(nameof(SwitchTurnRPC), RpcTarget.All, constPlayer == null ? -1 : constPlayer.Index);
    }
    [PunRPC]
    public void SwitchTurnRPC(int constPlayerIndex)
    {
        int currentIndex = PlayerList.IndexOf(TurnedOnPlayer);
        int nextIndex = (currentIndex + 1) % PlayerList.Count;
        TurnedOnPlayer = PlayerList[nextIndex];

        if (constPlayerIndex != -1) TurnedOnPlayer = PlayerList.First(p => p.Index == constPlayerIndex);

        // Tur sayacý kontrolü (Sadece tur baþa döndüðünde):
        if (nextIndex == 0)
        {
            if (PhotonNetwork.IsMasterClient)
            {
                GlobalEraManager.CurrentGlobalTurn++;
                GlobalEraManager.Instance.CheckEraChange();
                MarketManager.Instance.CheckMarketRebound();
                UIManager.Instance.RefreshUI();
                if (AccessUtility.GameMode == GameMode.Richest) UIManager.Instance.CheckRichest();
            }
        }

        if (UIManager.Instance != null && UIManager.Instance.btnPlayDie != null)
        {
            // ========================================================
            // ÇOK KRÝTÝK DÜZELTME:
            // GELÝRLERÝ SADECE SIRASI GELEN OYUNCUNUN KENDÝSÝ ÇEKSÝN!
            // ========================================================
            if (Utilities.PlayerIsMe(TurnedOnPlayer))
            {
                if (AccessUtility.GameMode == GameMode.Survivor) UIManager.Instance.CheckSurvivor(TurnedOnPlayer);

                UIManager.Instance.ShowYourTurn();
                UIManager.Instance.btnPlayDie.interactable = true;

                foreach (var land in Lands.Where(land => land != null && land.Estate != null && land.Estate.Owner != null && land.Estate.Owner == TurnedOnPlayer))
                {
                    switch (land.Estate.Type)
                    {
                        case EstateType.FertilizerFactory:
                            TransactionManager.FertilizerFactoryAction((FertilizerFactory)land.Estate);
                            break;
                        case EstateType.GoldRefinery:
                            TransactionManager.GoldRefineryAction((GoldRefinery)land.Estate);
                            break;

                        case EstateType.IronSteelFactory:
                            TransactionManager.IronSteelFactoryAction((IronSteelFactory)land.Estate);
                            break;

                        case EstateType.NuclearReactor:
                            TransactionManager.NuclearReactorAction((NuclearReactor)land.Estate);
                            break;

                        case EstateType.OilRefinery:
                            TransactionManager.OilRefineryAction((OilRefinery)land.Estate);
                            break;

                        case EstateType.ThermalReactor:
                            TransactionManager.ThermalReactorAction((ThermalReactor)land.Estate);
                            break;
                    }
                }

                var goldSum = Lands.Count(l => l.Estate is { Type: EstateType.GoldRefinery, IsActive: true } && Utilities.IsMy(l.Estate)) * Random.Range(1, GoldRefineryMaxGold);
                var curSum = Lands.Count(l => l.Estate is { Type: EstateType.BankBranch } && Utilities.IsMy(l.Estate)) * Random.Range(1, BankBranchMaxCurrency);
                curSum += Lands.Count(l => l.Estate is { Type: EstateType.FinancialCenter } && Utilities.IsMy(l.Estate)) * Random.Range(1, FinancialCenterMaxCurrency);
                if (goldSum > 0) TransactionManager.TakeGoldFromSafe(TurnedOnPlayer, goldSum);
                if (curSum > 0) TransactionManager.TakeCurrencyFromSafe(TurnedOnPlayer, curSum);
            }
            else
            {
                UIManager.Instance.btnPlayDie.interactable = false;
            }
            UIManager.Instance.RefreshUI();
        }
    }
}
