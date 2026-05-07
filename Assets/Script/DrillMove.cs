using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class TableMove_x : MonoBehaviour
{
    [SerializeField]private Transform handleposition;
    [SerializeField]private Transform verticalfeedhandlecenter;
    [SerializeField]private GameObject MoveTarget;
    [SerializeField]private float tableSpeed = 0.1f;
    [SerializeField]private Vector3 direction;
    [SerializeField]private Vector3 axis;
    private Vector3 _lastPosition;
    private Vector3 _currentPosition;
    private float distance;
    private float angle;


    [SerializeField] private float _minX ;
    [SerializeField] private float _maxX ;


    // Start is called before the first frame update
    void Start()
    {
        _lastPosition = handleposition.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
      
        _currentPosition = handleposition.position - verticalfeedhandlecenter.position;

        distance = Vector3.Distance(_currentPosition, _lastPosition);

        angle = Vector3.SignedAngle(_lastPosition, _currentPosition, axis);

        if (angle <= 0)
        {
            distance = Mathf.Abs(distance);  // 左回転
        }
        else
        {
            distance = -Mathf.Abs(distance);  // 右回転
        }

        MoveTarget.transform.position += direction * distance * tableSpeed * Time.deltaTime;
        _lastPosition = _currentPosition;

        //制限指定するときに使う。
        // Vector3 currentPosition = transform.position;
        // float clampedX = Mathf.Clamp(currentPosition.x, _minX, _maxX);
        // if (currentPosition.x != clampedX)
        // {
        //     transform.position = new Vector3(clampedX, currentPosition.y, currentPosition.z);
        // }
    }
}
