//using Photon.Pun;
//using System.Collections;
//using TMPro;
//using UnityEngine;

//public class Timer : MonoBehaviourPunCallbacks
//{
//    public static Timer Instance;

//    [Header("UI Elements")]
//    public TextMeshProUGUI mytimerText;
//    public TextMeshProUGUI opTimerText;

//    public int Time;
//    public int TimeIncrement;

//    public string MyUserName;
//    public string OpponentUserName;

//    private int myTime;
//    private int opponentTime;

//    private Coroutine activeTimerCoroutine;
//    private int currentTurnActorNumber;

//    void Awake()
//    {
//        if (Instance == null) Instance = this;
//        else Destroy(gameObject);
//    }

//    public void InitializeTimers()
//    {
//        myTime = Time;
//        opponentTime = Time;

//        UpdateTimerDisplay(mytimerText, myTime);
//        UpdateTimerDisplay(opTimerText, opponentTime);
//    }

//    public void StartFirstTurn()
//    {
//        if (!GameManager.Instance.IsWhitePlayer) return; 
//        photonView.RPC(
//    "RPC_SetTurn",
//    RpcTarget.All,
//    PhotonNetwork.LocalPlayer.ActorNumber, // hamleyi yapan
//    PhotonNetwork.PlayerListOthers[0].ActorNumber,// sýra geçen
//    PhotonNetwork.LocalPlayer.ActorNumber,
//    myTime,
//    PhotonNetwork.PlayerListOthers[0].ActorNumber,
//    opponentTime
//);
//    }

//    public void SwitchTurn()
//    {
//        if (PhotonNetwork.LocalPlayer.ActorNumber != currentTurnActorNumber) return;

//        if (PhotonNetwork.PlayerListOthers.Length > 0)
//        {
//            photonView.RPC(
//    "RPC_SetTurn",
//    RpcTarget.All,
//    PhotonNetwork.LocalPlayer.ActorNumber, // hamleyi yapan
//    PhotonNetwork.PlayerListOthers[0].ActorNumber,// sýra geçen
//    PhotonNetwork.LocalPlayer.ActorNumber,
//    myTime,
//    PhotonNetwork.PlayerListOthers[0].ActorNumber,
//    opponentTime
//);
//        }
//    }

//    //[PunRPC]
//    //private void RPC_SetTurn(int newActivePlayerActorNumber, int player1Time, int player2Time)
//    //{
//    //    if(GameManager.Instance.IsWhitePlayer) player1Time += TimeIncrement;
//    //    else player2Time += TimeIncrement;  

//    //    if (GameManager.Instance.IsWhitePlayer)
//    //    {
//    //        myTime = player1Time;
//    //        opponentTime = player2Time;
//    //    }
//    //    else
//    //    {
//    //        myTime = player2Time;
//    //        opponentTime = player1Time;
//    //    }

//    //    UpdateTimerDisplay(mytimerText, myTime);
//    //    UpdateTimerDisplay(opTimerText, opponentTime);

//    //    currentTurnActorNumber = newActivePlayerActorNumber;

//    //    if (activeTimerCoroutine != null)
//    //    {
//    //        StopCoroutine(activeTimerCoroutine);
//    //        activeTimerCoroutine = null;
//    //    }

//    //    bool isMyTurnNow = newActivePlayerActorNumber == PhotonNetwork.LocalPlayer.ActorNumber;
//    //    StartTimer(isMyTurnNow);
//    //}

//    [PunRPC]
//    private void RPC_SetTurn(int previousPlayerActorNumber, int newActivePlayerActorNumber, int player1ActorNumber, int player1Time, int player2ActorNumber, int player2Time)
//    {
//        // Hamleyi yapan oyuncuya increment ekle
//        if (previousPlayerActorNumber == player1ActorNumber)
//        {
//            player1Time += TimeIncrement;
//        }
//        else if (previousPlayerActorNumber == player2ActorNumber)
//        {
//            player2Time += TimeIncrement;
//        }

//        bool isPlayer1 = PhotonNetwork.LocalPlayer.ActorNumber == player1ActorNumber;

//        if (isPlayer1)
//        {
//            myTime = player1Time;
//            opponentTime = player2Time;
//        }
//        else
//        {
//            myTime = player2Time;
//            opponentTime = player1Time;
//        }

//        UpdateTimerDisplay(mytimerText, myTime);
//        UpdateTimerDisplay(opTimerText, opponentTime);

//        currentTurnActorNumber = newActivePlayerActorNumber;

//        if (activeTimerCoroutine != null)
//        {
//            StopCoroutine(activeTimerCoroutine);
//            activeTimerCoroutine = null;
//        }

//        bool isMyTurnNow = newActivePlayerActorNumber == PhotonNetwork.LocalPlayer.ActorNumber;
//        StartTimer(isMyTurnNow);
//    }

//    private void StartTimer(bool isMyTurn)
//    {
//        activeTimerCoroutine = StartCoroutine(ReduceTime(isMyTurn));
//    }

//    private IEnumerator ReduceTime(bool isMyTimer)
//    {

//        while (true)
//        {
//            yield return new WaitForSeconds(1f);

//            if (isMyTimer)
//            {
//                myTime--;
//                UpdateTimerDisplay(mytimerText, myTime);
//                if (myTime <= 0) break;
//            }
//            else
//            {
//                opponentTime--;
//                UpdateTimerDisplay(opTimerText, opponentTime);
//                if (opponentTime <= 0) break;
//            }
//        }

//        if (GameManager.Instance.IsWhitePlayer)
//        {
//            string winnerNickName = isMyTimer ? PhotonNetwork.PlayerListOthers[0].NickName : PhotonNetwork.LocalPlayer.NickName;
//            photonView.RPC("RPC_SendEndGame", RpcTarget.All, GameState.TimeOver, "Time Is Over! Winner is\n" + winnerNickName);
//        }
//    }

//    [PunRPC]
//    public void RPC_SendEndGame(GameState cause, string wintext)
//    {
//        if (activeTimerCoroutine != null)
//        {
//            StopCoroutine(activeTimerCoroutine);
//        }
//        GameManager.Instance.EndGame(cause, wintext);
//    }

//    private void UpdateTimerDisplay(TextMeshProUGUI timerText, int time)
//    {
//        if (time <= 0) time = 0;

//        if (time > 1800) timerText.color = new Color(0f, 0.9f, 0f);
//        else if (time > 600) timerText.color = new Color(0.8f, 0.8f, 0f);
//        else if (time > 300) timerText.color = new Color(1f, 0.6f, 0f);
//        else timerText.color = new Color(0.7f, 0f, 0f);

//        var hour = time / 3600;
//        var min = (time % 3600) / 60;
//        var sec = time % 60;

//        timerText.text = $"{hour:D2}:{min:D2}:{sec:D2}";
//    }
//}

using Assets.Scripts;
using Photon.Pun;
using System.Collections;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviourPun
{
    public static Timer Instance;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI myTimerText;
    [SerializeField] private TextMeshProUGUI opponentTimerText;

    [Header("Settings")]
    public int Time;
    public int TimeIncrement;

    private int myTime;
    private int opponentTime;

    private int currentTurnActor;

    private Coroutine timerRoutine;

    //public string MyUserName;
    //public string OpponentUserName;

    private int myActor;
    private int opponentActor;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    public void Initialize()
    {
        myActor = PhotonNetwork.LocalPlayer.ActorNumber;
        opponentActor = PhotonNetwork.PlayerListOthers[0].ActorNumber;

        myTime = Time;
        opponentTime = Time;

        RefreshUI();
    }
    public void StartFirstTurn()
    {
        // Beyaz oyuncu çaðýrmalý
        if (!GameManager.Instance.IsWhitePlayer)
            return;

        photonView.RPC(
            nameof(RPC_StartFirstTurn),
            RpcTarget.All,
            PhotonNetwork.LocalPlayer.ActorNumber);
    }

    [PunRPC]
    private void RPC_StartFirstTurn(int firstActor)
    {
        currentTurnActor = firstActor;

        if (timerRoutine != null)
            StopCoroutine(timerRoutine);

        timerRoutine = StartCoroutine(RunTimer(firstActor == myActor));
    }

    public void SwitchTurn()
    {
        if (currentTurnActor != myActor)
            return;

        photonView.RPC(
            nameof(RPC_SetTurn),
            RpcTarget.All,
            myActor,
            opponentActor,
            myTime);
    }

    [PunRPC]
    private void RPC_SetTurn(int previousActor, int nextActor, int remainingTime)
    {
        // Hamleyi yapan oyuncunun süresini güncelle
        if (previousActor == myActor)
        {
            myTime = remainingTime + TimeIncrement;
        }
        else
        {
            opponentTime = remainingTime + TimeIncrement;
        }

        RefreshUI();

        currentTurnActor = nextActor;

        if (timerRoutine != null)
            StopCoroutine(timerRoutine);

        timerRoutine = StartCoroutine(RunTimer(nextActor == myActor));
    }
    private IEnumerator RunTimer(bool isMyTimer)
    {
        WaitForSeconds wait = new WaitForSeconds(1f);

        while (true)
        {
            yield return wait;

            if (isMyTimer)
            {
                myTime--;

                if (myTime < 0)
                    myTime = 0;
            }
            else
            {
                opponentTime--;

                if (opponentTime < 0)
                    opponentTime = 0;
            }

            RefreshUI();

            if (isMyTimer && myTime == 0)
            {
                if (MoveGen.IsDrawByInsufficientMaterial())
                {
                    GameManager.Instance.EndGame(GameState.DrawInsufficientMaterial, 0);
                    photonView.RPC(nameof(RPC_SendEndGame), RpcTarget.Others, GameState.DrawInsufficientMaterial, 0);
                }
                else
                {
                    GameManager.Instance.EndGame(GameState.WinTimeout, 2);
                    photonView.RPC(nameof(RPC_SendEndGame), RpcTarget.Others, GameState.WinTimeout, 1);
                }

                yield break;
            }

            if (!isMyTimer && opponentTime == 0)
            {
                yield break;
            }
        }
    }

    [PunRPC]
    private void RPC_SendEndGame(GameState cause, int winner)
    {
        if (timerRoutine != null)
            StopCoroutine(timerRoutine);

        GameManager.Instance.EndGame(cause, winner);
    }

    private void RefreshUI()
    {
        UpdateTimerDisplay(myTimerText, myTime);
        UpdateTimerDisplay(opponentTimerText, opponentTime);
    }

    private void UpdateTimerDisplay(TextMeshProUGUI text, int seconds)
    {
        seconds = Mathf.Max(0, seconds);

        if (seconds > 600)
            text.color = Color.green;
        else if (seconds > 300)
            text.color = Color.yellow;
        else if (seconds > 60)
            text.color = new Color(1f, .6f, 0f);
        else
            text.color = new Color(.8f, 0f, 0f);

        int hour = seconds / 3600;
        int min = (seconds % 3600) / 60;
        int sec = seconds % 60;

        text.text = $"{hour:D2}:{min:D2}:{sec:D2}";
    }
}