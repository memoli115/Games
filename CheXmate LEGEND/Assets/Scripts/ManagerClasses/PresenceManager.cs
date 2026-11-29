using System;
using System.Collections.Generic;
using UnityEngine;
using Firebase.Firestore;
using Assets.Scripts;

public class PresenceManager : MonoBehaviour
{
    public static PresenceManager instance;

    private float heartbeatInterval = 30f; // 30 saniye
    private float timer = 0f;
    private string userId;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void Init(string uid)
    {
        userId = uid;
        UpdateLastSeen(); // Oyuna girince true
    }

    private void Update()
    {
        if (string.IsNullOrEmpty(userId)) return;
        
        timer += Time.deltaTime;
        if (timer >= heartbeatInterval)
        {
            timer = 0f;
            UpdateLastSeen();
        }
    }

    private async void UpdateLastSeen()
    {
        DocumentReference userRef = FirebaseFirestore.DefaultInstance.Collection("users").Document(userId);
        Dictionary<string, object> data = new Dictionary<string, object>
        {
            { "LastSeen", Timestamp.GetCurrentTimestamp() },
        };
        await userRef.UpdateAsync(data);
    }

}

