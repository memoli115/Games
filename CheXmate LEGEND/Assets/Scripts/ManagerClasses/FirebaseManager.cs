using Firebase.Firestore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts.ManagerClasses
{
    public class FirebaseManager : MonoBehaviour
    { 
    }

    [FirestoreData]
    public class PlayerProfile
    {
        [FirestoreProperty] public string Username { get; set; }
        [FirestoreProperty] public string AvatarName { get; set; }
        [FirestoreProperty] public int RankNumber { get; set; }
        [FirestoreProperty] public Timestamp LastSeen { get; set; }
        [FirestoreProperty] public List<Friend> Friends { get; set; }
        [FirestoreProperty] public List<Friend> FriendRequests { get; set; }
        [FirestoreProperty] public List<GameInvite> GameInvites { get; set; }
        [FirestoreProperty] public Stats PlayerStats { get; set; }
        [FirestoreProperty] public List<Message> Messages { get; set; }
        [FirestoreProperty] public List<Notification> Notifications { get; set; }
        [FirestoreProperty] public List<Achievement> Achievements { get; set; }
        [FirestoreProperty] public List<int> ShownAchievements { get; set; }
        [FirestoreProperty] public string ActiveDeviceId { get; set; }
    }

    [FirestoreData]
    public class Friend
    {
        [FirestoreProperty] public string UserID { get; set; }
    }
    
    [FirestoreData]
    public class Achievement
    {
        [FirestoreProperty] public int AchievementId { get; set; }
        [FirestoreProperty] public int Progress { get; set; }
    }

    [FirestoreData]
    public class GameInvite
    {
        [FirestoreProperty] public string Username { get; set; }
        [FirestoreProperty] public string RoomName { get; set; }
    }

    [FirestoreData]
    public class Message
    {
        [FirestoreProperty] public string UserId { get; set; }
        [FirestoreProperty] public string Content { get; set; }
        [FirestoreProperty] public DateTime Date { get; set; }
        [FirestoreProperty] public bool IsRead { get; set; }
    }

    [FirestoreData]
    public class Notification
    {
        [FirestoreProperty] public string Header { get; set; }
        [FirestoreProperty] public string Content { get; set; }
        [FirestoreProperty] public DateTime Date { get; set; }
        [FirestoreProperty] public bool IsRead { get; set; }
    }

    [FirestoreData]
    public class Stats
    {
        [FirestoreProperty] public int TotalScore { get; set; }

        //VS AI
        [FirestoreProperty] public int AIGames { get; set; }
        [FirestoreProperty] public int AITotalScore { get; set; }
        [FirestoreProperty] public int AIBestScore { get; set; }
        [FirestoreProperty] public float AIScorePerGame { get; set; }
        [FirestoreProperty] public int AIWins { get; set; }
        [FirestoreProperty] public int AIDraws { get; set; }
        [FirestoreProperty] public int AILosses { get; set; }
        [FirestoreProperty] public int AICaptureCount { get; set; }
        [FirestoreProperty] public float AICapturePerGame { get; set; }

        //PVP
        [FirestoreProperty] public int PVPGames { get; set; }
        [FirestoreProperty] public int PVPTotalScore { get; set; }
        [FirestoreProperty] public int PVPBestScore { get; set; }
        [FirestoreProperty] public float PVPScorePerGame { get; set; }
        [FirestoreProperty] public int PVPWins { get; set; }
        [FirestoreProperty] public int PVPDraws { get; set; }
        [FirestoreProperty] public int PVPLosses { get; set; }
        [FirestoreProperty] public int PVPCaptureCount { get; set; }
        [FirestoreProperty] public float PVPCapturePerGame { get; set; }
    }
}
