using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
//using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEditor;
using UnityEngine;
using TMPro;
using Meta.XR.BuildingBlocks;

public class maintable : MonoBehaviour
{
    //public TableMoveZhandle TableMovezhandleReference;
    public float tableSpeed_A;// 台の移動速度.自動 かつ 変化を緩やかにするため  補正値0.005f 展示用に0.05f
    //public float speedH = 0.5f;// 台の移動速度.手動
    [SerializeField] private List<TMP_Text> tMP_Texts;
    public float minX = -0.95f;
    public float maxX = -0.15f;
    public bool isMovingForward = false; // swithingleverチェックによる前方移動中かどうかのフラグ
    public bool isMovingBackward = false; // swithingleverチェックによる後方移動中かどうかのフラグ
    public ATlever aTlever;
    public Switchinglever switchinglever;
    public ObjectRotator objectRotator;
    public StartJudge startJudge;
    public bool atbool;
    public bool auto;
    public bool hand;
    public enum _enum {left,right,Neutral};
    public _enum swenum = _enum.left;// swithingleverチェック　自動送りの移動方向
    public PowerFeedChangeDial _PowerFeedChangeDial;
    public enum ChangeDialEnum
   {
    grabbed,
    A1, A2, A3, A4, A5, A6, A7, A8,
    B1, B2, B3, B4, B5, B6, B7, B8,
    C1, C2, C3, C4, C5, C6, C7, C8,
    D1, D2, D3, D4, D5, D6, D7, D8,
    }
    public float[] _changeDialEnum = new float[] 
    {
    0,//grabbed
    4.0f, 4.50f, 4.75f, 5.00f, 5.50f, 6.00f, 6.50f, 7.00f,//A
    2.0f, 2.25f, 0.00f, 2.50f, 2.75f, 3.00f, 3.25f, 3.50f,//B
    1.0f, 0.00f, 0.00f, 1.25f, 0.00f, 1.50f, 0.00f, 1.75f,//C
    0.5f, 0.00f, 0.00f, 0.00f, 0.00f, 0.75f, 0.00f, 0.00f,//D
    };
    [SerializeField] private ChangeDialEnum ChangeDialEnumValue = ChangeDialEnum.grabbed;
    //private float feedspeed;
    public float speedSum;
    [SerializeField] private GameObject _zhandlecenter_reset_HandGrab;
    [SerializeField] private GameObject _switchinglever_HandGrab;

    //[SerializeField] private List<TMP_Text> tMP_Texts; // デバック用

    void Start(){
        //transform.position = new Vector3();
        //maxX = transform.position.x;
    }
    
    void Update()
    { 
        tMP_Texts[0].text =_changeDialEnum[(int)_PowerFeedChangeDial.DialSpeed(false)].ToString() + "f";//　表示用 送り速度係数
        
        
        atbool = aTlever.aTlever();
        if(atbool)
        {
            _zhandlecenter_reset_HandGrab.SetActive(false);
            _switchinglever_HandGrab.SetActive(false);
            if(startJudge.startjudge() == true)
            {
                Auto();
                auto = true;
                hand = false;
            }  
        }
        else if(!atbool)
        {
            _zhandlecenter_reset_HandGrab.SetActive(true);
            _switchinglever_HandGrab.SetActive(true);
            Hand();
            hand = true;
            auto = false;
        }

    }

    void Auto()//maintable自動操作中にmaintableが移動する
    {
        swenum = switchinglever.switchinglever();
        ChangeDialEnumValue =_PowerFeedChangeDial.DialSpeed(false);
        speedSum = _changeDialEnum[(int)ChangeDialEnumValue] * tableSpeed_A; // 台の移動速度を計算

        // swithingleverチェック
        if (swenum == _enum.left)
        {
            isMovingForward = !isMovingForward;
            isMovingBackward = false; // 前方移動時は後方移動をキャンセル
        }
        if (swenum == _enum.right)
        {
            isMovingBackward = !isMovingBackward;
            isMovingForward = false; // 後方移動時は前方移動をキャンセル
        }
        
        // 移動処理
        if(isMovingForward)
        {
            // x軸方向に一定速度で前方に移動
            transform.Translate(Vector3.back * speedSum * Time.deltaTime);
        }
        else if(isMovingBackward)
        {
            // x軸方向に一定速度で後方に移動
            transform.Translate(Vector3.forward * speedSum * Time.deltaTime);
        }

        // 移動範囲の制限
        Vector3 currentPosition = transform.position;
        float clampedX = Mathf.Clamp(currentPosition.x, minX, maxX);
        if (currentPosition.x != clampedX)
        {
            isMovingForward = false;
            isMovingBackward = false;
            // 範囲内に収める
            transform.position = new Vector3(clampedX, currentPosition.y, currentPosition.z);
        }
    
    }
    void Hand()
    {
        // 手動時は、移動処理は TableMoveZhandle が担当
        // ただし、移動範囲の制限はここで行う

        // 移動範囲の制限
        Vector3 currentPosition = transform.position;
        float clampedX = Mathf.Clamp(currentPosition.x, minX, maxX);
        if (currentPosition.x != clampedX)
        {
            transform.position = new Vector3(clampedX, currentPosition.y, currentPosition.z);
        }
    }


    void debug()
    {
        Debug.Log("Auto: " + auto + " Hand: " + hand);
        Debug.Log("isMovingForward: " + isMovingForward + " isMovingBackward: " + isMovingBackward);
        Debug.Log("swenum: " + swenum);
    }
}