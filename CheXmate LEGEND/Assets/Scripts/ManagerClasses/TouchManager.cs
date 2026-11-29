using Assets.Scripts;
using Photon.Pun;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEditor.Embree;
using UnityEngine;
using UnityEngine.UI;
using static Assets.Scripts.MoveMethods;
using static TouchManager;

public class TouchManager : MonoBehaviour
{
    public float moveDuration = 1f;
    public static TouchManager Instance;
    private bool isOnline;
    private int aiDepth;
    private int aiPersonality;
    private int randomizeValue;
    PhotonView pv;

    private List<MovementInfo> Movements = new();
    private int MovementHistoryIndex;
    [SerializeField] public Button btnUndo;
    [SerializeField] public Button btnRedo;
    public bool isRedoing = false; 
    public bool isUndoing = false;
    public bool touched;

    private GameObject wRookPrefab;
    private GameObject bRookPrefab;
    private GameObject wBishopPrefab;
    private GameObject bBishopPrefab;
    private GameObject wKnightPrefab;
    private GameObject bKnightPrefab;
    private GameObject wQueenPrefab;
    private GameObject bQueenPrefab;
    private GameObject wPawnPrefab;
    private GameObject bPawnPrefab;

    private void Awake()
    {
        pv = GetComponent<PhotonView>();
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        wRookPrefab = Resources.Load<GameObject>($"Prefabs/wRook");
        wBishopPrefab = Resources.Load<GameObject>($"Prefabs/wBishop");
        wKnightPrefab = Resources.Load<GameObject>($"Prefabs/wKnight");
        wQueenPrefab = Resources.Load<GameObject>($"Prefabs/wQueen");
        bRookPrefab = Resources.Load<GameObject>($"Prefabs/bRook");
        bBishopPrefab = Resources.Load<GameObject>($"Prefabs/bBishop");
        bKnightPrefab = Resources.Load<GameObject>($"Prefabs/bKnight");
        bQueenPrefab = Resources.Load<GameObject>($"Prefabs/bQueen");
        wPawnPrefab = Resources.Load<GameObject>($"Prefabs/wPawn");
        bPawnPrefab = Resources.Load<GameObject>($"Prefabs/bPawn");
    }

    private void Start()
    {
        isOnline = Convert.ToBoolean(PlayerPrefs.GetInt("isonline"));
        aiDepth = PlayerPrefs.GetInt("aiDepth");
        aiPersonality = PlayerPrefs.GetInt("aiPersonality");
        // RANDOMIZER
        var randomizeBoundary = MoveGen.GetRandomizerMaxValue(aiDepth);
        var randomizeValue = UnityEngine.Random.Range(-randomizeBoundary, randomizeBoundary + 1);
        // --- ÝLK HAMLE KONTROLÜ (RENGÝMÝZ SÝYAHSA AI'I HEMEN TETÝKLE!) ---
        if (!isOnline && !GameManager.Instance.PlayerIsWhite) // Biz Siyahsak
        {
            GameManager.Instance.IsWhitePlayer = true; // Beyaz baþlar
            GameManager.Instance.TurnAtAI = true; // Sýra yapay zekadadýr
            AIMove(); // AI ilk hamleyi (Beyaz olarak) yapsýn!
        }

        touched = false;
        MovementHistoryIndex = -1;
    }

    private void Update()
    {
        if (Input.touchCount == 0)
        {
            touched = false;
            return;
        }

        if (touched)
            return;

        touched = true;

        if (Input.touchCount > 0)
        {
            bool isMyTurnOffline = (GameManager.Instance.IsWhitePlayer == GameManager.Instance.PlayerIsWhite);
            if ((isOnline && IsMyTurn()) || (!isOnline && isMyTurnOffline && !GameManager.Instance.TurnAtAI))
            {
                btnRedo.interactable = true;
                btnUndo.interactable = true;
                tg_Pieces(false, false);
                tg_Pieces(true, true);

                MoveType moveType;

                Ray ray = Camera.main.ScreenPointToRay(Input.GetTouch(0).position);
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit))
                {
                    var hitted = hit.collider.gameObject;

                    if (hitted.CompareTag("piece"))
                    {
                        var ipiece = hitted.GetComponent<IPiece>();
                        ipiece.ShowOptionTiles();
                        UIManager.Instance.AssertIfHasNoOps(Utilities.GetPieceVBValue(ipiece.Name), isOnline);
                        PlayerPrefs.SetInt("pieceTile", Utilities.GetTileIndexVBValue(ipiece.CurrentTile.name));
                    }
                    else if (hitted.CompareTag("tile"))
                    {
                        var tileColor = hitted.GetComponent<Renderer>().material.color;
                        var tile1 = Utilities.GetTile(PlayerPrefs.GetInt("pieceTile"));
                        var tile2 = hitted.GetComponent<Tile>();

                        if (!Utilities.AreColorsSimilar(tileColor, Color.white))
                        {
                            HideAllTiles();
                            tg_Pieces(true, false);

                            if (!isOnline)
                            {
                                GameManager.Instance.TurnAtAI = true;
                                GameManager.Instance.IsWhitePlayer = !GameManager.Instance.IsWhitePlayer; // Sadece offline'da IsWhitePlayer'ý deðiþtir
                            }

                            if (Utilities.AreColorsSimilar(tileColor, Color.green) || Utilities.AreColorsSimilar(tileColor, Color.red)
                                || Utilities.AreColorsSimilar(tileColor, Color.yellow) || Utilities.AreColorsSimilar(tileColor, Color.cyan))
                            {
                                if (Utilities.AreColorsSimilar(tileColor, Color.yellow))
                                {
                                    PlayerPrefs.SetInt("peCapPiece", tile2.CurrentPiece != null ? Utilities.GetPieceVBValue(tile2.CurrentPiece.name) : 0);
                                    PlayerPrefs.SetInt("petile1", tile1.Index);
                                    PlayerPrefs.SetInt("petile2", tile2.Index);
                                    tg_Pieces(true, false);
                                    UIManager.Instance.ShowPEPanel();
                                    return;
                                }
                                else if (Utilities.AreColorsSimilar(tileColor, Color.cyan))
                                {
                                    var en = GameManager.Instance.VB[tile1.Index] > 0 ? -1 : 1;
                                    tile1.MoveToTarget(tile2, MoveType.enPassant);
                                    StartCoroutine(WaitAndProceed(() =>
                                    {
                                        Destroy(Utilities.GetTile(tile2.Index - 8 * en).transform.GetChild(0).gameObject);
                                        GameManager.Instance.VB[tile2.Index - 8 * en] = 0;
                                    }, moveDuration - 0.2f));

                                    if (isOnline) pv.RPC(nameof(SendEnPassantMove), RpcTarget.Others, tile1.Index, tile2.Index);

                                    if (isOnline)
                                    {
                                        StartCoroutine(WaitAndProceed(() =>
                                        {
                                            pv.RPC(nameof(ChangeTurn), RpcTarget.All);
                                        }, moveDuration + 0.1f));
                                    }

                                    if (!isOnline)
                                    {
                                        // Eðer yeni geçen sýra, oyuncunun rengine (PlayerIsWhite) eþit DEÐÝLSE, demek ki sýra AI'dadýr!
                                        if (GameManager.Instance.IsWhitePlayer != GameManager.Instance.PlayerIsWhite)
                                        {
                                            GameManager.Instance.TurnAtAI = true;
                                            StartCoroutine(WaitAndProceed(() =>
                                            {
                                                AIMove();
                                            }, moveDuration + 0.1f));
                                        }
                                    }
                                    return;
                                }
                                tile1.MoveToTarget(tile2, tile2.CurrentPiece == null ? MoveType.None : MoveType.Capture);
                                if (isOnline) pv.RPC(nameof(SendMove), RpcTarget.Others, tile1.Index, tile2.Index,false);
                            }
                            else if (Utilities.AreColorsSimilar(tileColor, Color.blue))
                            {
                                if (tile2.Index == 58) { Rok(60, 58, 56, 59, MoveType.wlRok); }
                                else if (tile2.Index == 62) { Rok(60, 62, 63, 61, MoveType.wsRok); }
                                else if (tile2.Index == 6) { Rok(4, 6, 7, 5, MoveType.bsRok); }
                                else if (tile2.Index == 2) { Rok(4, 2, 0, 3, MoveType.blRok); }
                            }

                            if (isOnline)
                            {
                                StartCoroutine(WaitAndProceed(() =>
                                {
                                    pv.RPC(nameof(ChangeTurn), RpcTarget.All);
                                }, moveDuration + 0.1f));
                            }

                            if (!isOnline)
                            {
                                // Eðer yeni geçen sýra, oyuncunun rengine (PlayerIsWhite) eþit DEÐÝLSE, demek ki sýra AI'dadýr!
                                if (GameManager.Instance.IsWhitePlayer != GameManager.Instance.PlayerIsWhite)
                                {
                                    GameManager.Instance.TurnAtAI = true;
                                    StartCoroutine(WaitAndProceed(() =>
                                    {
                                        AIMove();
                                    }, moveDuration + 0.1f));
                                }
                            }
                        }
                    }
                }
                else
                    HideAllTiles();
            }

        }
    }


    IEnumerator WaitAndProceed(Action action, float time = 1f)
    {
        yield return new WaitForSeconds(time);
        action?.Invoke();
    }

    public void tg_Pieces(bool piecesAreMy, bool isActive)
    {
        string en = GameManager.Instance.IsWhitePlayer ? "b" : "w";
        if (piecesAreMy) en = en == "b" ? "w" : "b";
        var opPieces = GameObject.FindGameObjectsWithTag("piece").Where(p => p.name.StartsWith(en));
        foreach (var op in opPieces)
            op.layer = isActive ? 0 : 2;
    }


    private bool IsMyTurn() => GameManager.Instance.IsWhitePlayer ? GameManager.Instance.WhiteTurn : GameManager.Instance.BlackTurn;

    public void PEButtonOnclick(string type)
    {
        var tile1 = PlayerPrefs.GetInt("petile1");
        var tile2 = PlayerPrefs.GetInt("petile2");
        var t1 = Utilities.GetTile(tile1);
        var t2 = Utilities.GetTile(tile2);
        var sep = GameManager.Instance.VB[tile1] > 0 ? "w" : "b";

        UIManager.Instance.HidePEPanel();
        Destroy(t1.gameObject.transform.GetChild(0).gameObject);
        StartCoroutine(WaitAndProceedFrame(() =>
        {
            var newPieceName = InstantiatePEPiece(sep + type, tile1);
            var movetype = t2.CurrentPiece == null ? MoveType.PEGo : MoveType.PECapture;
            t1.MoveToTarget(t2, movetype, exchangedPieceName: newPieceName);
        }));

        if (isOnline)
        {
            pv.RPC(nameof(SendPEMove), RpcTarget.Others, tile1, tile2, sep + type);
            StartCoroutine(WaitAndProceed(() =>
            {
                pv.RPC(nameof(ChangeTurn), RpcTarget.All);
            }, moveDuration + 0.1f));
        }


        if (!isOnline)
        {
            // Eðer yeni geçen sýra, oyuncunun rengine (PlayerIsWhite) eþit DEÐÝLSE, demek ki sýra AI'dadýr!
            if (GameManager.Instance.IsWhitePlayer != GameManager.Instance.PlayerIsWhite)
            {
                GameManager.Instance.TurnAtAI = true;
                StartCoroutine(WaitAndProceed(() =>
                {
                    AIMove();
                }, moveDuration + 0.1f));
            }
        }
    }

    public void AIMove()
    {
        if (aiDepth >= 5)
        {
            UIManager.Instance.StartAIThinkingInfo();
        }
        MoveGen.RecordBoardState(GameManager.Instance.VB);
        StartCoroutine(CalculateAIMoveCoroutine());
    }

    private IEnumerator CalculateAIMoveCoroutine()
    {
        yield return null; // 1 kare bekle

        MoveGen.CacheEnPassantStatus();
        // Yapay zekayý arka planda (Task) çalýþtýrýyoruz (Unity'yi dondurmaz, Photon pinglemesini kesmez)
        Task<Option?> aiTask = Task.Run(() =>
        {
            return MoveGen.GetBestMove(aiDepth, aiPersonality, randomizeValue);
        });

        while (!aiTask.IsCompleted)
        {
            yield return null; // Arama bitene kadar her kare yield ederek Photon'un baðlantýsýný koruyoruz
        }

        Option? bestMove = aiTask.Result;

        if (bestMove.HasValue)
        {
            var option = bestMove.Value;
            var t1 = Utilities.GetTile(option.Tile1);
            var t2 = Utilities.GetTile(option.Tile2);
            if (option.MoveType == MoveType.PEGo || option.MoveType == MoveType.PECapture)
            {
                var sep = option.Piece > 0 ? "w" : "b";
                Destroy(t1.gameObject.transform.GetChild(0).gameObject);
                StartCoroutine(WaitAndProceedFrame(() =>
                {
                    var newPieceName = InstantiatePEPiece(sep + "Queen", option.Tile1);
                    t1.MoveToTarget(t2, option.MoveType, exchangedPieceName: newPieceName);
                }));
            }
            else if (option.MoveType == MoveType.enPassant)
            {
                var en = GameManager.Instance.VB[option.Tile1] > 0 ? -1 : 1;
                t1.MoveToTarget(t2, option.MoveType);
                StartCoroutine(WaitAndProceed(() =>
                {
                    Destroy(Utilities.GetTile(option.Tile2 - 8 * en).transform.GetChild(0).gameObject);
                    GameManager.Instance.VB[option.Tile2 - 8 * en] = 0;
                }, moveDuration - 0.2f));
            }
            else if (option.MoveType == MoveType.wsRok)
            {
                Rok(60, 62, 63, 61, option.MoveType); // Beyaz Kýsa Rok (Þah 60->62, Kale 63->61)
            }
            else if (option.MoveType == MoveType.wlRok)
            {
                Rok(60, 58, 56, 59, option.MoveType); // Beyaz Uzun Rok (Þah 60->58, Kale 56->59)
            }
            else if (option.MoveType == MoveType.bsRok)
            {
                Rok(4, 6, 7, 5, option.MoveType);     // Siyah Kýsa Rok (Þah 4->6, Kale 7->5)
            }
            else if (option.MoveType == MoveType.blRok)
            {
                Rok(4, 2, 0, 3, option.MoveType);     // Siyah Uzun Rok (Þah 4->2, Kale 0->3)
            }
            else t1.MoveToTarget(t2, option.MoveType);

            GameManager.Instance.TurnAtAI = false;
            GameManager.Instance.IsWhitePlayer = !GameManager.Instance.IsWhitePlayer; // Hamleden sonra sýrayý insana geri ver
            UIManager.Instance.aithinkingtext.text = string.Empty;

            StartCoroutine(WaitAndProceed(() =>
            {
                MoveGen.RecordBoardState(GameManager.Instance.VB);
                CheckGame();
            }, moveDuration + 0.1f));
        }
        else
        {
            CheckGame();
        }
    }

    private string InstantiatePEPiece(string prefName, int tile2Index)
    {
        var preflist = new List<GameObject> { wRookPrefab, bRookPrefab, wBishopPrefab, bBishopPrefab, wKnightPrefab, bKnightPrefab, wQueenPrefab, bQueenPrefab };
        var pref = preflist.FirstOrDefault(p => prefName.Contains(p.name));
        var piece = Instantiate(pref);
        var count = GameObject.FindGameObjectsWithTag("piece").Where(p => p.name.Contains(prefName)).ToList().Count;
        var newPieceName = prefName + count.ToString();
        piece.name = newPieceName;
        piece.GetComponent<IPiece>().Name = newPieceName;
        var t2 = Utilities.GetTile(tile2Index);
        piece.transform.SetParent(t2.transform, true);
        piece.transform.localPosition = Vector3.zero + new Vector3(0, -17f, 0);
        piece.GetComponent<IPiece>().CurrentTile = t2.gameObject;
        t2.CurrentPiece = piece;
        GameManager.Instance.VB[t2.Index] = Utilities.GetPieceVBValue(newPieceName);
        return newPieceName;
    }

    [PunRPC]
    public void ChangeTurn()
    {
        HideAllTiles();
        GameManager.Instance.WhiteTurn = !GameManager.Instance.WhiteTurn;
        GameManager.Instance.BlackTurn = !GameManager.Instance.BlackTurn;
        var myturn = GameManager.Instance.IsWhitePlayer ? GameManager.Instance.WhiteTurn : GameManager.Instance.BlackTurn;
        UIManager.Instance.UpdateTurnText(myturn);
        if (myturn)
        {
            CheckGame();
        }
        if (GameManager.Instance.TimeLimit > 0) Timer.Instance.SwitchTurn();
    }

    private void CheckGame()
    {
        int frkt;
        int winner;
        frkt = GameManager.Instance.IsWhitePlayer ? GameManager.Instance.wKingTileIndex : GameManager.Instance.bKingTileIndex;
        if (isOnline) winner = 2;
        else winner = GameManager.Instance.TurnAtAI ? 1 : 2;
        AssertIfKingThreat(frkt);
        if (CheckTheGame.AmIMate(frkt, GameState.WinCheckmate))
        {
            if (isOnline)
            {
                EndGame(GameState.WinCheckmate, 2);
                pv.RPC(nameof(EndGame), RpcTarget.Others, GameState.WinCheckmate, 1);
            }
            else GameManager.Instance.EndGame(GameState.WinCheckmate, winner);
        }
        else if (CheckTheGame.AmIMate(frkt, GameState.DrawStalemate))
        {
            if (isOnline) pv.RPC(nameof(EndGame), RpcTarget.All, GameState.DrawStalemate, 0);
            else GameManager.Instance.EndGame(GameState.DrawStalemate, 0);
        }
        else if (MoveGen.IsGameDrawnByRepetition())
        {
            if (isOnline) pv.RPC(nameof(EndGame), RpcTarget.All, GameState.DrawRepetition, 0);
            else GameManager.Instance.EndGame(GameState.DrawRepetition, 0);
        }
        else if (GameManager.Instance.move50counter >= 50)
        {
            if (isOnline) pv.RPC(nameof(EndGame), RpcTarget.All, GameState.DrawMove50Rule, 0);
            else GameManager.Instance.EndGame(GameState.DrawMove50Rule, 0);
        }
        else if (MoveGen.IsDrawByInsufficientMaterial())
        {
            if (isOnline) pv.RPC(nameof(EndGame), RpcTarget.All, GameState.DrawInsufficientMaterial, 0);
            else GameManager.Instance.EndGame(GameState.DrawInsufficientMaterial, 0);
        }
    }

    public void Resignation()
    {
        if (isOnline)
        {
            EndGame(GameState.WinResignation, 2);
            pv.RPC(nameof(EndGame), RpcTarget.Others, GameState.WinResignation, 1);
        }
        else GameManager.Instance.EndGame(GameState.WinResignation, 2);
    }
    public void AcceptAgreement()
    {
        if (isOnline)
        {
            GameManager.Instance.gameState = GameState.DrawAgreement;
            pv.RPC(nameof(EndGame), RpcTarget.All, GameState.DrawAgreement, 0);
        }
    }
    public void RejectAgreement()
    {
        UIManager.Instance.HideAgreementPanel();
        pv.RPC(nameof(SendRejectAgreement), RpcTarget.Others);
    }

    [PunRPC]
    public void SendRejectAgreement()
    {
        UIManager.Instance.ShowInfoNotification("Agreement offer rejected!", 3f);
    }

    [PunRPC]
    public void SendMove(int tile1, int tile2, bool isUndoOrRedo = false)
    {
        var t1 = Utilities.GetTile(tile1);
        var t2 = Utilities.GetTile(tile2);
        t1.MoveToTarget(t2, t2.CurrentPiece == null ? MoveType.None : MoveType.Capture, isUndoOrRedo: isUndoOrRedo);
    }

    [PunRPC]
    public void SendEnPassantMove(int tile1, int tile2)
    {
        var en = GameManager.Instance.VB[tile1] > 0 ? -1 : 1;
        var t1 = Utilities.GetTile(tile1);
        var t2 = Utilities.GetTile(tile2);
        t1.MoveToTarget(t2, MoveType.enPassant);
        StartCoroutine(WaitAndProceed(() =>
        {
            Destroy(Utilities.GetTile(tile2 - 8 * en).transform.GetChild(0).gameObject);
            GameManager.Instance.VB[tile2 - 8 * en] = 0;
        }, moveDuration - 0.2f));
    }

    [PunRPC]
    public void EndGame(GameState cause, int winner) => GameManager.Instance.EndGame(cause, winner);

    [PunRPC]
    public void SendPEMove(int tile1, int tile2, string type)
    {
        var t1 = Utilities.GetTile(tile1);
        var t2 = Utilities.GetTile(tile2);
        Destroy(t1.gameObject.transform.GetChild(0).gameObject);
        StartCoroutine(WaitAndProceedFrame(() =>
        {
            var newPieceName = InstantiatePEPiece(type, tile1);
            var movetype = t2.CurrentPiece == null ? MoveType.PEGo : MoveType.PECapture;
            t1.MoveToTarget(t2, movetype, exchangedPieceName: newPieceName);
        }));
    }

    public void AssertIfKingThreat(int kt)
    {
        if (!UIManager.Instance.anim_check) return;
        if (KingThreatMethods.KingThreat(kt, KingThreatMethods.NewVB())) UIManager.Instance.ShowCheckText();
    }

    private void Rok(int ksource, int ktarget, int rsource, int rtarget, MoveType moveType, bool isUndoOrRedo = false)
    {
        var ks = Utilities.GetTile(ksource);
        var kt = Utilities.GetTile(ktarget);
        var rs = Utilities.GetTile(rsource);
        var rt = Utilities.GetTile(rtarget);
        ks.MoveToTarget(kt, moveType, isUndoOrRedo: isUndoOrRedo);
        rs.MoveToTarget(rt, moveType, isUndoOrRedo: isUndoOrRedo);
        if (isOnline) pv.RPC(nameof(SendMove), RpcTarget.Others, ksource, ktarget,isUndoOrRedo);
        if (isOnline) pv.RPC(nameof(SendMove), RpcTarget.Others, rsource, rtarget,isUndoOrRedo);
    }

    IEnumerator WaitAndProceedFrame(Action action)
    {
        yield return new WaitForEndOfFrame();
        yield return null;
        action?.Invoke();
    }

    ///////////////////////////////////MY MOVE UNDO REDO SYSTEM///////////////////////////////////////////

    public void RecordMovementToHistory(MoveType moveType, string movingPiece, string capturedPiece, string exchangedPiece, int tile1, int tile2, GeneralGameVariables generalGameVariables)
    {
        if (MovementHistoryIndex < Movements.Count - 1)
        {
            Movements.RemoveRange(MovementHistoryIndex + 1, Movements.Count - (MovementHistoryIndex + 1));
        }
        Movements.Add(new MovementInfo
        {
            MovingPiece = movingPiece,
            CapturedPiece = capturedPiece,
            ExchangedPiece = exchangedPiece,
            MoveType = moveType,
            Tile1 = tile1,
            Tile2 = tile2,
            GeneralGameVariables = generalGameVariables
        });
        MovementHistoryIndex++;
    }

    public void UNDO()
    {
        void undo()
        {
            if (MovementHistoryIndex < 0) return;
            //btnRedo.interactable = false;
            //btnUndo.interactable = false;
            isUndoing = true;
            var movementInfo = Movements[MovementHistoryIndex];
            var tile1 = Utilities.GetTile(movementInfo.Tile1);
            var tile2 = Utilities.GetTile(movementInfo.Tile2);
            var movingPiece = movementInfo.MovingPiece;
            var moveType = movementInfo.MoveType;
            var gm = GameManager.Instance;
            var bagismy = gm.PlayerIsWhite && movementInfo.CapturedPiece.StartsWith("b") ||
                          (!gm.PlayerIsWhite && movementInfo.CapturedPiece.StartsWith("w"));


            if (moveType == MoveType.None)
            {
                tile2.MoveToTarget(tile1, moveType, isUndoOrRedo: true);
                //for online
                if (isOnline) pv.RPC(nameof(SendMove), RpcTarget.Others, tile2.Index, tile1.Index, true);
            }
            else if (moveType == MoveType.Capture)
            {
                tile2.MoveToTarget(tile1, moveType, isUndoOrRedo: true);
                StartCoroutine(WaitAndProceed(() =>
                {
                    InstantiateOnePiece(tile2.gameObject, movementInfo.CapturedPiece);

                }, moveDuration));
                UIManager.Instance.ReduceBag(Utilities.GetPieceVBValue(movementInfo.CapturedPiece),bagismy);
                UIManager.Instance.UpdateBags(bagismy);
                //for online
                if (isOnline)
                {
                    pv.RPC(nameof(SendMove), RpcTarget.Others, tile2.Index, tile1.Index, true);
                    StartCoroutine(WaitAndProceed(() =>
                    {
                        pv.RPC(nameof(SendInstantiateOnePiece), RpcTarget.Others, tile2.Index, movingPiece);

                    }, moveDuration));
                }
                pv.RPC(nameof(SendReduceBag),RpcTarget.Others, Utilities.GetPieceVBValue(movementInfo.CapturedPiece),!bagismy);
            }
            else if (moveType == MoveType.enPassant)
            {
                tile2.MoveToTarget(tile1, moveType, isUndoOrRedo: true);
                var capturedPieceOldTileIndex = movingPiece.StartsWith("w") ? tile2.Index - 8 : tile2.Index + 8;
                StartCoroutine(WaitAndProceed(() =>
                {
                    InstantiateOnePiece(Utilities.GetTile(capturedPieceOldTileIndex).gameObject, movementInfo.CapturedPiece);
                }, moveDuration - 0.2f));
                UIManager.Instance.ReduceBag(Utilities.GetPieceVBValue(movementInfo.CapturedPiece), bagismy);
                UIManager.Instance.UpdateBags(bagismy);

                //for online
                if (isOnline)
                {
                    pv.RPC(nameof(SendMove), RpcTarget.Others, tile2.Index, tile1.Index, true);
                    StartCoroutine(WaitAndProceed(() =>
                    {
                        pv.RPC(nameof(SendInstantiateOnePiece), RpcTarget.Others, tile2.Index, movementInfo.CapturedPiece);
                    }, moveDuration - 0.2f));
                }
                pv.RPC(nameof(SendReduceBag), RpcTarget.Others, Utilities.GetPieceVBValue(movementInfo.CapturedPiece), !bagismy);
            }
            else if (moveType == MoveType.wsRok)
            {
                Rok(62, 60, 61, 63, moveType, isUndoOrRedo: true); // Beyaz Kýsa Rok (Þah 60->62, Kale 63->61)
                GameManager.Instance.wsRok = true;
            }
            else if (moveType == MoveType.wlRok)
            {
                Rok(58, 60, 59, 56, moveType, isUndoOrRedo: true); // Beyaz Uzun Rok (Þah 60->58, Kale 56->59)
                GameManager.Instance.wlRok = true;
            }
            else if (moveType == MoveType.bsRok)
            {
                Rok(6, 4, 5, 7, moveType, isUndoOrRedo: true);     // Siyah Kýsa Rok (Þah 4->6, Kale 7->5)
                GameManager.Instance.bsRok = true;
            }
            else if (moveType == MoveType.blRok)
            {
                Rok(2, 4, 3, 0, moveType, isUndoOrRedo: true);     // Siyah Uzun Rok (Þah 4->2, Kale 0->3)
                GameManager.Instance.blRok = true;
            }
            else if (moveType is MoveType.PEGo or MoveType.PECapture)
            {
                Destroy(tile2.CurrentPiece);
                GameManager.Instance.VB[tile2.Index] = 0;
                InstantiateOnePiece(tile1.gameObject, movingPiece);
                if (moveType == MoveType.PECapture)
                {
                    InstantiateOnePiece(tile2.gameObject, movementInfo.CapturedPiece);
                    UIManager.Instance.ReduceBag(Utilities.GetPieceVBValue(movementInfo.CapturedPiece), bagismy);
                    UIManager.Instance.UpdateBags(bagismy);
                }
                //for online
                if (isOnline)
                {
                    pv.RPC(nameof(SendDestroyPiece), RpcTarget.Others,tile2.Index);
                    pv.RPC(nameof(SendInstantiateOnePiece), RpcTarget.Others, tile1.Index, movingPiece); 
                    if (moveType == MoveType.PECapture)
                    {
                        pv.RPC(nameof(SendInstantiateOnePiece), RpcTarget.Others, tile2.Index, movementInfo.CapturedPiece);
                        pv.RPC(nameof(SendReduceBag), RpcTarget.Others, Utilities.GetPieceVBValue(movementInfo.CapturedPiece), !bagismy);
                    }
                }
            }
            var gameVariables = movementInfo.GeneralGameVariables;
            gm.wKingTileIndex = gameVariables.WKingTileIndex;
            gm.bKingTileIndex = gameVariables.BKingTileIndex;
            gm.wsRok = gameVariables.WsRok;
            gm.wlRok = gameVariables.WlRok;
            gm.bsRok = gameVariables.BsRok;
            gm.blRok = gameVariables.BlRok;
            gm.move50counter = gameVariables.Move50Counter;
            UIManager.Instance.UpdateMove50();
            MovementHistoryIndex--;

            //btnRedo.interactable = true;
            //btnUndo.interactable = true;
            isUndoing = false;
        }
        undo();
        if (!isOnline)
        {
            StartCoroutine(WaitAndProceed(undo, moveDuration));
        }
    }

    public void REDO()
    {
        void redo()
        {
            if (MovementHistoryIndex >= Movements.Count - 1) return;
            //btnRedo.interactable = false;
            //btnUndo.interactable = false;
            isRedoing = true;
            MovementHistoryIndex++;
            var movementInfo = Movements[MovementHistoryIndex];
            var tile1 = Utilities.GetTile(movementInfo.Tile1);
            var tile2 = Utilities.GetTile(movementInfo.Tile2);
            var movingPiece = movementInfo.MovingPiece;
            var moveType = movementInfo.MoveType;

            //var gameVariables = movementInfo.GeneralGameVariables;
            var gm = GameManager.Instance;
            //gameVariables.WKingTileIndex = gm.wKingTileIndex;
            //gameVariables.BKingTileIndex = gm.bKingTileIndex;
            //gameVariables.WsRok = gm.wsRok;
            //gameVariables.WlRok = gm.wlRok;
            //gameVariables.BsRok = gm.bsRok;
            //gameVariables.BlRok = gm.blRok;
            //gameVariables.Move50Counter = gm.move50counter;

            var gameVariables = movementInfo.GeneralGameVariables;
            gm.wKingTileIndex = gameVariables.WKingTileIndex;
            gm.bKingTileIndex = gameVariables.BKingTileIndex;
            gm.wsRok = gameVariables.WsRok;
            gm.wlRok = gameVariables.WlRok;
            gm.bsRok = gameVariables.BsRok;
            gm.blRok = gameVariables.BlRok;
            gm.move50counter = gameVariables.Move50Counter;
            UIManager.Instance.UpdateMove50();


            if (moveType == MoveType.None || moveType == MoveType.Capture)
            {
                tile1.MoveToTarget(tile2, moveType, isUndoOrRedo: true);
                if (isOnline)
                {
                    pv.RPC(nameof(SendMove), RpcTarget.Others, tile2.Index, tile1.Index, true);
                }
            }
            else if (moveType == MoveType.enPassant)
            {
                tile1.MoveToTarget(tile2, moveType, isUndoOrRedo: true);
                var capturedPieceOldTileIndex = movingPiece.StartsWith("w") ? tile2.Index - 8 : tile2.Index + 8;
                StartCoroutine(WaitAndProceed(() =>
                {
                    Destroy(Utilities.GetTile(capturedPieceOldTileIndex).transform.GetChild(0).gameObject);
                    GameManager.Instance.VB[capturedPieceOldTileIndex] = 0;
                }, moveDuration - 0.2f));

                //for online
                if (isOnline)
                {
                    pv.RPC(nameof(SendMove), RpcTarget.Others, tile2.Index, tile1.Index, true);
                    StartCoroutine(WaitAndProceed(() =>
                    {
                        pv.RPC(nameof(SendDestroyPiece),RpcTarget.Others,capturedPieceOldTileIndex);
                    }, moveDuration - 0.2f));
                }

            }
            else if (moveType == MoveType.wsRok)
            {
                Rok(60, 62, 63, 61, moveType, isUndoOrRedo: true); // Beyaz Kýsa Rok (Þah 60->62, Kale 63->61)
            }
            else if (moveType == MoveType.wlRok)
            {
                Rok(60, 58, 56, 59, moveType, isUndoOrRedo: true); // Beyaz Uzun Rok (Þah 60->58, Kale 56->59)
            }
            else if (moveType == MoveType.bsRok)
            {
                Rok(4, 6, 7, 5, moveType, isUndoOrRedo: true);     // Siyah Kýsa Rok (Þah 4->6, Kale 7->5)
            }
            else if (moveType == MoveType.blRok)
            {
                Rok(4, 2, 0, 3, moveType, isUndoOrRedo: true);     // Siyah Uzun Rok (Þah 4->2, Kale 0->3)
            }
            else if (moveType == MoveType.PEGo || moveType == MoveType.PECapture)
            {
                Destroy(tile1.gameObject.transform.GetChild(0).gameObject);
                GameManager.Instance.VB[tile1.Index] = 0;
                    InstantiateOnePiece(tile2.gameObject, movementInfo.ExchangedPiece);
                StartCoroutine(WaitAndProceedFrame(() =>
                {
                    var movetype = tile2.CurrentPiece == null ? MoveType.PEGo : MoveType.PECapture;
                    tile1.MoveToTarget(tile2, movetype, exchangedPieceName: movementInfo.ExchangedPiece, isUndoOrRedo: true);
                }));

                //for online
                if (isOnline)
                {
                    pv.RPC(nameof(SendDestroyPiece), RpcTarget.Others, tile1.Index);
                    pv.RPC(nameof(SendInstantiateOnePiece), RpcTarget.Others, tile2.Index, movementInfo.ExchangedPiece);
                    StartCoroutine(WaitAndProceedFrame(() =>
                    {
                        var movetype = tile2.CurrentPiece == null ? MoveType.PEGo : MoveType.PECapture;

                        pv.RPC(nameof(SendMove), RpcTarget.Others, tile1.Index, tile2.Index, true);
                    }));

                }
            }
            //btnRedo.interactable = true;
            //btnUndo.interactable = true;
            isRedoing = false;
        }
        redo();
        if (!isOnline)
        {
            StartCoroutine(WaitAndProceed(redo, moveDuration));
        }
    }

    [PunRPC]
    public void SendReduceBag(int capturedPiece,bool bagismy)
    {
        UIManager.Instance.ReduceBag(capturedPiece, bagismy);
        UIManager.Instance.UpdateBags(bagismy);
    }

    [PunRPC]
    public void SendDestroyPiece(int tileIndex)
    {
        var tile = Utilities.GetTile(tileIndex);
        Destroy(tile.CurrentPiece);
        GameManager.Instance.VB[tile.Index] = 0;
    }

    [PunRPC]
    public void SendInstantiateOnePiece(int tileIndex, string pieceName)
    {
        InstantiateOnePiece(Utilities.GetTile(tileIndex).gameObject, pieceName);
    }

    public struct MovementInfo
    {
        public MoveType MoveType;
        public string MovingPiece;
        public string CapturedPiece;
        public string ExchangedPiece;
        public int Tile1;
        public int Tile2;
        public GeneralGameVariables GeneralGameVariables;
    }
    public struct GeneralGameVariables
    {
        public int BKingTileIndex;
        public int WKingTileIndex;
        public bool WsRok;
        public bool WlRok;
        public bool BsRok;
        public bool BlRok;
        public int Move50Counter;
    }

    //////////////////////////////////////////////////////////////////////////////////////////////////////




    /// <summary>
    /// //////////////////////////////////// Move UNDO-REDO //////////////////////////////////////////////
    /// </summary>
    public struct MatchMoveInfo
    {
        public Option MoveOption;
        public UndoInfo StateBackup;
        public GameObject MovedPiece;
        public string CapturedPieceName; // Destroy olan taþýn adýný (Örn: "wQueen1") saklayacaðýz
    }

    public List<MatchMoveInfo> MatchHistory = new List<MatchMoveInfo>();
    public int currentHistoryIndex = -1;


    // Her hamle yapýldýðýnda bu çaðrýlacak
    public void RecordPhysicalMove(Option op, GameObject movedObj, string capturedName)
    {
        if (currentHistoryIndex < MatchHistory.Count - 1)
        {
            MatchHistory.RemoveRange(currentHistoryIndex + 1, MatchHistory.Count - (currentHistoryIndex + 1));
        }

        var backup = new UndoInfo
        {
            CapturedPiece = GameManager.Instance.VB[op.Tile2],
            wsRok = GameManager.Instance.wsRok,
            wlRok = GameManager.Instance.wlRok,
            bsRok = GameManager.Instance.bsRok,
            blRok = GameManager.Instance.blRok,
            wKingTileIndex = GameManager.Instance.wKingTileIndex,
            bKingTileIndex = GameManager.Instance.bKingTileIndex,
            move50counter = GameManager.Instance.move50counter
        };
        if (Math.Abs(op.Piece) == 1)
        {
            backup.enPassant = Utilities.GetTile(op.Tile1).CurrentPiece.GetComponent<Pawn>().EnPassable;
        }
        MatchHistory.Add(new MatchMoveInfo
        {
            MoveOption = op,
            StateBackup = backup,
            MovedPiece = movedObj,
            CapturedPieceName = capturedName // Eðer taþ yenmediyse buraya "" (boþ string) gelmeli
        });

        currentHistoryIndex++;
    }

    public void InstantiateOnePiece(GameObject tile, string pieceName)
    {
        var preflist = new List<GameObject> { wRookPrefab, bRookPrefab, wBishopPrefab, bBishopPrefab, wKnightPrefab, bKnightPrefab, wQueenPrefab, bQueenPrefab, wPawnPrefab, bPawnPrefab };

        // Ýsmin baþýndaki ("wRook", "bQueen" gibi) türü bul
        var pref = preflist.FirstOrDefault(p => pieceName.StartsWith(p.name));
        if (pref == null) return;

        var piece = Instantiate(pref);
        piece.name = pieceName;
        piece.GetComponent<IPiece>().Name = pieceName;
        piece.GetComponent<IPiece>().CurrentTile = tile;
        tile.GetComponent<Tile>().CurrentPiece = piece;
        piece.transform.SetParent(tile.transform, true);
        piece.transform.localPosition = Vector3.zero + new Vector3(0, 16f, 0);
        int vbIndex = tile.GetComponent<Tile>().Index;
        int vbValue = Utilities.GetPieceVBValue(pieceName);
        GameManager.Instance.VB[vbIndex] = vbValue;
    }
}

