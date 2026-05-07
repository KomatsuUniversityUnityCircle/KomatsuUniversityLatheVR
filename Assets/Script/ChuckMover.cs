using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ChuckMover : MonoBehaviour
{
    public Transform _ChuckTransform;
    public StickToSpindle _stickToSpindle;
 
    // Start is called before the first frame update
    void Start()
    {
        _ChuckTransform = this.transform;
        // _stickToSpindle = GameObject.Find("stick").GetComponent<StickToSpindle>();
    }

    // Update is called once per frame
    void Update()
    {
        // StickRotationDeltaの値に応じてChuckを移動させる
        // _ChuckTransform.position -= new Vector3(0, 0, _stickToSpindle.StickRotationDelta * 0.00001f);
        // if (_ChuckTransform.position.z < -0.775f)
        // {
        //     _ChuckTransform.position = new Vector3(_ChuckTransform.position.x, _ChuckTransform.position.y, -0.775f);
        // }
        // if (_ChuckTransform.position.z > -0.745f)
        // {
        //     _ChuckTransform.position = new Vector3(_ChuckTransform.position.x, _ChuckTransform.position.y, -0.745f);
        // }
        _ChuckTransform.localPosition -= new Vector3(_stickToSpindle.StickRotationDelta * 0.000001f, 0, 0);
        if (_ChuckTransform.localPosition.x < -0.001789f)
        {
            _ChuckTransform.localPosition = new Vector3(-0.001789f, _ChuckTransform.localPosition.y, _ChuckTransform.localPosition.z);
        }
        if (_ChuckTransform.localPosition.x > 0.00072f)
        {
            _ChuckTransform.localPosition = new Vector3(0.00072f, _ChuckTransform.localPosition.y, _ChuckTransform.localPosition.z);
        }
        Debug.Log("Chuck Position: " + _ChuckTransform.position);
    }
}
