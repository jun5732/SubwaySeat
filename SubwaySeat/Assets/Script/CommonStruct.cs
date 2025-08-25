using System;
using System.Collections;
using System.Collections.Generic;
using M2S;
using UnityEngine;


/*
 * <사용자 정보>
 * 핸드폰 번호
 * 별명
 * 포인트
 * 카카오톡?
 */
/*
 * 등록 정보
 * 사용 정보
 */
/*
 * <호선 정보>
 * 호선
 * 현 위치
 * 호수
 * 자리 위치
 * 내리는 역
 */

public class CommonStruct : SingletonMonoBehaviour<CommonStruct>
{
 public UserInfo userInfo = new UserInfo();
 public LineInfo lineInfo = new LineInfo();
 public List<LineInfo> lineInfoSelectList = new List<LineInfo>();
 
/*
 * <사용자 정보>
 * 핸드폰 번호
 * 별명
 * 포인트
 * 카카오톡?
 */
    public class UserInfo
    {
     public int id;
     public string phone;
     public string name;
     public float point;
    }
    
    
    
    /*
     * <호선 정보>
     * 사용자 번호
     * 호선
     * 방향
     * 호수
     * 자리 위치
     * 내리는 역
     * 등록 일시
     */
    public class LineInfo
    {
     public int UserInfoID;   //사용자 번호
     public string Line;      // 호선
     public string LineDirection; // 방향
     public string LineDetail;    // 호수
     public string Seat;         // // 자리 위치
     public string LastStation;  // 내리는 역
     public DateTime InsertTime; // 등록 일시

     public void Clear()
     {
      UserInfoID = -1;
      Line = LineDetail = LineDirection = Seat = LastStation = "";
      InsertTime = DateTime.Now;
     }
    }
    
    
    
}
