using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerFeedSpeedAdjust : MonoBehaviour
{
//     [SerializeField] private PowerFeedChangeDial _PowerFeedChangeDial;
//     public enum ChangeDialEnum
//    {
//     grabbed,
//     A1, A2, A3, A4, A5, A6, A7, A8,
//     B1, B2, B3, B4, B5, B6, B7, B8,
//     C1, C2, C3, C4, C5, C6, C7, C8,
//     D1, D2, D3, D4, D5, D6, D7, D8,
//     }
//     private float[] _changeDialEnum = new float[] 
//     {
//     0,//grabbed
//     4.0f, 4.50f, 4.75f, 5.00f, 5.50f, 6.00f, 6.50f, 7.00f,//A
//     2.0f, 2,25f, 0.00f, 2.50f, 2.75f, 3.00f, 3.25f, 3.50f,//B
//     1.0f, 0.00f, 0.00f, 1.25f, 0.00f, 1.50f, 0.00f, 1.75f,//C
//     0.5f, 0.00f, 0.00f, 0.00f, 0.00f, 0.75f, 0.00f, 0.00f,//D
//     };
//     private ChangeDialEnum ChangeDialEnumValue = ChangeDialEnum.grabbed;
//     public float TableSpeed_A;

//     // Start is called before the first frame update
//     void Start(){}

//     // Update is called once per frame
//     void Update()
//     {
//         // _currentSpeed = _PowerFeedChangeDial.DialSpeed();
//         ChangeDialEnumValue =_PowerFeedChangeDial.DialSpeed();
//         Debug.Log("DialSpeedTest:" + ChangeDialEnumValue+"("+(int)ChangeDialEnumValue+")");

//         TableSpeed_A = DEB(_changeDialEnum);
//         Debug.Log("TableSpeed:" + DEB(_changeDialEnum));
//     }

//     public float DEB(float[] _changeDialEnum)
//     {
//         ChangeDialEnumValue =_PowerFeedChangeDial.DialSpeed();
//         return _changeDialEnum[(int)ChangeDialEnumValue];
//     }
}
