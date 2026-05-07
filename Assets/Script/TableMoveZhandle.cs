using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using TMPro;

public class TableMoveZhandle : MonoBehaviour
{
    [SerializeField] private List<TMP_Text> tMP_Texts; // デバック用
    [SerializeField]private Transform handleposition;
    [SerializeField]private Transform verticalfeedhandlecenter;
    [SerializeField]private GameObject MoveTarget;
    [SerializeField]private float tableSpeed_H;//台の移動速度.手動　補正値　10 
    [SerializeField]private Vector3 direction;
    [SerializeField]private Vector3 _axis;
    public maintable  _mainTableReference; // maintableスクリプトへの参照
    private Vector3 _lastPosition;
    private Vector3 _currentPosition;
    public float rotationSpeed_AutoHandle; //自動操作時のハンドルの回転速度(度/秒)　補正値 2000
    public float distance;
    public float _angle;
    private float speed; //_mainTableReference.speedSum * rotationSpeed
    [SerializeField] private bool _isGrabbed = false; // ダイヤルが掴まれているかどうかのフラグ

    public bool isfirst = true; // 最初の移動を判定するフラグ


    // Start is called before the first frame update
    void Start()
    {
        _lastPosition = handleposition.position - verticalfeedhandlecenter.position;
        _axis = Vector3.forward;
    }

    // Update is called once per frame
    void Update()
    {
        tablemovezhandle();
        tMP_Texts[0].text ="speedSum:" +  _mainTableReference.speedSum.ToString(); // デバック用
        tMP_Texts[1].text ="_angle:" +  _angle.ToString(); // デバック用
        tMP_Texts[2].text ="rotationSpeed_AutoHandle:" +  rotationSpeed_AutoHandle.ToString(); // デバック用
    }


void tablemovezhandle()
{
    if (_mainTableReference.hand && _isGrabbed)
    {
        _currentPosition = handleposition.position - verticalfeedhandlecenter.position;

        distance = Vector3.Distance(_currentPosition, _lastPosition);

        _angle = Vector3.SignedAngle(_lastPosition, _currentPosition, _axis);

        if (_angle <= 0)
        {
            distance = Mathf.Abs(distance);  // 左回転
        }
        else
        {
            distance = -Mathf.Abs(distance);  // 右回転
        }
 
        if(!isfirst)// 最初の移動が大きくなってしまうので、最初は何もしない。
        {
            MoveTarget.transform.position += direction * distance * tableSpeed_H * Time.deltaTime;
        }
        else
        {
            isfirst = false;
        }
        _lastPosition = _currentPosition;
        
    }
    if (_mainTableReference.auto)//maintableが自動操作中にハンドルが自動で回転する。
    {
        speed = _mainTableReference.speedSum * rotationSpeed_AutoHandle;//speedSum= _changeDialEnum[(int)_PowerFeedChangeDial.DialSpeed()] * speedA

        if (_mainTableReference.isMovingForward)
        {
            transform.Rotate(0, speed * Time.deltaTime, 0);
        }
        else if (_mainTableReference.isMovingBackward)
        {
            transform.Rotate(0, -speed * Time.deltaTime, 0);
        }
    
    }
}

    public void Select()
    {
        _isGrabbed = true;
    }
    public void UnSelect()
    {
        _isGrabbed = false;
    }
}
