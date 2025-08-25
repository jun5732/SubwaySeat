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
 * 핸드폰 번호
 * 포인트 
 * 카카오톡? 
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
    public void WriteDataSeat()
    {
        DocumentReference docRef = db.Collection(CommonStruct.Instance.lineInfo.Line).Document(CommonStruct.Instance.lineInfo.LastStation);
        Dictionary<string, object> user = new Dictionary<string, object>
        {
                { "UserInfoID", CommonStruct.Instance.lineInfo.UserInfoID },
                { "Line", CommonStruct.Instance.lineInfo.Line },
                { "LineDetail", CommonStruct.Instance.lineInfo.LineDetail },
                { "LineDirection", CommonStruct.Instance.lineInfo.LineDirection },
                { "Seat", CommonStruct.Instance.lineInfo.Seat },
                { "LastStation", CommonStruct.Instance.lineInfo.LastStation },
                { "InsertTime", CommonStruct.Instance.lineInfo.InsertTime },
        };
        docRef.SetAsync(user).ContinueWithOnMainThread(task => {
                Debug.Log("Added data to the alovelace document in the users collection.");
        });
    }

    public void ReadSeat()
    {
        CollectionReference usersRef = db.Collection(CommonStruct.Instance.lineInfo.Line);
        CommonStruct.Instance.lineInfoSelectList.Clear();
            
        usersRef.GetSnapshotAsync().ContinueWithOnMainThread(task =>
        {
            QuerySnapshot snapshot = task.Result;
            foreach (DocumentSnapshot document in snapshot.Documents)
            {
                Debug.Log(String.Format("User: {0}", document.Id));
                Dictionary<string, object> documentDictionary = document.ToDictionary();
                
                CommonStruct.LineInfo lineInfo = new CommonStruct.LineInfo();
                
                if (documentDictionary.ContainsKey("UserInfoID"))
                {
                    lineInfo.UserInfoID = int.Parse(documentDictionary["UserInfoID"].ToString());
                }
                
                if (documentDictionary.ContainsKey("Line"))
                {
                    lineInfo.Line = documentDictionary["Line"].ToString();
                }
                if (documentDictionary.ContainsKey("LineDetail"))
                {
                    lineInfo.LineDetail = documentDictionary["LineDetail"].ToString();
                }
                if (documentDictionary.ContainsKey("LineDirection"))
                {
                    lineInfo.LineDirection = documentDictionary["LineDirection"].ToString();
                }
                if (documentDictionary.ContainsKey("Seat"))
                {
                    lineInfo.Seat = documentDictionary["Seat"].ToString();
                }
                if (documentDictionary.ContainsKey("LastStation"))
                {
                    lineInfo.LastStation = documentDictionary["LastStation"].ToString();
                }
                if (documentDictionary.ContainsKey("InsertTime"))
                {
                    lineInfo.InsertTime = DateTime.Parse(documentDictionary["InsertTime"].ToString());
                }
                
                
                CommonStruct.Instance.lineInfoSelectList.Add(lineInfo);
                print(document);
                // Debug.Log(String.Format("First: {0}", documentDictionary["First"]));
                //
                // Debug.Log(String.Format("Last: {0}", documentDictionary["Last"]));
                // Debug.Log(String.Format("Born: {0}", documentDictionary["Born"]));
            }

            Debug.Log("Read all data from the users collection.");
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
