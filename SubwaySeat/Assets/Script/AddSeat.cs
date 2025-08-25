using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AddSeat : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        CommonStruct.Instance.lineInfo.Clear();
    }

    public void OnClickAddSeat()
    {
        CommonStruct.Instance.lineInfo.UserInfoID = 1;
        CommonStruct.Instance.lineInfo.Line = "2";
        CommonStruct.Instance.lineInfo.LineDetail = "2-3";
        CommonStruct.Instance.lineInfo.LineDirection = "강남역";
        CommonStruct.Instance.lineInfo.Seat = "3-1";
        CommonStruct.Instance.lineInfo.LastStation = "신림역";
        CommonStruct.Instance.lineInfo.InsertTime = DateTime.Now;
        
        ControlFireBase.Instance.WriteDataSeat();
        
    }

    public void OnClickSelectSeat()
    {
        CommonStruct.Instance.lineInfo.UserInfoID = 1;
        CommonStruct.Instance.lineInfo.Line = "2";
        CommonStruct.Instance.lineInfo.LineDetail = "2-3";
        CommonStruct.Instance.lineInfo.LineDirection = "강남역";
        CommonStruct.Instance.lineInfo.Seat = "3-1";
        CommonStruct.Instance.lineInfo.LastStation = "신림역";
        CommonStruct.Instance.lineInfo.InsertTime = DateTime.Now;
        ControlFireBase.Instance.ReadSeat();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
