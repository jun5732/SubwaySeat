using System;
using System.Collections;
using System.Collections.Generic;
using Firebase;
using Firebase.Extensions;
using Firebase.Firestore;
using M2S;
using UnityEngine;

/*
 * <사용자 정보>
 */
/*
 * <호선 정보>
 * 호선
 * 현 위치
 * 호수
 * 자리 위치
 * 내리는 역
 */

public class ControlFireBase : SingletonMonoBehaviour<ControlFireBase>
{
    FirebaseFirestore db;
    
    protected override void OnAwakeSingleton()
    {
        base.OnAwakeSingleton();
        ConnectFireBase();
        DontDestroyOnLoad(gameObject);
    }
    
    public void ConnectFireBase()
    {
        db = FirebaseFirestore.DefaultInstance;
    }
    public void WriteData()
    {
        Debug.Log("SSSS Firebase Add Data.");
        DocumentReference docRef = db.Collection("Seat").Document("Data");
        Dictionary<string, object> user = new Dictionary<string, object>
        {
                { "Line", "3" },
                { "Position", "2-3" },
                { "Seat", "Seat" },
                { "LastStation", "강남" },
        };
        docRef.SetAsync(user).ContinueWithOnMainThread(task => {
                Debug.Log("Added data to the alovelace document in the users collection.");
        });
    }

    public void WriteData2()
    {
        DocumentReference docRef = db.Collection("users").Document("aturing");
        Dictionary<string, object> user = new Dictionary<string, object>
        {
                { "First", "Alan" },
                { "Middle", "Mathison" },
                { "Last", "Turing" },
                { "Born", 1912 }
        };
        docRef.SetAsync(user).ContinueWithOnMainThread(task => {
                Debug.Log("Added data to the aturing document in the users collection.");
        });
    }

    public void ReadData()
    {
        Debug.Log("SSSS Firebase Read Data.");
        CollectionReference usersRef = db.Collection("users");
        usersRef.GetSnapshotAsync().ContinueWithOnMainThread(task =>
        {
            QuerySnapshot snapshot = task.Result;
            foreach (DocumentSnapshot document in snapshot.Documents)
            {
                Debug.Log(String.Format("User: {0}", document.Id));
                Dictionary<string, object> documentDictionary = document.ToDictionary();
                Debug.Log(String.Format("First: {0}", documentDictionary["First"]));
                if (documentDictionary.ContainsKey("Middle"))
                {
                Debug.Log(String.Format("Middle: {0}", documentDictionary["Middle"]));
                }

                Debug.Log(String.Format("Last: {0}", documentDictionary["Last"]));
                Debug.Log(String.Format("Born: {0}", documentDictionary["Born"]));
            }

            Debug.Log("Read all data from the users collection.");
        });
    }
}
