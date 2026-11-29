using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Assets.Scripts.CheckTheGame;
using static Assets.Scripts.KingThreatMethods;
using static Assets.Scripts.Utilities;

namespace Assets.Scripts
{
    public static class MoveGen
    {
        #region PSQT Tables

        ////////////white psqt tables/////////////////
        static int[] wpawnTable =
{
     0,   0,   0,   0,   0,   0,   0,   0,
    40,  40,  45,  50,  50,  45,  40,  40,
    30,  30,  35,  40,  40,  35,  30,  30,
    20,  20,  25,  30,  30,  25,  20,  20,
    10,  10,  15,  20,  20,  15,  10,  10,
     5,   5,   5,  10,  10,   5,   5,   5,
     0,   0,   0,   0,   0,   0,   0,   0,
     0,   0,   0,   0,   0,   0,   0,   0
};
        static int[] wknightTable =
{
    -50, -40, -30, -30, -30, -30, -40, -50,
    -40, -20,   0,   5,   5,   0, -20, -40,
    -30,   5,  10,  15,  15,  10,   5, -30,
    -30,   0,  15,  20,  20,  15,   0, -30,
    -30,   5,  15,  20,  20,  15,   5, -30,
    -30,   0,  10,  15,  15,  10,   0, -30,
    -40, -20,   0,   0,   0,   0, -20, -40,
    -50, -40, -30, -30, -30, -30, -40, -50
};
        static int[] wbishopTable =
{
    -20, -10, -10, -10, -10, -10, -10, -20,
    -10,   5,   0,   0,   0,   0,   5, -10,
    -10,  10,  10,  10,  10,  10,  10, -10,
    -10,   0,  10,  15,  15,  10,   0, -10,
    -10,   5,   5,  15,  15,   5,   5, -10,
    -10,   0,   5,  10,  10,   5,   0, -10,
    -10,   0,   0,   0,   0,   0,   0, -10,
    -20, -10, -10, -10, -10, -10, -10, -20
};
        static int[] wrookTable =
        {
     0,   0,   5,  10,  10,   5,   0,   0,
    -5,   0,   0,   0,   0,   0,   0,  -5,
    -5,   0,   0,   0,   0,   0,   0,  -5,
    -5,   0,   0,   0,   0,   0,   0,  -5,
    -5,   0,   0,   0,   0,   0,   0,  -5,
    -5,   0,   0,   0,   0,   0,   0,  -5,
     5,  10,  10,  10,  10,  10,  10,   5,
     0,   0,   5,  10,  10,   5,   0,   0
};
        static int[] wqueenTable =
{
    -20, -10, -10,  -5,  -5, -10, -10, -20,
    -10,   0,   0,   0,   0,   0,   0, -10,
    -10,   0,   5,   5,   5,   5,   0, -10,
     -5,   0,   5,  10,  10,   5,   0,  -5,
     -5,   0,   5,  10,  10,   5,   0,  -5,
    -10,   5,   5,   5,   5,   5,   0, -10,
    -10,   0,   5,   0,   0,   0,   0, -10,
    -20, -10, -10,  -5,  -5, -10, -10, -20
};
        static int[] wkingStartgameTable =
{
    -30, -40, -40, -50, -50, -40, -40, -30,
    -30, -40, -40, -50, -50, -40, -40, -30,
    -30, -40, -40, -50, -50, -40, -40, -30,
    -30, -40, -40, -50, -50, -40, -40, -30,
    -20, -30, -30, -40, -40, -30, -30, -20,
    -10, -20, -20, -20, -20, -20, -20, -10,
     20,  20,   0,   0,   0,   0,  20,  20,
     20,  30,  10,   0,   0,  10,  30,  20
}; static int[] wkingEndgameTable =
{
    -50, -30, -20, -20, -20, -20, -30, -50,
    -30, -10,   0,   0,   0,   0, -10, -30,
    -20,   0,  10,  15,  15,  10,   0, -20,
    -20,   0,  15,  25,  25,  15,   0, -20,
    -20,   0,  15,  25,  25,  15,   0, -20,
    -20,   0,  10,  15,  15,  10,   0, -20,
    -30, -10,   0,   0,   0,   0, -10, -30,
    -50, -30, -20, -20, -20, -20, -30, -50
};
        ////////////black psqt tables/////////////////
        static int[] bpawnTable =
{
     0,   0,   0,   0,   0,   0,   0,   0,
     0,   0,   0,   0,   0,   0,   0,   0,
     5,   5,   5,  10,  10,   5,   5,   5,
    10,  10,  15,  20,  20,  15,  10,  10,
    20,  20,  25,  30,  30,  25,  20,  20,
    30,  30,  35,  40,  40,  35,  30,  30,
    40,  40,  45,  50,  50,  45,  40,  40,
     0,   0,   0,   0,   0,   0,   0,   0
};

        static int[] bknightTable =
        {
    -50, -40, -30, -30, -30, -30, -40, -50,
    -40, -20,   0,   0,   0,   0, -20, -40,
    -30,   0,  10,  15,  15,  10,   0, -30,
    -30,   5,  15,  20,  20,  15,   5, -30,
    -30,   0,  15,  20,  20,  15,   0, -30,
    -30,   5,  10,  15,  15,  10,   5, -30,
    -40, -20,   0,   5,   5,   0, -20, -40,
    -50, -40, -30, -30, -30, -30, -40, -50
};

        static int[] bbishopTable =
        {
    -20, -10, -10, -10, -10, -10, -10, -20,
    -10,   0,   0,   0,   0,   0,   0, -10,
    -10,   0,   5,  10,  10,   5,   0, -10,
    -10,   5,   5,  15,  15,   5,   5, -10,
    -10,   0,  10,  15,  15,  10,   0, -10,
    -10,  10,  10,  10,  10,  10,  10, -10,
    -10,   5,   0,   0,   0,   0,   5, -10,
    -20, -10, -10, -10, -10, -10, -10, -20
};

        static int[] brookTable =
        {
     0,   0,   5,  10,  10,   5,   0,   0,
     5,  10,  10,  10,  10,  10,  10,   5,
    -5,   0,   0,   0,   0,   0,   0,  -5,
    -5,   0,   0,   0,   0,   0,   0,  -5,
    -5,   0,   0,   0,   0,   0,   0,  -5,
    -5,   0,   0,   0,   0,   0,   0,  -5,
    -5,   0,   0,   0,   0,   0,   0,  -5,
     0,   0,   5,  10,  10,   5,   0,   0
};

        static int[] bqueenTable =
        {
    -20, -10, -10,  -5,  -5, -10, -10, -20,
    -10,   0,   5,   0,   0,   0,   0, -10,
    -10,   5,   5,   5,   5,   5,   0, -10,
     -5,   0,   5,  10,  10,   5,   0,  -5,
     -5,   0,   5,  10,  10,   5,   0,  -5,
    -10,   0,   5,   5,   5,   5,   0, -10,
    -10,   0,   0,   0,   0,   0,   0, -10,
    -20, -10, -10,  -5,  -5, -10, -10, -20
};

        static int[] bkingStartgameTable =
        {
     20,  30,  10,   0,   0,  10,  30,  20,
     20,  20,   0,   0,   0,   0,  20,  20,
    -10, -20, -20, -20, -20, -20, -20, -10,
    -20, -30, -30, -40, -40, -30, -30, -20,
    -30, -40, -40, -50, -50, -40, -40, -30,
    -30, -40, -40, -50, -50, -40, -40, -30,
    -30, -40, -40, -50, -50, -40, -40, -30,
    -30, -40, -40, -50, -50, -40, -40, -30
};

        static int[] bkingEndgameTable =
        {
    -50, -30, -20, -20, -20, -20, -30, -50,
    -30, -10,   0,   0,   0,   0, -10, -30,
    -20,   0,  10,  15,  15,  10,   0, -20,
    -20,   0,  15,  25,  25,  15,   0, -20,
    -20,   0,  15,  25,  25,  15,   0, -20,
    -20,   0,  10,  15,  15,  10,   0, -20,
    -30, -10,   0,   0,   0,   0, -10, -30,
    -50, -30, -20, -20, -20, -20, -30, -50
};
        #endregion
        static readonly int[] PieceVals = { 0, 100, 300, 300, 500, 900, 0 };
        // Sınıf seviyesine (statik değişkenlerin yanına) ekleyin:
        //public static List<int[]> BoardHistory = new List<int[]>();
        static int[] LDirs = { -17, -15, -10, -6, 6, 10, 15, 17 };
        static int[] strDirs = { -8, -1, 1, 8 };
        static int[] crossDirs = { -9, -7, 7, 9 };
        static int[] allDir = { -9, -8, -7, -1, 1, 7, 8, 9 };
        static List<int> passedpawnScorelistW = new() { 0, 100, 60, 35, 20, 10, 0, 0 };
        static List<int> passedpawnScorelistB = new() { 0, 0, 10, 20, 35, 60, 100, 0 };

        public static Option[,] KillerMoves = new Option[64, 2];
        public static ulong zobristBlackToMove; // Sıra siyahtaysa Hash'e eklenecek
        public static int[,] HistoryMoves = new int[13, 64]; // 2. Adım için Geçmiş tablosu
        public static int currentPly = 0;
        static List<Option>[] moveListPool = new List<Option>[64];
        static List<Option>[] qMoveListPool = new List<Option>[64];
        static List<Option>[] qTempMovePool = new List<Option>[64];

        public static List<ulong> GameHistory = new List<ulong>();
        public static ulong zobristHash;
        // Yapay zekanın arama yaparken tuttuğu anlık geçmiş listesi
        public static List<ulong> SearchHistory = new List<ulong>();
        // Sınıf seviyesinde tanımlanan statik diziler (Yeni bellek tahsisini önler)
        static int[] frTiles = new int[32];
        static int[] enTiles = new int[32];
        static int[] frPieces = new int[32];
        static int[] enPieces = new int[32];
        static int originalDepth = PlayerPrefs.GetInt("aiDepth");
        static int aiDepth;
        public static List<ulong> ZobristHistory = new List<ulong>(); // int[] yerine ulong saklıyoruz!
        private static ulong[,] zobristTable = new ulong[64, 13];

        static GameManager gm;
        public static bool activeTurn;
        // MoveGen.cs içindeki statik değişkenlerin yanına ekleyin:
        public static bool[] epStatus = new bool[64];

        // 1 Milyon kayda kadar hafızada tutabilen büyük TT dizisi (Hız için Dictionary yerine Array kullanırız)
        public const int TT_SIZE = 1048576;
        public const int TT_MASK = TT_SIZE - 1; // 0xFFFFF
        public static TTEntry[] TTable = new TTEntry[TT_SIZE];

        [ThreadStatic]
        static List<Option> tensionOptionsBuffer = new List<Option>(32);


        #region MainMethods
        // Artık yeni liste üretmiyor, ona verilen listeyi dolduruyor!
        static void GenerateMoves(List<Option> options, bool capturesOnly = false)
        {
            options.Clear(); // Önceki aramadan kalanları temizle
            var vb = gm.VB;
            bool isWhiteTurn = activeTurn;

            for (int i = 0; i < 64; i++)
            {
                int piece = vb[i];
                if (piece == 0) continue;

                bool isw = piece > 0;
                if (isw != isWhiteTurn) continue;

                int absPiece = Math.Abs(piece);
                switch (absPiece)
                {
                    case 1: GeneratePawnMoves(i, isw, options, capturesOnly); break;
                    case 2: GenerateKnightMoves(i, isw, options, capturesOnly); break;
                    case 3: GenerateBishopMoves(i, isw, options, capturesOnly); break;
                    case 4: GenerateRookMoves(i, isw, options, capturesOnly); break;
                    case 5: GenerateQueenMoves(i, isw, options, capturesOnly); break;
                    case 6: GenerateKingMoves(i, isw, options, capturesOnly); break;
                }
            }
        }
        // Sadece taş yeme (capture) hamlelerini üreten hafif yardımcı metot
        public static int Quiescence(Weights weights, int alpha, int beta, int qDepth = 4)
        {
            int standPat = Evaluate(weights);
            if (standPat >= beta) return beta;
            if (standPat > alpha) alpha = standPat;

            if (qDepth <= 0) return standPat;

            // Her düğümün kendine has KESİN bir listesi olması için currentPly kullanıyoruz
            int safePly = Math.Max(0, Math.Min(currentPly, 63));

            // Havuzda liste yoksa yarat
            if (qMoveListPool[safePly] == null) qMoveListPool[safePly] = new List<Option>(128);

            // O derinliğe (ply) ait RAM'de hazır bekleyen listeyi çek
            var captures = qMoveListPool[safePly];

            // Listeyi doldur ve sırala
            GenerateMoves(captures, true);
            OrderMoves(captures); // Listeyi kendi içinde sıralar

            // foreach yerine for döngüsü (Hem daha hızlı hem hata vermez)
            for (int i = 0; i < captures.Count; i++)
            {
                var op = captures[i];

                int gainedMaterial = GetPieceValue(gm.VB[op.Tile2]);
                if (op.MoveType == MoveType.enPassant) gainedMaterial = 100;
                int lostMaterial = GetPieceValue(op.Piece);

                // Delta Pruning: Zaten yeterince kötüysek bu hamleyi hiç oynama
                int safetyBuffer = 200 * weights.Material;
                if (standPat + (gainedMaterial * weights.Material) - (lostMaterial * weights.Material) + safetyBuffer < alpha)
                {
                    continue;
                }

                var u = MoveMaker.MakeMove(op);

                var currentKingSq = activeTurn ? gm.bKingTileIndex : gm.wKingTileIndex;
                if (KingThreat(currentKingSq, gm.VB))
                {
                    MoveMaker.UndoMove(op, u);
                    continue;
                }

                currentPly++; // Alt dala iniyoruz
                int score = -Quiescence(weights, -beta, -alpha, qDepth - 1);
                currentPly--; // Üst dala geri dönüyoruz

                MoveMaker.UndoMove(op, u);

                if (score >= beta) return beta;
                if (score > alpha) alpha = score;
            }

            return alpha;
        }
        public static Option? GetBestMove(int depth, int personalityIndex, int randomizeValue)
        {
            aiDepth = depth;
            if (gm == null) gm = GameManager.Instance;
            activeTurn = gm.IsWhitePlayer;
            var weights = WeightManager.Instance.GetWeights(aiDepth, personalityIndex);
            if (moveListPool[0] == null)
            {
                for (int i = 0; i < 64; i++)
                {
                    moveListPool[i] = new List<Option>(128);
                    qMoveListPool[i] = new List<Option>(128);
                    qTempMovePool[i] = new List<Option>(128);
                }
            }

            zobristHash = CalculateHash(gm.VB);
            currentPly = 0;

            var options = moveListPool[0];
            options.Clear();

            GenerateMoves(options);
            if (options.Count == 0) return null;

            OrderMoves(options);

            Option? bestMove = null;
            int bestScore = -2000000; // int.MinValue yerine güvenlik sınırı
            int alpha = -2000000;
            int beta = 2000000;

            for (int i = 0; i < options.Count; i++)
            {
                var op = options[i];
                var u = MoveMaker.MakeMove(op);

                // KÖK HAMLEDE YASALLIK KONTROLÜ (İlk hamle saçmalamasını çözer!)
                var currentKingSq = activeTurn ? gm.bKingTileIndex : gm.wKingTileIndex;
                if (KingThreat(currentKingSq, gm.VB))
                {
                    MoveMaker.UndoMove(op, u);
                    continue;
                }

                currentPly++;
                int score = -Search(weights, depth - 1, -beta, -alpha);
                currentPly--;

                MoveMaker.UndoMove(op, u);

                score += randomizeValue;

                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = op;
                }

                if (score > alpha)
                {
                    alpha = score;
                }
            }

            if (bestMove.HasValue)
                Debug.Log($"[AI ANALİZİ] En İyi Hamle: {bestMove.Value.Tile1} -> {bestMove.Value.Tile2} | Pozisyon Skoru: {bestScore}");

            return bestMove;
        }
        public static int Search(Weights weights, int depth, int alpha = -2000000, int beta = 2000000)
        {
            if (gm == null) gm = GameManager.Instance;

            ulong currentHash = zobristHash;

            // YAVAŞLAMA ÇÖZÜMÜ 1: Geçmişin sadece son 40 hamlesini tara (Oyun uzadıkça yavaşlamayı engeller)
            int occurrences = 0;
            int checkLimit = Math.Max(0, ZobristHistory.Count - 40);
            for (int i = ZobristHistory.Count - 1; i >= checkLimit; i--)
            {
                if (ZobristHistory[i] == currentHash) occurrences++;
            }

            for (int i = 0; i < SearchHistory.Count; i++)
            {
                if (SearchHistory[i] == currentHash) occurrences++;
            }

            if (occurrences >= 2) return -25;

            var kingSq = activeTurn ? gm.wKingTileIndex : gm.bKingTileIndex;
            bool inCheck = KingThreat(kingSq, gm.VB);

            if (inCheck && depth > 0 && depth < originalDepth + 2 && GetPhase(GameManager.Instance.VB) == GamePhase.Endgame) depth++;

            int ttIndex = Math.Abs((int)(currentHash % TT_SIZE));
            TTEntry ttEntry = TTable[ttIndex];
            Option bestTtMove = default;

            if (ttEntry.Hash == currentHash)
            {
                bestTtMove = ttEntry.BestMove;
                if (ttEntry.Depth >= depth)
                {
                    if (ttEntry.NodeType == 0) return ttEntry.Score;
                    if (ttEntry.NodeType == 1 && ttEntry.Score <= alpha) return alpha;
                    if (ttEntry.NodeType == 2 && ttEntry.Score >= beta) return beta;
                }
            }

            if (depth <= 0) return Quiescence(weights, alpha, beta, 6);

            if (depth >= 3 && !inCheck && GetPhase(gm.VB) != GamePhase.Endgame)
            {
                activeTurn = !activeTurn;
                zobristHash ^= zobristBlackToMove;
                currentPly++;

                int nullScore = -Search(weights, depth - 1 - 2, -beta, -beta + 1);

                currentPly--;
                activeTurn = !activeTurn;
                zobristHash ^= zobristBlackToMove;

                if (nullScore >= beta) return beta;
            }

            int safePly = Math.Max(0, Math.Min(currentPly, 63));
            var options = moveListPool[safePly];
            options.Clear();
            GenerateMoves(options);

            if (options.Count == 0)
            {
                if (inCheck) return -1500000 - depth;
                else return 0;
            }

            OrderMoves(options, bestTtMove);

            int best = -2000000; // int.MinValue YERİNE (Overflow crash hatasını engeller)
            int originalAlpha = alpha;
            Option bestOptionInThisNode = default;
            SearchHistory.Add(currentHash);

            int validMoves = 0; // GEÇERLİ HAMLE SAYACI

            for (int i = 0; i < options.Count; i++)
            {
                var op = options[i];
                var u = MoveMaker.MakeMove(op);

                var currentKingSq = activeTurn ? gm.bKingTileIndex : gm.wKingTileIndex;
                if (KingThreat(currentKingSq, gm.VB))
                {
                    MoveMaker.UndoMove(op, u);
                    continue;
                }

                validMoves++; // Yasal hamle bulundu!
                currentPly++;
                int score = -Search(weights, depth - 1, -beta, -alpha);
                currentPly--;

                MoveMaker.UndoMove(op, u);

                if (score > best)
                {
                    best = score;
                    bestOptionInThisNode = op;
                }
                if (score > alpha) alpha = score;
                if (score >= beta)
                {
                    if (op.MoveType != MoveType.Capture && op.MoveType != MoveType.PECapture && op.MoveType != MoveType.enPassant)
                    {
                        KillerMoves[safePly, 1] = KillerMoves[safePly, 0];
                        KillerMoves[safePly, 0] = op;

                        int pieceIdx = Math.Abs(op.Piece) + (op.Piece > 0 ? 0 : 6);
                        HistoryMoves[pieceIdx, op.Tile2] += depth * depth;

                        // YAVAŞLAMA ÇÖZÜMÜ 2: GEÇMİŞ PUANLARINI TIRAŞLA! 
                        // Aksi takdirde oyunda ilerledikçe bu puanlar Capture (50000) puanını geçer 
                        // ve Alpha-Beta algoritması tamamen çöker, AI aşırı yavaşlar.
                        if (HistoryMoves[pieceIdx, op.Tile2] > 25000)
                        {
                            for (int m = 0; m < 13; m++)
                                for (int n = 0; n < 64; n++)
                                    HistoryMoves[m, n] /= 2;
                        }
                    }
                    break; // return beta yerine break yaparak altta node kaldırmasını sağla!
                }
            }

            SearchHistory.RemoveAt(SearchHistory.Count - 1);

            // EĞER Kİ HİÇBİR HAMLE YASAL DEĞİLSE (Tüm yollar şahı tehlikede bırakıyorsa)
            if (validMoves == 0)
            {
                return inCheck ? -1500000 - depth : 0;
            }

            int nodeType = 0;
            if (best <= originalAlpha) nodeType = 1;
            else if (best >= beta) nodeType = 2;

            TTable[ttIndex] = new TTEntry
            {
                Hash = currentHash,
                Depth = depth,
                Score = best,
                NodeType = nodeType,
                BestMove = bestOptionInThisNode
            };

            return best;
        }
        static void OrderMoves(List<Option> moves, Option ttMove = default)
        {
            for (int i = 0; i < moves.Count; i++)
            {
                var op = moves[i];
                int safePly = Math.Max(0, Math.Min(currentPly, 63));

                // SADECE Gerçekten geçerli bir TT hamlesiyse kıyasla (Tile1=0 bug'ını engeller)
                if ((ttMove.Tile1 != 0 || ttMove.Tile2 != 0) && op.Tile1 == ttMove.Tile1 && op.Tile2 == ttMove.Tile2)
                {
                    op.Score = 1000000;
                }
                else if (KillerMoves[safePly, 0].Tile1 != 0 && op.Tile1 == KillerMoves[safePly, 0].Tile1 && op.Tile2 == KillerMoves[safePly, 0].Tile2)
                {
                    op.Score = 900000;
                }
                else if (KillerMoves[safePly, 1].Tile1 != 0 && op.Tile1 == KillerMoves[safePly, 1].Tile1 && op.Tile2 == KillerMoves[safePly, 1].Tile2)
                {
                    op.Score = 800000;
                }
                else
                {
                    int score = 0;
                    int targetPiece = gm.VB[op.Tile2];

                    if (targetPiece != 0)
                        score += 50000 + (10 * Math.Abs(targetPiece) - Math.Abs(op.Piece));
                    else if (op.MoveType == MoveType.PEGo || op.MoveType == MoveType.PECapture)
                        score += 60000;
                    else if (op.MoveType == MoveType.enPassant)
                        score += 55000;
                    else
                    {
                        int pieceIdx = Math.Abs(op.Piece) + (op.Piece > 0 ? 0 : 6);
                        score += HistoryMoves[pieceIdx, op.Tile2]; // Tıraşlandığı için artık güvenli
                    }

                    op.Score = score;
                }
                moves[i] = op;
            }

            for (int i = 1; i < moves.Count; i++)
            {
                Option key = moves[i];
                int j = i - 1;

                while (j >= 0 && moves[j].Score < key.Score)
                {
                    moves[j + 1] = moves[j];
                    j--;
                }
                moves[j + 1] = key;
            }
        }
        //static int GetMoveScore(Option m, Option ttMove)
        //{
        //    // EĞER BU HAMLE HAFIZADAKİ EN İYİ HAMLEYSE, EN BAŞA AL!
        //    if (m.Tile1 == ttMove.Tile1 && m.Tile2 == ttMove.Tile2) return 1000000;

        //    int score = 0;
        //    int targetPiece = gm.VB[m.Tile2];

        //    if (targetPiece != 0)
        //        score += 10 * Math.Abs(targetPiece) - Math.Abs(m.Piece);
        //    else if (m.MoveType == MoveType.PEGo || m.MoveType == MoveType.PECapture)
        //        score += 1000;
        //    else if (m.MoveType == MoveType.enPassant)
        //        score += 500;
        //    else if (m.MoveType == MoveType.wsRok || m.MoveType == MoveType.wlRok ||
        //             m.MoveType == MoveType.bsRok || m.MoveType == MoveType.blRok)
        //        score += 200;

        //    return score;
        //}
        static int Evaluate(Weights weights)
        {
            var vb = gm.VB;
            var fr = activeTurn ? 1 : -1;
            var en = -fr;

            int frCount = 0; int enCount = 0;
            int psqtScore = 0; int materialScore = 0;

            int frBishops = 0; int enBishops = 0;
            int[] frPawnsInCol = new int[8]; int[] enPawnsInCol = new int[8];

            int openFileScore = 0;
            int aggressionScore = 0;
            int pawnStormScore = 0;
            int outpostBonus = 0;
            int trappedPenalty = 0;
            int mobilityScore = 0;

            int enKingTile = activeTurn ? gm.bKingTileIndex : gm.wKingTileIndex;
            int enKingX = enKingTile % 8; int enKingY = enKingTile / 8;

            int myKingTile = activeTurn ? gm.wKingTileIndex : gm.bKingTileIndex;
            int myKingX = myKingTile % 8; int myKingY = myKingTile / 8;

            GamePhase phase = GetPhase(vb);
            var frPawnTable = fr == 1 ? wpawnTable : bpawnTable;
            var enPawnTable = fr == 1 ? bpawnTable : wpawnTable;
            var frKnightTable = fr == 1 ? wknightTable : bknightTable;
            var enKnightTable = fr == 1 ? bknightTable : wknightTable;
            var frBishopTable = fr == 1 ? wbishopTable : bbishopTable;
            var enBishopTable = fr == 1 ? bbishopTable : wbishopTable;
            var frRookTable = fr == 1 ? wrookTable : brookTable;
            var enRookTable = fr == 1 ? brookTable : wrookTable;
            var frQueenTable = fr == 1 ? wqueenTable : bqueenTable;
            var enQueenTable = fr == 1 ? bqueenTable : wqueenTable;
            var frKingTable = phase == GamePhase.Startgame ? (fr == 1 ? wkingStartgameTable : bkingStartgameTable) : (fr == 1 ? wkingEndgameTable : bkingEndgameTable);
            var enKingTable = phase == GamePhase.Startgame ? (fr == 1 ? bkingStartgameTable : wkingStartgameTable) : (fr == 1 ? bkingEndgameTable : wkingEndgameTable);

            // 1. ANA DÖNGÜ (Sıfır Bilgi Kaybı)
            for (int i = 0; i < 64; i++)
            {
                int p = vb[i];
                if (p == 0) continue;

                int absP = Math.Abs(p);
                int col = i % 8;
                int row = i / 8;

                if (p * fr > 0) // DOST TAŞLAR
                {
                    frTiles[frCount] = i; frPieces[frCount] = p; frCount++;
                    materialScore += GetPieceValue(p);

                    if (absP >= 2 && absP <= 5)
                    {
                        int distance = Math.Max(Math.Abs(col - enKingX), Math.Abs(row - enKingY));
                        aggressionScore += (7 - distance) * 3;

                        int mobCount = FastMobilityCount(i, p, vb);
                        mobilityScore += mobCount * GetMobilityWeight(absP);

                        // Vezir (5) haricindeki taşlar sıkışmış mı diye bak (Kendi taşımız olduğu için EKSİ ceza verilir)
                        if (mobCount == 0 && absP != 5) trappedPenalty -= 25;
                    }

                    if (absP == 1)
                    {
                        psqtScore += frPawnTable[i]; frPawnsInCol[col]++;
                        if (Math.Abs(col - enKingX) <= 2) pawnStormScore += (fr == 1 ? (6 - row) : (row - 1)) * 4;
                    }
                    else if (absP == 2)
                    {
                        psqtScore += frKnightTable[i];
                        bool isAdvanced = fr == 1 ? row <= 3 : row >= 4;
                        int pRow = row + fr;
                        bool protectedByPawn = false;
                        if (pRow >= 0 && pRow <= 7)
                        {
                            if (col > 0 && vb[pRow * 8 + (col - 1)] == fr) protectedByPawn = true;
                            if (col < 7 && vb[pRow * 8 + (col + 1)] == fr) protectedByPawn = true;
                        }
                        if (isAdvanced && protectedByPawn) outpostBonus += 15;
                    }
                    else if (absP == 3) { psqtScore += frBishopTable[i]; frBishops++; }
                    else if (absP == 4) { psqtScore += frRookTable[i]; if (frPawnsInCol[col] == 0) openFileScore += 10; }
                    else if (absP == 5) psqtScore += frQueenTable[i];
                    else if (absP == 6) psqtScore += frKingTable[i];
                }
                else // DÜŞMAN TAŞLAR
                {
                    enTiles[enCount] = i; enPieces[enCount] = p; enCount++;
                    materialScore -= GetPieceValue(p);

                    if (absP >= 2 && absP <= 5)
                    {
                        int distance = Math.Max(Math.Abs(col - myKingX), Math.Abs(row - myKingY));
                        aggressionScore -= (7 - distance) * 3;
                        int mobCount = FastMobilityCount(i, p, vb);
                        mobilityScore -= mobCount * GetMobilityWeight(absP);

                        // Rakip sıkıştıysa bizim için İYİDİR (ARTILANIR)
                        if (mobCount == 0 && absP != 5) trappedPenalty += 25;
                    }

                    if (absP == 1)
                    {
                        psqtScore -= enPawnTable[i]; enPawnsInCol[col]++;
                        if (Math.Abs(col - myKingX) <= 2) pawnStormScore -= (fr == 1 ? (row - 1) : (6 - row)) * 4;
                    }
                    else if (absP == 2)
                    {
                        psqtScore -= enKnightTable[i];
                        bool isAdvanced = fr == 1 ? row >= 4 : row <= 3;
                        int pRow = row - fr;
                        bool protectedByPawn = false;
                        if (pRow >= 0 && pRow <= 7)
                        {
                            if (col > 0 && vb[pRow * 8 + (col - 1)] == -fr) protectedByPawn = true;
                            if (col < 7 && vb[pRow * 8 + (col + 1)] == -fr) protectedByPawn = true;
                        }
                        if (isAdvanced && protectedByPawn) outpostBonus -= 15;
                    }
                    else if (absP == 3) { psqtScore -= enBishopTable[i]; enBishops++; }
                    else if (absP == 4) { psqtScore -= enRookTable[i]; if (enPawnsInCol[col] == 0) openFileScore -= 10; }
                    else if (absP == 5) psqtScore -= enQueenTable[i];
                    else if (absP == 6) psqtScore -= enKingTable[i];
                }
            }

            // 2. STRATEJİK HESAPLAMALAR
            int simplificationScore = 0;
            int totalPiecesLeft = frCount + enCount;
            if (materialScore > 200) simplificationScore = (32 - totalPiecesLeft) * 5;
            else if (materialScore < -200) simplificationScore = -(32 - totalPiecesLeft) * 5;

            int positionalBonus = 0;
            if (frBishops >= 2) positionalBonus += 40;
            if (enBishops >= 2) positionalBonus -= 40;

            for (int col = 0; col < 8; col++)
            {
                if (frPawnsInCol[col] > 1) positionalBonus -= (frPawnsInCol[col] - 1) * 15;
                if (enPawnsInCol[col] > 1) positionalBonus += (enPawnsInCol[col] - 1) * 15;

                bool hasFrLeft = col > 0 && frPawnsInCol[col - 1] > 0;
                bool hasFrRight = col < 7 && frPawnsInCol[col + 1] > 0;
                if (frPawnsInCol[col] > 0 && !hasFrLeft && !hasFrRight) positionalBonus -= frPawnsInCol[col] * 12;

                bool hasEnLeft = col > 0 && enPawnsInCol[col - 1] > 0;
                bool hasEnRight = col < 7 && enPawnsInCol[col + 1] > 0;
                if (enPawnsInCol[col] > 0 && !hasEnLeft && !hasEnRight) positionalBonus += enPawnsInCol[col] * 12;

                if (frPawnsInCol[col] == 0 && enPawnsInCol[col] == 0) openFileScore += 10;
            }

            var (kingEscape, kingShelter, kingExposure, kingCheckPressure) = KingModule(vb, fr);

            // ====================================================================
            // 3. DOĞRUDAN ORANLAMALAR (MATEMATİKSEL KUSURSUZLUK İÇİN)
            // ====================================================================
            int threat = ThreatModule(vb, frTiles, frCount);
            int protection = ProtectionModule(vb, frTiles, frCount);
            int passedPawn = PassedPawnModule(vb, fr, frTiles, frCount);
            int development = DevelopmentModule(vb, fr);
            int tension = TensionModule(vb, frTiles, frCount);

            outpostBonus /= 3;
            trappedPenalty /= 2;
            int psqtAndPos = (psqtScore + positionalBonus + outpostBonus + trappedPenalty) / 4;

            openFileScore /= 4;
            aggressionScore /= 8;
            pawnStormScore /= 4;
            simplificationScore /= 60;
            mobilityScore /= 6;

            // 4. TEMİZ DÖNÜŞ
            return materialScore * weights.Material +
                threat * weights.Threat +
                protection * weights.Protection +
                mobilityScore * weights.Mobility +
                psqtAndPos * weights.PSQT +
                passedPawn * weights.PassedPawn +
                kingEscape * weights.KingWeights.Escape +
                kingShelter * weights.KingWeights.Shelter +
                kingExposure * weights.KingWeights.Exposure +
                kingCheckPressure * weights.KingWeights.CheckPressure +
                development * weights.Development +
                openFileScore * weights.OpenFile +
                aggressionScore * weights.Aggression +
                pawnStormScore * weights.PawnStorm +
                simplificationScore * weights.Simplification +
                tension * weights.Tension;
        }
        #endregion

        #region ModuleMethods
        static int ThreatModule(List<int> vb, int[] activeFrTiles, int count)
        {
            var givenThreat = 0;
            var takenThreat = 0;
            for (int i = 0; i < count; i++)
            {
                int frtile = activeFrTiles[i];
                givenThreat += GivenInfluenceValue(frtile, vb, true);
                takenThreat += TakenInfluenceValue(frtile, vb, true);
            }
            return ((givenThreat * 15 / 100) - (takenThreat * 80 / 100)) / 20;
        }

        static int ProtectionModule(List<int> vb, int[] activeFrTiles, int frCount)
        {
            var givenProtectionThreat = 0;
            var takenProtectionThreat = 0;
            for (int i = 0; i < frCount; i++)
            {
                int frtile = activeFrTiles[i];
                givenProtectionThreat += GivenInfluenceValue(frtile, vb, false);
                takenProtectionThreat += TakenInfluenceValue(frtile, vb, false);
            }
            return (givenProtectionThreat + takenProtectionThreat) / 100;
        }

        static (int escape, int shelter, int exposure, int checkPressure) KingModule(List<int> vb, int fr)
        {
            var gm = GameManager.Instance;
            var kt = fr == 1 ? gm.wKingTileIndex : gm.bKingTileIndex;
            var isw = fr == 1;

            var escapeFeature = GenerateKingMoves(kt, isw, null);

            var shelterFeature = 0;
            for (int i = 0; i < allDir.Length; i++)
            {
                var d = allDir[i];
                var nt = kt + d;
                if (TileExists(nt) && TilesAreAdjacent(kt, nt))
                {
                    int pieceOnTile = vb[nt];
                    if (pieceOnTile * fr > 0)
                    {
                        int absPiece = Math.Abs(pieceOnTile);
                        if (absPiece == 1) shelterFeature += 4;
                        else shelterFeature += 1;
                    }
                }
            }

            var exposureFeature = 0;
            var shortRok = fr == 1 ? gm.wsRok : gm.bsRok;
            var longRok = fr == 1 ? gm.wlRok : gm.blRok;

            if (!shortRok) exposureFeature += 20;
            if (!longRok) exposureFeature += 20;

            var nt1 = kt - fr * 9;
            var nt2 = kt - fr * 8;
            var nt3 = kt - fr * 7;

            if (TileExists(nt1) && TilesAreAdjacent(kt, nt1) && vb[nt1] != fr) exposureFeature += 10;
            if (TileExists(nt2) && TilesAreAdjacent(kt, nt2) && vb[nt2] != fr) exposureFeature += 10;
            if (TileExists(nt3) && TilesAreAdjacent(kt, nt3) && vb[nt3] != fr) exposureFeature += 10;

            exposureFeature += fr == 1 ? wkingEndgameTable[kt] : bkingEndgameTable[kt];
            exposureFeature /= 10;

            var checkPressureFeature = TakenInfluenceValue(kt, vb, true, -1) / 60;

            return (escapeFeature, shelterFeature, -exposureFeature, -checkPressureFeature);
        }
        //static int MobilityModule(int[] activeFrTiles, int frCount, int[] activeEnTiles, int enCount)
        //{
        //    var vb = gm.VB;
        //    var frOptionCount = 0;
        //    var enOptionCount = 0;

        //    // Kendi taşlarımızın hareketliliği
        //    for (int i = 0; i < frCount; i++)
        //    {
        //        frOptionCount += FastMobilityCount(activeFrTiles[i], vb[activeFrTiles[i]], vb) * GetMobilityWeight(vb[activeFrTiles[i]]);
        //    }

        //    // Rakip taşların hareketliliği
        //    for (int i = 0; i < enCount; i++)
        //    {
        //        enOptionCount += FastMobilityCount(activeEnTiles[i], vb[activeEnTiles[i]], vb) * GetMobilityWeight(vb[activeEnTiles[i]]);
        //    }

        //    return (frOptionCount - enOptionCount) / 3;
        //}
        static int PassedPawnModule(List<int> vb, int fr, int[] activeFrTiles, int frCount)
        {
            var result = 0;
            var dir = -fr;
            var en = -fr;
            var scorelist = fr == 1 ? passedpawnScorelistW : passedpawnScorelistB;

            for (int i = 0; i < frCount; i++)
            {
                int frtile = activeFrTiles[i];

                if (vb[frtile] == fr)
                {
                    if (IsPawnPathBlocked(frtile, 7, dir, en, vb)) continue;
                    if (IsPawnPathBlocked(frtile, 8, dir, en, vb)) continue;
                    if (IsPawnPathBlocked(frtile, 9, dir, en, vb)) continue;

                    var rowindex = frtile / 8;
                    result += scorelist[rowindex];
                }
            }
            return result / 3;
        }

        static int DevelopmentModule(List<int> vb, int fr)
        {
            var gm = GameManager.Instance;
            var result = 0;

            if (fr == 1)
            {
                if (vb[57] != 2) result += 8;
                if (vb[62] != 2) result += 8;
                if (vb[58] != 3) result += 8;
                if (vb[61] != 3) result += 8;
                if (result < 16 && vb[59] != 5) result -= 8;
            }
            else
            {
                if (vb[1] != -2) result += 8;
                if (vb[6] != -2) result += 8;
                if (vb[2] != -3) result += 8;
                if (vb[5] != -3) result += 8;
                if (result < 16 && vb[3] != -5) result -= 8;
            }

            var shortRok = fr == 1 ? gm.wsRok : gm.bsRok;
            var longRok = fr == 1 ? gm.wlRok : gm.blRok;

            if (!shortRok) result += 15;
            if (!longRok) result += 15;

            return result / 3;
        }
        static int TensionModule(List<int> vb, int[] activeFrTiles, int count)
        {
            var tensionPenalty = 0;

            for (int i = 0; i < count; i++)
            {
                int frtile = activeFrTiles[i];
                int p = vb[frtile];
                int absPiece = Math.Abs(p);

                if (absPiece < 2 || absPiece > 5) continue; // Sadece At, Fil, Kale, Vezir

                int myPieceVal = GetPieceValue(p);
                int fr = p > 0 ? 1 : -1;

                // At Gerilimi
                if (absPiece == 2)
                {
                    for (int k = 0; k < LDirs.Length; k++)
                    {
                        int nt = frtile + LDirs[k];
                        if (TileExists(nt) && TilesAreLForm(frtile, nt) && vb[nt] * fr < 0)
                        {
                            if (GetPieceValue(vb[nt]) == myPieceVal) tensionPenalty -= 5;
                        }
                    }
                }
                // Kayan Taş Gerilimi (Fil, Kale, Vezir)
                else
                {
                    int[] dirs = absPiece == 3 ? crossDirs : (absPiece == 4 ? strDirs : allDir);
                    for (int k = 0; k < dirs.Length; k++)
                    {
                        int nt = frtile + dirs[k];
                        int prev = frtile;
                        while (TileExists(nt) && TilesAreAdjacent(prev, nt))
                        {
                            if (vb[nt] != 0)
                            {
                                if (vb[nt] * fr < 0 && GetPieceValue(vb[nt]) == myPieceVal) tensionPenalty -= 5;
                                break; // Taşı görünce dur
                            }
                            prev = nt;
                            nt += dirs[k];
                        }
                    }
                }
            }
            return tensionPenalty / 2;
        }
        #endregion

        #region OtherMethods
        static int TakenInfluenceValue(int ct, List<int> vb, bool forThreat, int absPieceVal = -1)
        {
            var result = 0;
            int p = vb[ct];
            if (p == 0) return result;

            var fr = p > 0 ? 1 : -1;
            var en = -fr;

            // Değeri O(1) hızında al
            absPieceVal = absPieceVal is -1 ? GetPieceValue(p) : absPieceVal;

            // 1. Piyon Tehditleri
            var pt1 = ct + 9 * en; var pt2 = ct + 7 * en;
            var pt3 = ct - 7 * en; var pt4 = ct - 9 * en;

            if (forThreat)
            {
                if (TileExists(pt1) && vb[pt1] == en && TilesAreAdjacent(ct, pt1)) result += absPieceVal;
                if (TileExists(pt2) && vb[pt2] == en && TilesAreAdjacent(ct, pt2)) result += absPieceVal;
            }
            else
            {
                if (TileExists(pt3) && vb[pt3] == fr && TilesAreAdjacent(ct, pt3)) result += absPieceVal;
                if (TileExists(pt4) && vb[pt4] == fr && TilesAreAdjacent(ct, pt4)) result += absPieceVal;
            }

            // 2. At Tehditleri
            for (int i = 0; i < LDirs.Length; i++)
            {
                var lt = ct + LDirs[i];
                if (TileExists(lt) && Math.Abs(vb[lt]) == 2 && TilesAreLForm(ct, lt))
                {
                    if (vb[lt] * en > 0 && forThreat) result += absPieceVal;
                    else if (vb[lt] * fr > 0 && !forThreat) result += absPieceVal;
                }
            }

            // 3. Düz Yön Tehditleri (Kale, Vezir)
            for (int i = 0; i < strDirs.Length; i++)
            {
                var nt = ct + strDirs[i];
                var prev = ct;
                while (TileExists(nt) && TilesAreAdjacent(prev, nt))
                {
                    int target = vb[nt];
                    if (target != 0)
                    {
                        int absTarget = Math.Abs(target);
                        if (absTarget == 4 || absTarget == 5)
                        {
                            if (target * fr > 0 && !forThreat) result += absPieceVal;
                            else if (target * en > 0 && forThreat) result += absPieceVal;
                        }
                        break;
                    }
                    prev = nt;
                    nt += strDirs[i];
                }
            }

            // 4. Çapraz Yön Tehditleri (Fil, Vezir)
            for (int i = 0; i < crossDirs.Length; i++)
            {
                var nt = ct + crossDirs[i];
                var prev = ct;
                while (TileExists(nt) && TilesAreAdjacent(prev, nt))
                {
                    int target = vb[nt];
                    if (target != 0)
                    {
                        int absTarget = Math.Abs(target);
                        if (absTarget == 3 || absTarget == 5)
                        {
                            if (target * fr > 0 && !forThreat) result += absPieceVal;
                            else if (target * en > 0 && forThreat) result += absPieceVal;
                        }
                        break;
                    }
                    prev = nt;
                    nt += crossDirs[i];
                }
            }

            return result;
        }

        static int GivenInfluenceValue(int ct, List<int> vb, bool forThreat)
        {
            var result = 0;
            int p = vb[ct];
            if (p == 0) return result;

            var fr = p > 0 ? 1 : -1;
            var en = -fr;
            var absPieceVal = Math.Abs(p);

            // 1. Piyon
            if (absPieceVal == 1)
            {
                var pt1 = ct + 9 * en; var pt2 = ct + 7 * en;
                if (TileExists(pt1) && vb[pt1] != 0 && TilesAreAdjacent(ct, pt1))
                    if ((forThreat && vb[pt1] * en > 0) || (!forThreat && vb[pt1] * fr > 0)) result += GetPieceValue(vb[pt1]);

                if (TileExists(pt2) && vb[pt2] != 0 && TilesAreAdjacent(ct, pt2))
                    if ((forThreat && vb[pt2] * en > 0) || (!forThreat && vb[pt2] * fr > 0)) result += GetPieceValue(vb[pt2]);
            }

            // 2. At
            if (absPieceVal == 2)
            {
                for (int i = 0; i < LDirs.Length; i++)
                {
                    var lt = ct + LDirs[i];
                    if (TileExists(lt) && vb[lt] != 0 && TilesAreLForm(ct, lt))
                        if ((forThreat && vb[lt] * en > 0) || (!forThreat && vb[lt] * fr > 0)) result += GetPieceValue(vb[lt]);
                }
            }

            // 3. Düz (Kale, Vezir)
            if (absPieceVal == 4 || absPieceVal == 5)
            {
                for (int i = 0; i < strDirs.Length; i++)
                {
                    var nt = ct + strDirs[i];
                    var prev = ct;
                    while (TileExists(nt) && TilesAreAdjacent(prev, nt))
                    {
                        if (vb[nt] != 0)
                        {
                            if ((forThreat && vb[nt] * en > 0) || (!forThreat && vb[nt] * fr > 0)) result += GetPieceValue(vb[nt]);
                            break;
                        }
                        prev = nt;
                        nt += strDirs[i];
                    }
                }
            }

            // 4. Çapraz (Fil, Vezir)
            if (absPieceVal == 3 || absPieceVal == 5)
            {
                for (int i = 0; i < crossDirs.Length; i++)
                {
                    var nt = ct + crossDirs[i];
                    var prev = ct;
                    while (TileExists(nt) && TilesAreAdjacent(prev, nt))
                    {
                        if (vb[nt] != 0)
                        {
                            if ((forThreat && vb[nt] * en > 0) || (!forThreat && vb[nt] * fr > 0)) result += GetPieceValue(vb[nt]);
                            break;
                        }
                        prev = nt;
                        nt += crossDirs[i];
                    }
                }
            }

            return result;
        }

        static int GetPieceValue(int p)
        {
            return PieceVals[Math.Abs(p)];
        }
        public static int GetRandomizerMaxValue(int depth)
        {
            return depth switch
            {
                1 => 512,
                2 => 128,
                3 => 32,
                4 => 8,
                5 => 2,
                6 => 0,
                _ => 0
            };
        }
        static int GetMobilityWeight(int p)
        {
            int a = Math.Abs(p);
            return a == 1 ? 1 : (a == 2 || a == 3 ? 3 : (a == 4 ? 5 : (a == 5 ? 9 : 0)));
        }
        static int FastMobilityCount(int t, int piece, List<int> vb)
        {
            int fr = piece > 0 ? 1 : -1;
            int absP = Math.Abs(piece);
            int count = 0;

            if (absP == 1) // Piyon (Sadece düz gidişe baksak hareketlilik için yeterli)
            {
                int nt = t + (8 * (fr == 1 ? -1 : 1));
                if (TileExists(nt) && vb[nt] == 0) count++;
            }
            else if (absP == 2) // At
            {
                for (int i = 0; i < LDirs.Length; i++)
                {
                    int nt = t + LDirs[i];
                    if (TileExists(nt) && TilesAreLForm(t, nt) && vb[nt] * fr <= 0) count++;
                }
            }
            else if (absP >= 3 && absP <= 5) // Fil, Kale, Vezir
            {
                int[] dirs = absP == 3 ? crossDirs : (absP == 4 ? strDirs : allDir);
                for (int i = 0; i < dirs.Length; i++)
                {
                    int nt = t + dirs[i];
                    int prev = t;
                    while (TileExists(nt) && TilesAreAdjacent(prev, nt))
                    {
                        if (vb[nt] == 0) count++;
                        else
                        {
                            if (vb[nt] * fr < 0) count++;
                            break;
                        }
                        prev = nt;
                        nt += dirs[i];
                    }
                }
            }
            return count;
        }
        static Weights GetWeights(GamePhase phase, string silinecek)
        {
            if (phase == GamePhase.Startgame)
            {
                return new Weights
                {
                    Material = 100,      // %100 standart
                    PSQT = 100,          // %100 standart
                    Threat = 100,        // %100 standart
                    Protection = 100,    // %100 standart
                    Mobility = 100,      // %100 standart
                    PassedPawn = 100,    // %100 standart
                    Development = 150,   // Sadece açılışta gelişim dürtüsü biraz yüksek (%150)
                    KingWeights = (
                        Escape: 100,
                        Shelter: 100,
                        Exposure: 100,
                        CheckPressure: 100
                    )
                };
            }
            else if (phase == GamePhase.Midgame)
            {
                return new Weights
                {
                    Material = 100,
                    PSQT = 100,
                    Threat = 100,
                    Protection = 100,
                    Mobility = 100,
                    PassedPawn = 100,
                    Development = 50,    // Gelişim bittiği için önemi azalır
                    KingWeights = (
                        Escape: 100,
                        Shelter: 100,
                        Exposure: 100,
                        CheckPressure: 100
                    )
                };
            }
            else // Endgame (Oyun Sonu)
            {
                return new Weights
                {
                    Material = 100,
                    PSQT = 100,
                    Threat = 100,
                    Protection = 100,
                    Mobility = 100,
                    PassedPawn = 180,    // Sadece oyun sonunda geçer piyon sürüşünü teşvik ediyoruz (%180)
                    Development = 0,
                    KingWeights = (
                        Escape: 120,     // Savaşan aktif şah için kaçış alanını hafif teşvik ediyoruz
                        Shelter: 0,      // Sığınak piyonu kalmadı
                        Exposure: 0,
                        CheckPressure: 100
                    )
                };
            }
        }
        static GamePhase GetPhase(List<int> vb)
        {
            var result = 0;
            // foreach yerine For döngüsü (Sıfır RAM tüketimi)
            for (int i = 0; i < 64; i++)
            {
                int p = vb[i];
                if (Math.Abs(p) >= 2 && Math.Abs(p) <= 5) result += GetPiecePhaseValue(p);
            }

            if (result >= 18) return GamePhase.Startgame;
            if (result >= 8) return GamePhase.Midgame;
            return GamePhase.Endgame;
        }
        static int GetPiecePhaseValue(int p)
        {
            p = Math.Abs(p);
            return p switch
            {
                2 => 1,
                3 => 1,
                4 => 2,
                5 => 4,
                _ => 0
            };
        }
        static bool IsPawnPathBlocked(int frtile, int offset, int dir, int en, List<int> vb)
        {
            int target = frtile + (offset * dir);

            // Eğer hedef kare tahta dışındaysa veya dikey sınırları aşıyorsa kontrol etmeye gerek yoktur
            if (!TileExists(target) || !TilesAreAdjacent(frtile, target))
                return false;

            int current = target;
            while (TileExists(current))
            {
                if (vb[current] == en)
                {
                    return true; // Yol üzerinde düşman piyonu bulundu
                }

                // Piyonun ilerleme yönünde bir adım ileri git (8 kare)
                int next = current + (8 * dir);
                if (!TileExists(next)) break;
                current = next;
            }
            return false;
        }

        // Gerçek oyunda yapılan her hamleden sonra bu fonksiyonu çağırıp tahtayı kaydedeceğiz
        // --- YENİ ZOBRIST HASHING SİSTEMİ (ESKİ GEÇMİŞ KODLARININ YERİNE) ---

        public static void InitializeZobrist()
        {
            var rnd = new System.Random(1073); // Sabit Seed
            for (int square = 0; square < 64; square++)
            {
                for (int piece = 0; piece < 13; piece++)
                {
                    byte[] buffer = new byte[8];
                    rnd.NextBytes(buffer);
                    zobristTable[square, piece] = BitConverter.ToUInt64(buffer, 0);
                }
            }
            // SİYAHIN SIRASINI TEMSİL EDEN RASTGELE SAYI:
            byte[] blackBuffer = new byte[8];
            rnd.NextBytes(blackBuffer);
            zobristBlackToMove = BitConverter.ToUInt64(blackBuffer, 0);
        }

        // Herhangi bir tahtanın Zobrist "parmak izini" (hash) hesaplar
        public static ulong CalculateHash(List<int> vb)
        {
            ulong hash = 0;
            for (int i = 0; i < 64; i++)
            {
                int p = vb[i];
                if (p != 0)
                {
                    int pieceIdx = Math.Abs(p) + (p > 0 ? 0 : 6);
                    hash ^= zobristTable[i, pieceIdx];
                }
            }
            // EĞER SIRA SİYAHTAYSA HASH'İ DEĞİŞTİR:
            if (!activeTurn) hash ^= zobristBlackToMove;

            return hash;
        }
        // Gerçek oyunda hamle yapıldığında tahtanın sayısal parmak izini geçmişe yazar
        public static void RecordBoardState(List<int> vb)
        {
            ZobristHistory.Add(CalculateHash(vb));
        }

        // Yeni oyun başladığında geçmişi temizler
        public static void ClearBoardHistory()
        {
            ZobristHistory.Clear();
        }
        // FIDE Kurallarına Göre Üç Konum Tekrarı (Threefold Repetition) Kontrolü
        public static bool IsGameDrawnByRepetition()
        {
            // Geçmişte en az 9 hamle (yarım hamle) yoksa 3. tekrar olması imkansızdır.
            if (ZobristHistory.Count < 9) return false;

            // O anki (en son eklenen) pozisyonun Hash değeri
            ulong currentHash = ZobristHistory[^1];

            int occurrences = 0;

            // Tüm geçmişi geriye doğru tarıyoruz
            for (int i = 0; i < ZobristHistory.Count; i++)
            {
                if (ZobristHistory[i] == currentHash)
                {
                    occurrences++;

                    // Eğer aynı konum (sıra, taş dizilimi, haklar) 3. kez tekrarlandıysa oyun BERABERLİKTİR!
                    if (occurrences >= 3)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        //public static int GetRepetition3Counter()
        //{
        //    ulong currentHash = ZobristHistory[^1];
        //    int occurrences = 0;

        //    for (int i = 0; i < ZobristHistory.Count; i++)
        //    {
        //        if (ZobristHistory[i] == currentHash)
        //        {
        //            occurrences++;
        //        }
        //    }

        //    return occurrences;
        //}
        public static bool IsDrawByInsufficientMaterial()
        {
            var vb = GameManager.Instance.VB;
            int bishops = 0;
            int knights = 0;

            foreach (int piece in vb)
            {
                switch (Math.Abs(piece))
                {
                    case 1: // Pawn
                    case 4: // Rook
                    case 5: // Queen
                        return false;

                    case 2: // Knight
                        knights++;
                        break;

                    case 3: // Bishop
                        bishops++;
                        break;
                }
            }
            if (bishops == 2) return TileIsWhite(vb.IndexOf(3)) == TileIsWhite(vb.IndexOf(-3));
            else if (bishops + knights <= 2) return true;

            return false;
        }
        static bool TileIsWhite(int index) => (index + index / 8) % 2 == 1;
        public static void CacheEnPassantStatus()
        {
            for (int i = 0; i < 64; i++)
            {
                epStatus[i] = false;
                var tile = GetTile(i);
                if (tile != null && tile.CurrentPiece != null)
                {
                    var pawnComponent = tile.CurrentPiece.GetComponent<Pawn>();
                    if (pawnComponent != null && pawnComponent.EnPassable)
                    {
                        epStatus[i] = true;
                    }
                }
            }
        }
        public static bool CheckAgreementOffer()
        {
            if (GameManager.Instance.TurnAtAI && GetPhase(GameManager.Instance.VB) != GamePhase.Startgame)
            {
                if (GameManager.Instance.IsWhitePlayer) return GameManager.Instance.VB.Sum() >= -2;
                else return GameManager.Instance.VB.Sum() >= 2;
            }
            return false;
        }
        //public static void ClearTT()
        //{
        //    Array.Clear(TTable, 0, TT_SIZE);
        //}
        public static ulong GetPieceHash(int square, int piece)
        {
            if (piece == 0) return 0;
            // Beyazlar 1-6, Siyahlar 7-12 indekslerine oturur. (0 boş kare kalır)
            int pieceIdx = Math.Abs(piece) + (piece > 0 ? 0 : 6);
            return zobristTable[square, pieceIdx];
        }
        public static void TogglePieceHash(int square, int piece)
        {
            zobristHash ^= GetPieceHash(square, piece);
        }
        #endregion

        #region PieceMethods

        static int GenerateSlidingMoves(int t, bool isw, int[] dirs, List<Option> options = null, bool captureOnly = false)
        {
            int moveCount = 0;
            var vb = gm.VB;
            var frkt = isw ? gm.wKingTileIndex : gm.bKingTileIndex;
            var en = isw ? -1 : 1;
            var pieceValue = vb[t];

            foreach (var d in dirs)
            {
                int prev = t;
                int nt = t + d;

                while (TileExists(nt) && TilesAreAdjacent(prev, nt))
                {
                    int targetPiece = vb[nt];

                    if (targetPiece == 0 && !captureOnly) // Boş kare
                    {
                        if (CanMove(t, nt, frkt))
                        {
                            moveCount++;
                            if (options != null)
                            {
                                options.Add(new Option { Tile1 = t, Tile2 = nt, Piece = pieceValue, MoveType = MoveType.None });
                            }
                        }
                    }
                    else if (targetPiece * en > 0) // Taş kırma
                    {
                        if (CanMove(t, nt, frkt))
                        {
                            moveCount++;
                            if (options != null)
                            {
                                options.Add(new Option { Tile1 = t, Tile2 = nt, Piece = pieceValue, MoveType = MoveType.Capture });
                            }
                        }
                        break; // Taşın arkasına geçemez
                    }
                    else break; // Dost taş, dur

                    prev = nt;
                    nt += d;
                }
            }
            return moveCount;
        }

        // Sürgülü Taşların Çağrıları
        static int GenerateBishopMoves(int t, bool isw, List<Option> options = null, bool captureOnly = false)
        {
            return GenerateSlidingMoves(t, isw, crossDirs, options, captureOnly);
        }

        static int GenerateRookMoves(int t, bool isw, List<Option> options = null, bool captureOnly = false)
        {
            return GenerateSlidingMoves(t, isw, strDirs, options, captureOnly);
        }

        static int GenerateQueenMoves(int t, bool isw, List<Option> options = null, bool captureOnly = false)
        {
            return GenerateSlidingMoves(t, isw, allDir, options, captureOnly);
        }
        static int GenerateKnightMoves(int t, bool isw, List<Option> options = null, bool captureOnly = false)
        {
            int moveCount = 0;
            var vb = gm.VB;
            var frkt = isw ? gm.wKingTileIndex : gm.bKingTileIndex;
            var en = isw ? -1 : 1;
            var pieceValue = vb[t];

            foreach (var l in LDirs)
            {
                var nt = t + l;
                if (TileExists(nt) && TilesAreLForm(t, nt))
                {
                    int targetPiece = vb[nt];
                    if (targetPiece == 0 && !captureOnly)
                    {
                        if (CanMove(t, nt, frkt))
                        {
                            moveCount++;
                            if (options != null)
                                options.Add(new Option { Tile1 = t, Tile2 = nt, Piece = pieceValue, MoveType = MoveType.None });
                        }
                    }
                    else if (targetPiece * en > 0)
                    {
                        if (CanMove(t, nt, frkt))
                        {
                            moveCount++;
                            if (options != null)
                                options.Add(new Option { Tile1 = t, Tile2 = nt, Piece = pieceValue, MoveType = MoveType.Capture });
                        }
                    }
                }
            }
            return moveCount;
        }
        static int GeneratePawnMoves(int t, bool isw, List<Option> options = null, bool captureOnly = false)
        {
            int moveCount = 0;
            var vb = gm.VB;
            var frkt = isw ? gm.wKingTileIndex : gm.bKingTileIndex;
            var dir = isw ? -1 : 1;
            var en = dir;
            var pieceValue = vb[t];

            int nt1 = t + (8 * dir);
            int nt2 = t + 2 * (8 * dir);
            int ct1 = t + (7 * dir);
            int ct2 = t + (9 * dir);

            // 1. İleri İlerleme
            if (TileExists(nt1) && vb[nt1] == 0 && !captureOnly)
            {
                if (CanMove(t, nt1, frkt))
                {
                    moveCount++;
                    if (options != null)
                    {
                        bool isPromotion = (isw && nt1 / 8 == 0) || (!isw && nt1 / 8 == 7);
                        options.Add(new Option { Tile1 = t, Tile2 = nt1, Piece = pieceValue, MoveType = isPromotion ? MoveType.PEGo : MoveType.None });
                    }

                    // Çift İlerleme
                    bool isStartingRow = (isw && t / 8 == 6) || (!isw && t / 8 == 1);
                    if (isStartingRow && TileExists(nt2) && vb[nt2] == 0)
                    {
                        if (CanMove(t, nt2, frkt))
                        {
                            moveCount++;
                            if (options != null)
                                options.Add(new Option { Tile1 = t, Tile2 = nt2, Piece = pieceValue, MoveType = MoveType.None });
                        }
                    }
                }
            }

            // 2. Taş Kırma
            int[] captureTargets = { ct1, ct2 };
            foreach (var ct in captureTargets)
            {
                if (TileExists(ct) && vb[ct] * en > 0 && TilesAreAdjacent(t, ct))
                {
                    if (CanMove(t, ct, frkt))
                    {
                        moveCount++;
                        if (options != null)
                        {
                            bool isPromotion = (isw && ct / 8 == 0) || (!isw && ct / 8 == 7);
                            options.Add(new Option { Tile1 = t, Tile2 = ct, Piece = pieceValue, MoveType = isPromotion ? MoveType.PECapture : MoveType.Capture });
                        }
                    }
                }
            }

            // 3. Geçerken Alma (En Passant)
            if ((isw && t / 8 == 3) || (!isw && t / 8 == 4))
            {
                int[] epTargets = { t + (9 * dir), t + (7 * dir) };
                foreach (var ept in epTargets)
                {
                    int epPawnTile = ept - 8 * dir;
                    if (TileExists(ept) && vb[ept] == 0 && TilesAreAdjacent(t, ept))
                    {
                        if (TileExists(epPawnTile) && vb[epPawnTile] == en)
                        {
                            // --- ARTIK UNITY API ÇAĞRISI YOK, %100 THREAD-SAFE ---
                            if (epStatus[epPawnTile])
                            {
                                if (CanMoveEnPassant(t, ept, frkt))
                                {
                                    moveCount++;
                                    if (options != null)
                                        options.Add(new Option { Tile1 = t, Tile2 = ept, Piece = pieceValue, MoveType = MoveType.enPassant });
                                }
                            }
                        }
                    }
                }
            }

            return moveCount;
        }
        static int GenerateKingMoves(int t, bool isw, List<Option> options = null, bool captureOnly = false)
        {
            int moveCount = 0;
            var vb = gm.VB;
            var enkt = isw ? gm.bKingTileIndex : gm.wKingTileIndex;
            var en = isw ? -1 : 1;
            var pieceValue = vb[t];

            // Standart Şah Hamleleri
            foreach (var dir in allDir)
            {
                var curop = t + dir;
                if (TileExists(curop) && TilesAreAdjacent(t, curop))
                {
                    // Şahların karşı karşıya gelmesini önleyen matematiksel kontrol (Sıfır Liste Tahsisi)
                    bool isTooCloseToEnemyKing = curop == enkt || (TileExists(enkt) && TilesAreAdjacent(enkt, curop));
                    if (isTooCloseToEnemyKing) continue;

                    if (CanMove(t, curop, t))
                    {
                        int targetPiece = vb[curop];
                        if (targetPiece == 0 && !captureOnly)
                        {
                            moveCount++;
                            if (options != null)
                                options.Add(new Option { Tile1 = t, Tile2 = curop, Piece = pieceValue, MoveType = MoveType.None });
                        }
                        else if (targetPiece * en > 0)
                        {
                            moveCount++;
                            if (options != null)
                                options.Add(new Option { Tile1 = t, Tile2 = curop, Piece = pieceValue, MoveType = MoveType.Capture });
                        }
                    }
                }
            }

            // ROK KONTROLLERİ
            if (isw)
            {
                if (gm.wsRok && vb[61] == 0 && vb[62] == 0 &&
                    !KingThreatOnlyTile(60, en, vb) && !KingThreatOnlyTile(61, en, vb) && !KingThreatOnlyTile(62, en, vb))
                {
                    moveCount++;
                    if (options != null)
                        options.Add(new Option { Tile1 = 60, Tile2 = 62, Piece = pieceValue, MoveType = MoveType.wsRok });
                }

                if (gm.wlRok && vb[59] == 0 && vb[58] == 0 && vb[57] == 0 &&
                    !KingThreatOnlyTile(60, en, vb) && !KingThreatOnlyTile(59, en, vb) && !KingThreatOnlyTile(58, en, vb))
                {
                    moveCount++;
                    if (options != null)
                        options.Add(new Option { Tile1 = 60, Tile2 = 58, Piece = pieceValue, MoveType = MoveType.wlRok });
                }
            }
            else
            {
                if (gm.bsRok && vb[5] == 0 && vb[6] == 0 &&
                    !KingThreatOnlyTile(4, en, vb) && !KingThreatOnlyTile(5, en, vb) && !KingThreatOnlyTile(6, en, vb))
                {
                    moveCount++;
                    if (options != null)
                        options.Add(new Option { Tile1 = 4, Tile2 = 6, Piece = pieceValue, MoveType = MoveType.bsRok });
                }

                if (gm.blRok && vb[1] == 0 && vb[2] == 0 && vb[3] == 0 &&
                    !KingThreatOnlyTile(4, en, vb) && !KingThreatOnlyTile(3, en, vb) && !KingThreatOnlyTile(2, en, vb))
                {
                    moveCount++;
                    if (options != null)
                        options.Add(new Option { Tile1 = 4, Tile2 = 2, Piece = pieceValue, MoveType = MoveType.blRok });
                }
            }

            return moveCount;
        }

        #endregion
    }

    public enum GamePhase
    {
        Startgame,
        Midgame,
        Endgame
    }
    public struct Weights
    {
        public int Material;
        public int Threat;
        public int Protection;
        public int Mobility;
        public int PSQT;
        public int PassedPawn;
        public (int Escape, int Shelter, int Exposure, int CheckPressure) KingWeights;
        public int Development;
        public int Tension;
        public int Aggression;
        public int PawnStorm;
        public int OpenFile;
        public int Simplification;
    }// TT (Transposition Table) için giriş yapısı
    public struct TTEntry
    {
        public ulong Hash;
        public int Depth;
        public int Score;
        public int NodeType; // 0: Exact, 1: Alpha (Upper Bound), 2: Beta (Lower Bound)
        public Option BestMove;
    }
    [Flags]
    public enum MoveType
    {
        None = 0,
        Capture = 1,
        PEGo = 2,
        PECapture = 4,
        wsRok = 8,
        wlRok = 16,
        bsRok = 32,
        blRok = 64,
        enPassant = 128
    }
}
