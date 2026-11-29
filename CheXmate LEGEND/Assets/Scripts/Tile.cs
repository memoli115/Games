using Assets.Scripts;
using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Tile : MonoBehaviour
{
    public int Index { get; set; }
    public GameObject CurrentPiece { get; set; }

    public void Show(Color color)
    {
        gameObject.transform.position =
            new Vector3(gameObject.transform.position.x, 0.0002f, gameObject.transform.position.z); //0,1idi
        gameObject.GetComponent<Renderer>().material.color = color;
    }

    public void Hide()
    {
        gameObject.transform.position =
            new Vector3(gameObject.transform.position.x, 0f, gameObject.transform.position.z);
        gameObject.GetComponent<Renderer>().material.color = Color.white;
    }

    public void MoveToTarget(Tile target, MoveType moveType, float moveDuration = -1, string exchangedPieceName = "", bool isUndoOrRedo = false)
    {
        TouchManager.Instance.btnRedo.interactable = false;
        TouchManager.Instance.btnUndo.interactable = false;
        var gm = GameManager.Instance;
        if (moveDuration < 0f) moveDuration = TouchManager.Instance.moveDuration;

        string currentPieceNameForLog = CurrentPiece.name;
        var capturedPieceNameForLog = "";
        //capture check
        if (target.CurrentPiece != null)
        {
            capturedPieceNameForLog = target.CurrentPiece.name;
            if (gm.PlayerIsWhite && capturedPieceNameForLog.StartsWith("b") || (!gm.PlayerIsWhite && capturedPieceNameForLog.StartsWith("w")))
            {
                Debug.Log("bag1 added");
                GameManager.Instance.Bag1.Add(Utilities.GetPieceVBValue(capturedPieceNameForLog));
                UIManager.Instance.UpdateBags(true);
                Debug.Log(GameManager.Instance.Bag1.Count);
            }
            else
            {
                Debug.Log("bag2 added");
                GameManager.Instance.Bag2.Add(Utilities.GetPieceVBValue(capturedPieceNameForLog));
                UIManager.Instance.UpdateBags(false);
                Debug.Log(GameManager.Instance.Bag2.Count);
            }

            StartCoroutine(WaitAndProceed(() => { target.CurrentPiece = null; }, moveDuration));
            StartCoroutine(WaitAndProceed(() => { if (target.transform.GetChild(0).gameObject) Destroy(target.transform.GetChild(0).gameObject); },
                moveDuration - 0.2f));
        }

        var generalGameVariables = new TouchManager.GeneralGameVariables
        {
            WKingTileIndex = gm.wKingTileIndex,
            BKingTileIndex = gm.bKingTileIndex,
            BlRok = gm.blRok,
            BsRok = gm.bsRok,
            WlRok = gm.wlRok,
            WsRok = gm.wsRok,
            Move50Counter = gm.move50counter
        };

        //MOVEMENT
        StartCoroutine(MoveSlowly(CurrentPiece, target.gameObject, moveDuration));
        StartCoroutine(WaitAndProceed(() =>
        {
            var currentTileNameForLog = gameObject.name;
            var targetTileNameForLog = target.gameObject.name;
            CurrentPiece.transform.SetParent(target.gameObject.transform, true);
            CurrentPiece.transform.localPosition = Vector3.zero + new Vector3(0, 0.09502f, 0);
            CurrentPiece.GetComponent<IPiece>().CurrentTile = target.gameObject;
            target.CurrentPiece = CurrentPiece;
            gm.VB[Index] = 0;
            gm.VB[target.Index] = Utilities.GetPieceVBValue(CurrentPiece.name);

            {//Rok Check
                if (CurrentPiece.name.Contains("King") || CurrentPiece.name.Contains("Rook"))
                {
                    if (CurrentPiece.name.Contains("wRook1"))
                    {
                        gm.wlRok = false;
                        UIManager.Instance.UpdateMoveLogs(
                            $"WR:({currentTileNameForLog}>{targetTileNameForLog}) *{capturedPieceNameForLog}*\n");
                    }
                    else if (CurrentPiece.name.Contains("wRook2"))
                    {
                        gm.wsRok = false;
                        UIManager.Instance.UpdateMoveLogs(
                            $"WR:({currentTileNameForLog}>{targetTileNameForLog}) *{capturedPieceNameForLog}*\n");
                    }
                    else if (CurrentPiece.name.Contains("bRook1"))
                    {
                        gm.blRok = false;
                        UIManager.Instance.UpdateMoveLogs(
                            $"BR:({currentTileNameForLog}>{targetTileNameForLog}) *{capturedPieceNameForLog}*\n");
                    }
                    else if (CurrentPiece.name.Contains("bRook2"))
                    {
                        gm.bsRok = false;
                        UIManager.Instance.UpdateMoveLogs(
                            $"BR:({currentTileNameForLog}>{targetTileNameForLog}) *{capturedPieceNameForLog}*\n");
                    }

                    else if (CurrentPiece.name.Contains("wKing"))
                    {
                        gm.wKingTileIndex = target.Index;
                        gm.wsRok = false;
                        gm.wlRok = false;
                        UIManager.Instance.UpdateMoveLogs(
                            $"WK:({currentTileNameForLog}>{targetTileNameForLog}) *{capturedPieceNameForLog}*\n");
                    }
                    else if (CurrentPiece.name.Contains("bKing"))
                    {
                        gm.bKingTileIndex = target.Index;
                        gm.bsRok = false;
                        gm.blRok = false;
                        UIManager.Instance.UpdateMoveLogs(
                            $"BK:({currentTileNameForLog}>{targetTileNameForLog}) *{capturedPieceNameForLog}*\n");
                    }
                }

                //bir tas kaleyi yemisse o kalenin rok ozelligi kaybolur
                if (!string.IsNullOrEmpty(capturedPieceNameForLog) || capturedPieceNameForLog.Contains("Rook"))
                {
                    if (capturedPieceNameForLog.Contains("wRook1"))
                    {
                        gm.wlRok = false;
                        UIManager.Instance.UpdateMoveLogs($"WR:({currentTileNameForLog}>{targetTileNameForLog}) *{capturedPieceNameForLog}*\n");
                    }
                    else if (capturedPieceNameForLog.Contains("wRook2"))
                    {
                        gm.wsRok = false;
                        UIManager.Instance.UpdateMoveLogs($"WR:({currentTileNameForLog}>{targetTileNameForLog}) *{capturedPieceNameForLog}*\n");
                    }
                    else if (capturedPieceNameForLog.Contains("bRook1"))
                    {
                        gm.blRok = false;
                        UIManager.Instance.UpdateMoveLogs($"BR:({currentTileNameForLog}>{targetTileNameForLog}) *{capturedPieceNameForLog}*\n");
                    }
                    else if (capturedPieceNameForLog.Contains("bRook2"))
                    {
                        gm.bsRok = false;
                        UIManager.Instance.UpdateMoveLogs($"BR:({currentTileNameForLog}>{targetTileNameForLog}) *{capturedPieceNameForLog}*\n");
                    }
                }
                else
                    UIManager.Instance.UpdateMoveLogs(
                        $"{GetLogName(currentPieceNameForLog)} ({currentTileNameForLog}>{targetTileNameForLog}) {capturedPieceNameForLog}\n");
            }
            CurrentPiece = null;

            if (!TouchManager.Instance.isRedoing && !isUndoOrRedo)
            {
                TouchManager.Instance.RecordMovementToHistory(
                    moveType,
                    currentPieceNameForLog,
                    capturedPiece: capturedPieceNameForLog,
                    exchangedPiece: exchangedPieceName,
                    Index,
                    target.Index,
                    generalGameVariables);
            }

            TouchManager.Instance.btnRedo.interactable = true;
            TouchManager.Instance.btnUndo.interactable = true;

        }, moveDuration));

        if (!TouchManager.Instance.isUndoing)
        {
            Debug.Log(currentPieceNameForLog);
            //move 50 setting
            if (!string.IsNullOrEmpty(capturedPieceNameForLog) || currentPieceNameForLog.Contains("Pawn"))
            {
                MoveGen.ClearBoardHistory();
                gm.move50counter = 0;
            }
            else gm.move50counter++;

            UIManager.Instance.UpdateMove50();
        }

        if (currentPieceNameForLog.Contains("Pawn"))
        {
            var fr = CurrentPiece.name.StartsWith("w") ? 1 : -1;
            CurrentPiece.GetComponent<Pawn>().EnPassable = target.Index + 16 * fr == Index;
        }

    }

    IEnumerator WaitAndProceed(Action action, float time = 1f)
    {
        yield return new WaitForSeconds(time);
        action?.Invoke();
    }

    IEnumerator MoveSlowly(GameObject pieceToMove, GameObject targetTile, float duration)
    {
        Vector3 startPosition = pieceToMove.transform.position; // + new Vector3(0, 0.1f, 0);
        Vector3 endPosition = targetTile.transform.localPosition; // + new Vector3(0, 0.01f, 0);

        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;
            t = Mathf.SmoothStep(0f, 1f, t);
            pieceToMove.transform.position = Vector3.Lerp(startPosition, endPosition, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
    }

    private string GetLogName(string pieceName)
    {
        if (pieceName.ToLower().Contains("wknight"))
            return "WN";
        return pieceName.Substring(0, 2).ToUpper();

    }
}
