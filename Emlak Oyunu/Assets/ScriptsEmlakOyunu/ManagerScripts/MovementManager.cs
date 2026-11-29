using Photon.Pun;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;

public class MovementManager : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;
    public static MovementManager Instance;
    public float defaultStepDelay = 0.3f;
    private PhotonView pv;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        pv = GetComponent<PhotonView>();
    }

    // Kareye Göre Hareket (Kartlar veya Cezaevi için - Zar sayacý ETKÝLENMEZ)
    public void Move(Player turnedOnPlayer, IPlane endPlane, float stepDelay = 0.3f, bool onlyMove = false)
    {
        var startPlane = turnedOnPlayer.Position.PlacedPlane;

        // Zaten o karedeyse HÝÇBÝR ÞEY YAPMA (StackOverflow'u engelleyen kritik kontrol!)
        if (startPlane.Index == endPlane.Index) return;

        int totalPlanes = AccessUtility.Planes.Count;
        int stepCount = endPlane.Index - startPlane.Index;
        if (stepCount < 0) stepCount += totalPlanes;

        //StartCoroutine(MoveCoroutine(turnedOnPlayer, stepCount, stepDelay, false, onlyMove));
        pv.RPC(nameof(SendMoveRPC), RpcTarget.All, turnedOnPlayer.Index, stepCount, stepDelay, false, onlyMove);
    }

    // Zara Göre Hareket (Normal Zar Atýþý - Çift zar kontrolü YAPILIR)
    public void Move(Player turnedOnPlayer, int dieValue, float stepDelay = 0.3f,bool onlyMove = false)
    {
        if (dieValue == 0) return;

        //StartCoroutine(MoveCoroutine(turnedOnPlayer, dieValue, stepDelay, true,onlyMove));
        pv.RPC(nameof(SendMoveRPC), RpcTarget.All, turnedOnPlayer.Index, dieValue, stepDelay, true,onlyMove);
    }

    [PunRPC]
    public void SendMoveRPC(int playerIndex, int stepCount, float stepDelay, bool isDiceMove, bool onlyMove)
    {
        var player = AccessUtility.PlayerList.Find(p => p.Index == playerIndex);
        if (player != null)
        {
            StartCoroutine(MoveCoroutine(player, stepCount, stepDelay, isDiceMove, onlyMove));
        }
        return;
    }

    public IEnumerator MoveCoroutine(Player turnedOnPlayer, int stepCount, float stepDelay, bool isDiceMove, bool onlyMove = false)
    {
        var startPlane = turnedOnPlayer.Position.PlacedPlane;
        IPlane endPlane = startPlane;

        // ÝLERÝ HAREKET
        if (stepCount > 0)
        {
            for (int i = 0; i < stepCount; i++)
            {
                endPlane = startPlane.Index == 39 ? AccessUtility.Planes[0] : AccessUtility.Planes[startPlane.Index + 1];

                // Baþlangýçtan geçiþ parasý
                if (startPlane.Index == 39 && Utilities.PlayerIsMe(turnedOnPlayer))
                {
                    if (!onlyMove) TransactionManager.TakeMoneyFromSafe(turnedOnPlayer, AccessUtility.PassToStartMoney);
                }

                MoveOnePlane(startPlane, endPlane, turnedOnPlayer);
                yield return new WaitForSeconds(stepDelay);
                startPlane = endPlane;
            }
        }
        // GERÝ HAREKET
        else if (stepCount < 0)
        {
            for (int i = 0; i < -stepCount; i++)
            {
                endPlane = startPlane.Index == 0 ? AccessUtility.Planes[39] : AccessUtility.Planes[startPlane.Index - 1];

                // Baþlangýçtan geçiþ parasý
                if (startPlane.Index == 1 && Utilities.PlayerIsMe(turnedOnPlayer))
                {
                    if (!onlyMove) TransactionManager.TakeMoneyFromSafe(turnedOnPlayer, AccessUtility.PassToStartMoney);
                }

                MoveOnePlane(startPlane, endPlane, turnedOnPlayer);
                yield return new WaitForSeconds(stepDelay);
                startPlane = endPlane;
            }
        }

        // KRÝTÝK: Kurallarý ve sýra deðiþimini SADECE hamleyi yapan oyuncu çalýþtýrýr!
        // Diðer oyuncu sadece izleyicidir, RPC ping-pong'u böylece engellenir.
        if (Utilities.PlayerIsMe(turnedOnPlayer))
        {
            if (isDiceMove)
            {
                bool isDouble = DieManager.Instance.DIE1 == DieManager.Instance.DIE2;
                if (isDouble) DieManager.Instance.CoupleDieCount++;
                else DieManager.Instance.CoupleDieCount = 0;

                // 3 Kez üst üste çift attýysa Cezaevine (32)
                if (DieManager.Instance.CoupleDieCount >= 3)
                {
                    Utilities.SpecialNotification($"{turnedOnPlayer.Name} üst üste 3 kez çift zar attý. Ceazevi'ne gidiyor.", 3f);
                    DieManager.Instance.CoupleDieCount = 0;
                    Move(turnedOnPlayer, AccessUtility.Planes[32], AccessUtility.FastStepDelay);
                    TurnManager.Instance.SwitchTurn();
                    yield break;
                }
                else if (isDouble)
                {
                    // ÇÝFT ATTI! Sýra onda kalmaya devam ediyor, zar butonunu tekrar aç:
                    UIManager.Instance.btnPlayDie.interactable = true;
                }
            }

            // Karenin Aksiyonunu Tetikle
            if (!onlyMove) endPlane.HoverAction();
        }
    }
    private void Update()
    {
        //Debug.Log(AccessUtility.Planes.First(p => p.HoveredPlayer != null).Name);
        //Debug.Log(AccessUtility.Planes.First(p => p.HoveredPlayer != null).Index);
    }
    private void MoveOnePlane(IPlane startPlane, IPlane endPlane, Player player)
    {
        startPlane.HoveredPlayer = null;
        startPlane.TurnedOnPlayers.Remove(player);
        endPlane.HoveredPlayer = player;
        endPlane.TurnedOnPlayers.Add(player);
        Debug.Log(endPlane.HoveredPlayer.Name);
        for (int i = 0; i < 8; i++)
        {
            var placement = endPlane.GameObject.transform.GetChild(i + 2);

            if (placement.childCount == 0)
            {
                player.Position.PlacedPlane = endPlane;
                player.Position.PositionOnPlane = i;
                player.PieceObject.transform.SetParent(placement);
                player.PieceObject.transform.localPosition = Vector3.up;
                break;
            }
        }
    }
}