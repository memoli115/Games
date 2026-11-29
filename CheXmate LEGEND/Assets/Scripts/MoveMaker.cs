using System;
using System.Collections.Generic;

namespace Assets.Scripts
{
    public static class MoveMaker
    {
        public static UndoInfo MakeMove(Option op)
        {
            var gm = GameManager.Instance;
            UndoInfo u = new UndoInfo
            {
                CapturedPiece = gm.VB[op.Tile2],
                wsRok = gm.wsRok,
                wlRok = gm.wlRok,
                bsRok = gm.bsRok,
                blRok = gm.blRok,
                wKingTileIndex = gm.wKingTileIndex,
                bKingTileIndex = gm.bKingTileIndex
            };

            // 1. Taşın eski kareden kalkması
            gm.VB[op.Tile1] = 0;
            MoveGen.TogglePieceHash(op.Tile1, op.Piece);

            // 2. Hedef kareden kırılan taşın (varsa) kaldırılması
            if (u.CapturedPiece != 0 && op.MoveType != MoveType.enPassant)
            {
                MoveGen.TogglePieceHash(op.Tile2, u.CapturedPiece);
            }

            // 3. Şah Konum Güncellemesi ve Rok İptalleri
            if (op.Piece == 6) { gm.wKingTileIndex = op.Tile2; gm.wsRok = false; gm.wlRok = false; }
            else if (op.Piece == -6) { gm.bKingTileIndex = op.Tile2; gm.bsRok = false; gm.blRok = false; }
            else if (op.Piece == 4) { if (op.Tile1 == 63) gm.wsRok = false; else if (op.Tile1 == 56) gm.wlRok = false; }
            else if (op.Piece == -4) { if (op.Tile1 == 7) gm.bsRok = false; else if (op.Tile1 == 0) gm.blRok = false; }

            if (op.Tile2 == 63) gm.wsRok = false;
            else if (op.Tile2 == 56) gm.wlRok = false;
            else if (op.Tile2 == 7) gm.bsRok = false; else if (op.Tile2 == 0) gm.blRok = false;

            // 4. Özel Hamleler
            if (op.MoveType == MoveType.enPassant)
            {
                int capSq = MoveGen.activeTurn ? op.Tile2 + 8 : op.Tile2 - 8;
                u.CapturedPiece = gm.VB[capSq];

                gm.VB[capSq] = 0;
                MoveGen.TogglePieceHash(capSq, u.CapturedPiece); // En Passant kırılan taşı sil

                gm.VB[op.Tile2] = op.Piece;
                MoveGen.TogglePieceHash(op.Tile2, op.Piece); // Bizim piyonu koy
            }
            else if (op.MoveType == MoveType.PEGo || op.MoveType == MoveType.PECapture)
            {
                int promoPiece = op.Piece > 0 ? 5 : -5;
                gm.VB[op.Tile2] = promoPiece;
                MoveGen.TogglePieceHash(op.Tile2, promoPiece); // Terfi eden veziri koy
            }
            else if (op.MoveType == MoveType.wsRok)
            {
                gm.VB[62] = 6; MoveGen.TogglePieceHash(62, 6);
                gm.VB[60] = 0; // Şahı zaten yukarıda Tile1'den sildik, sadece Rok kalesini ayarlıyoruz
                gm.VB[61] = 4; MoveGen.TogglePieceHash(61, 4);
                gm.VB[63] = 0; MoveGen.TogglePieceHash(63, 4);
                gm.wKingTileIndex = 62;
            }
            else if (op.MoveType == MoveType.wlRok)
            {
                gm.VB[58] = 6; MoveGen.TogglePieceHash(58, 6);
                gm.VB[60] = 0;
                gm.VB[59] = 4; MoveGen.TogglePieceHash(59, 4);
                gm.VB[56] = 0; MoveGen.TogglePieceHash(56, 4);
                gm.wKingTileIndex = 58;
            }
            else if (op.MoveType == MoveType.bsRok)
            {
                gm.VB[6] = -6; MoveGen.TogglePieceHash(6, -6);
                gm.VB[4] = 0;
                gm.VB[5] = -4; MoveGen.TogglePieceHash(5, -4);
                gm.VB[7] = 0; MoveGen.TogglePieceHash(7, -4);
                gm.bKingTileIndex = 6;
            }
            else if (op.MoveType == MoveType.blRok)
            {
                gm.VB[2] = -6; MoveGen.TogglePieceHash(2, -6);
                gm.VB[4] = 0;
                gm.VB[3] = -4; MoveGen.TogglePieceHash(3, -4);
                gm.VB[0] = 0; MoveGen.TogglePieceHash(0, -4);
                gm.bKingTileIndex = 2;
            }
            else // Standart Hamle
            {
                gm.VB[op.Tile2] = op.Piece;
                MoveGen.TogglePieceHash(op.Tile2, op.Piece); // Taşı yeni yere koy
            }

            MoveGen.activeTurn = !MoveGen.activeTurn;
            MoveGen.zobristHash ^= MoveGen.zobristBlackToMove; // Sıra değişti, Hash'i tersine çevir!
            return u;
        }

        public static void UndoMove(Option op, UndoInfo u)
        {
            var gm = GameManager.Instance;
            MoveGen.activeTurn = !MoveGen.activeTurn;
            MoveGen.zobristHash ^= MoveGen.zobristBlackToMove; // Sıra değişti, Hash'i tersine çevir!
            // Şah ve Rok Haklarını Geri Yükle
            gm.wsRok = u.wsRok;
            gm.wlRok = u.wlRok;
            gm.bsRok = u.bsRok;
            gm.blRok = u.blRok;
            gm.wKingTileIndex = u.wKingTileIndex;
            gm.bKingTileIndex = u.bKingTileIndex;

            // Özel Hamleleri Geri Al
            if (op.MoveType == MoveType.enPassant)
            {
                MoveGen.TogglePieceHash(op.Tile2, op.Piece); // Piyonu hedeften kaldır
                gm.VB[op.Tile2] = 0;

                int capSq = MoveGen.activeTurn ? op.Tile2 + 8 : op.Tile2 - 8;
                gm.VB[capSq] = u.CapturedPiece;
                MoveGen.TogglePieceHash(capSq, u.CapturedPiece); // Kırılan piyonu geri koy
                
            }
            else if (op.MoveType == MoveType.PEGo || op.MoveType == MoveType.PECapture)
            {
                int promoPiece = op.Piece > 0 ? 5 : -5;
                MoveGen.TogglePieceHash(op.Tile2, promoPiece); // Terfi eden veziri kaldır
                gm.VB[op.Tile2] = u.CapturedPiece;
                if (u.CapturedPiece != 0) MoveGen.TogglePieceHash(op.Tile2, u.CapturedPiece); // Varsa kırılan taşı geri koy
            }
            else if (op.MoveType == MoveType.wsRok)
            {
                MoveGen.TogglePieceHash(62, 6); gm.VB[62] = 0;
                MoveGen.TogglePieceHash(61, 4); gm.VB[61] = 0;
                MoveGen.TogglePieceHash(63, 4); gm.VB[63] = 4;
                gm.VB[op.Tile2] = u.CapturedPiece; // Rokta her zaman 0'dır
            }
            else if (op.MoveType == MoveType.wlRok)
            {
                MoveGen.TogglePieceHash(58, 6); gm.VB[58] = 0;
                MoveGen.TogglePieceHash(59, 4); gm.VB[59] = 0;
                MoveGen.TogglePieceHash(56, 4); gm.VB[56] = 4;
                gm.VB[op.Tile2] = u.CapturedPiece;
            }
            else if (op.MoveType == MoveType.bsRok)
            {
                MoveGen.TogglePieceHash(6, -6); gm.VB[6] = 0;
                MoveGen.TogglePieceHash(5, -4); gm.VB[5] = 0;
                MoveGen.TogglePieceHash(7, -4); gm.VB[7] = -4;
                gm.VB[op.Tile2] = u.CapturedPiece;
            }
            else if (op.MoveType == MoveType.blRok)
            {
                MoveGen.TogglePieceHash(2, -6); gm.VB[2] = 0;
                MoveGen.TogglePieceHash(3, -4); gm.VB[3] = 0;
                MoveGen.TogglePieceHash(0, -4); gm.VB[0] = -4;
                gm.VB[op.Tile2] = u.CapturedPiece;
            }
            else // Standart Hamle
            {
                MoveGen.TogglePieceHash(op.Tile2, op.Piece); // Taşı hedeften kaldır
                gm.VB[op.Tile2] = u.CapturedPiece;
                if (u.CapturedPiece != 0) MoveGen.TogglePieceHash(op.Tile2, u.CapturedPiece); // Varsa kırılan taşı geri koy
            }

            // Standart Taşı Geri Başlangıca Koy
            gm.VB[op.Tile1] = op.Piece;
            MoveGen.TogglePieceHash(op.Tile1, op.Piece);
        }
    }
}