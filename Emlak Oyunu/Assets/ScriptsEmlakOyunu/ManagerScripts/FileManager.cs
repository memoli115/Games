using System.IO;
using UnityEngine;

public class FileManager : MonoBehaviour
{
    static string playerInfoFilePath;

    void Start()
    {
        Initialize();
    }

    public static void SavePlayerInfo(string index, string username, int piece)
    {
        var file = new FileStream(playerInfoFilePath, FileMode.Truncate);
        var sw = new StreamWriter(file);
        sw.Write(index + "|" + username + "|" + piece);
        sw.Close();
        file.Close();
    }

    public static (int index, string username, int pieceColor) ReadPlayerInfo()
    {
        int index = 0;
        string username = string.Empty;
        int piece = 0;
        var file = new FileStream(playerInfoFilePath, FileMode.Open);
        var sr = new StreamReader(file);
        while (!sr.EndOfStream)
        {
            var line = sr.ReadLine();
            if (line != null && line.Trim().Length > 3)
            {
                var list = line.Split("|");
                index = int.Parse(list[0]);
                username = list[1];
                piece = int.Parse(list[2]);
            }
        }
        sr.Close();
        file.Close();
        return (index, username, piece);
    }

    public static void SaveTransaction(Transaction transaction)
    {
        return;
        FileStream fs = new FileStream(@"C:\Users\ibrah\OneDrive\Masaüstü\transactions.txt", FileMode.Append);
        StreamWriter sw = new StreamWriter(fs);
        sw.WriteLine("From: " + transaction.FromName + " | To: " + transaction.ToName + " | Amount: " + transaction.Amount + " | Type: " + transaction.TransactionType + " | Cur. TL: " + AccessUtility.TurnedOnPlayer.Entities.Tl);
        sw.Close();
        fs.Close();
    }
    public static void SaveCustom(string text)
    {
        FileStream fs = new FileStream(@"C:\Users\ibrah\OneDrive\Masaüstü\custom.txt", FileMode.Truncate);
        StreamWriter sw = new StreamWriter(fs);
        sw.WriteLine(text);
        sw.Close();
        fs.Close();
    }
    public void Initialize()
    {
        playerInfoFilePath = Path.Combine(Application.persistentDataPath, "playerInfo.txt");

        if (!File.Exists(playerInfoFilePath))
        {
            TextAsset defaultInfos = Resources.Load<TextAsset>("playerInfo");
            File.WriteAllText(playerInfoFilePath, defaultInfos.text);
        }
    }

}
