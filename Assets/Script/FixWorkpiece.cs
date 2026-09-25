using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FixWorkpiece : MonoBehaviour
{
    [SerializeField] private Transform spindle; // 主軸のTransform
    [SerializeField] private Transform fixedAnchor; // ワークピースを固定するためのアンカー
    [SerializeField] private Rigidbody workpieceRB; // ワークピースのRigidbody

    [SerializeField] private Collider chuck1Collider; // チャック1のCollider
    [SerializeField] private Collider chuck2Collider; // チャック2のCollider
    [SerializeField] private Collider chuck3Collider; // チャック3のCollider
    [SerializeField] private Collider canFixWorkpieceAreaCollider; // ワークピースを固定できるエリアのCollider

    [SerializeField] private float maxCenterDistance = 0.03f;
    [SerializeField] private float maxAngleDifference = 10.0f;

    private bool isTouchingChuck1 = false;
    private bool isTouchingChuck2 = false;
    private bool isTouchingChuck3 = false;

    private bool isPositionedAtCanFixArea = false;
    private bool isFixed = false;
    
    private void Awake()
    {
        if (workpieceRB == null)
        {
            workpieceRB = GetComponent<Rigidbody>();
        }
    }
    private void Update()
    {
        if (CanFixWorkpiece())
        {
            Fix();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        SetChuckTouchingState(collision.collider, true);
    }

    private void OnCollisionExit(Collision collision)
    {
        SetChuckTouchingState(collision.collider, false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other == canFixWorkpieceAreaCollider)
        {
            isPositionedAtCanFixArea = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other == canFixWorkpieceAreaCollider)
        {
            isPositionedAtCanFixArea = false;
        }
    }

    private void SetChuckTouchingState(Collider collider, bool isTouching)
    {
        if (collider == chuck1Collider)
        {
            isTouchingChuck1 = isTouching;
        }
        else if (collider == chuck2Collider)
        {
            isTouchingChuck2 = isTouching;
        }
        else if (collider == chuck3Collider)
        {
            isTouchingChuck3 = isTouching;
        }
    }

    private bool CanFixWorkpiece()
    {
        return !isFixed &&
               isTouchingChuck1 && isTouchingChuck2 && isTouchingChuck3 &&
               isPositionedAtCanFixArea &&
               IsWorkpiecePositionValid() && IsWorkpieceRotationValid();
    }

    private bool IsWorkpiecePositionValid()
    {
        float distance = Vector3.Distance(transform.position, fixedAnchor.position);
        return distance <= maxCenterDistance;
    }

    private bool IsWorkpieceRotationValid()
    {
        float angle = Vector3.Angle(transform.forward, spindle.forward);
        return angle <= maxAngleDifference;
    }

    private void Fix()
    {
        isFixed = true;
        if (workpieceRB != null)
        {
            workpieceRB.velocity = Vector3.zero;
            workpieceRB.angularVelocity = Vector3.zero;
            workpieceRB.isKinematic = true;
        }
        transform.position = fixedAnchor.position;
        transform.rotation = fixedAnchor.rotation;
        transform.SetParent(spindle);
        Debug.Log("Workpiece fixed");
    }

    public void ReleaseWorkpiece()
    {
        if (!isFixed) return;

        isFixed = false;
        transform.SetParent(null);
        workpieceRB.isKinematic = false;
        Debug.Log("Workpiece released");
    }
    // public Transform Chuck1; // チャック1のTransform
    // public Transform Chuck2; // チャック2のTransform
    // public Transform Chuck3; // チャック3のTransform
    // public Transform Spindle; // 主軸のTransform
    // public Transform Workpiece; // ワークピースのTransform
    // private bool _isTouchingChuck1 = false; // チャック1との当たり判定フラグ
    // private bool _isTouchingChuck2 = false; // チャック2との当たり判定フラグ
    // private bool _isTouchingChuck3 = false; // チャック3との当たり判定フラグ
    // private bool _isPositionedAtCanFixArea = false; // ワークピースがCanFixWorkpieceAreaに位置しているかのフラグ
    // private bool _workpieceFixed = false; // ワークピースが固定されているかのフラグ

    // // Start is called before the first frame update
    // void Start()
    // {
    //     _isTouchingChuck1 = false;
    //     _isTouchingChuck2 = false;
    //     _isTouchingChuck3 = false;
    //     _isPositionedAtCanFixArea = false;
    //     _workpieceFixed = false;
    // }



    // // Update is called once per frame
    // void Update()
    // {
    //     bool canFix = CanFixed();
    //     // Debug.Log("_isTouchingChuck1: " + _isTouchingChuck1);
    //     // Debug.Log("_isTouchingChuck2: " + _isTouchingChuck2);
    //     // Debug.Log("_isTouchingChuck3: " + _isTouchingChuck3);
    //     // Debug.Log("_isPositionedAtCanFixArea: " + _isPositionedAtCanFixArea);

    //     if (canFix)
    //     {
    //         Debug.Log("CanFixed = TRUE");
    //     }
    //     if (canFix && !_workpieceFixed)
    //     {
    //         Fix();
    //         Debug.Log("Workpiece fixed");
    //         // _workpieceFixed = true;
    //     }
    //     else if (!canFix)
    //     {
    //         // _workpieceFixed = false;
    //     }
    // }

    // void OnCollisionEnter(Collision collision)
    // {
    //     if (collision.gameObject.name == "Chuck.001")
    //     {
    //         _isTouchingChuck1 = true;
    //     }
    //     else if (collision.gameObject.name == "Chuck.002")
    //     {
    //         _isTouchingChuck2 = true;
    //     }
    //     else if (collision.gameObject.name == "Chuck.003")
    //     {
    //         _isTouchingChuck3 = true;
    //     }
    //     else if (collision.gameObject.name == "CanFixWorkpieceArea")
    //     {
    //         _isPositionedAtCanFixArea = true;
    //     }
    // }

    // void OnCollisionExit(Collision collision)
    // {
    //     if (collision.gameObject.name == "Chuck.001")
    //     {
    //         _isTouchingChuck1 = false;
    //     }
    //     else if (collision.gameObject.name == "Chuck.002")
    //     {
    //         _isTouchingChuck2 = false;
    //     }
    //     else if (collision.gameObject.name == "Chuck.003")
    //     {
    //         _isTouchingChuck3 = false;
    //     }
    //     else if (collision.gameObject.name == "CanFixWorkpieceArea")
    //     {
    //         _isPositionedAtCanFixArea = false;
    //     }
    // }

    // bool CanFixed()
    // {
    //     if (_isTouchingChuck1 && _isTouchingChuck2 && _isTouchingChuck3 && _isPositionedAtCanFixArea)
    //     {
    //         return true;
    //     }
    //     else
    //     {
    //         return false;
    //     }
    // }
    // void Fix()
    // {
    //     Debug.Log("Fix() called");
    //     // ワークピースをチャックの中心に移動させ、回転を主軸に合わせる
    //     Vector3 chuckCenter = (Chuck1.position + Chuck2.position + Chuck3.position) / 3f;
    //     Workpiece.position = chuckCenter;
    //     Workpiece.rotation = Spindle.rotation;
    // }
}

// add by Machida 2026-06-04
/* 実装したい内容
- ワークピース（Workpiece）を固定するためのスクリプト
チャック（Chuck1, Chuck2, Chuck3）でワークピースを挟み込む
もし、Chuck1とChuck2とChuck3と当たり判定があり、かつ、ワークピースがChuck1とChuck2とChuck3の中心に位置している場合、ワークピースを固定する
チャックは120°ずつ等間隔に配置されており、同じ挙動で中心との距離が広がったり狭まったりする
-> ワークピースをチャックの中心に移動させ、回転を主軸に合わせる



*/
