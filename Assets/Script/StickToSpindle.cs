using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

public class StickToSpindle : MonoBehaviour
{
    [Tooltip("監視対象のMeshのスクリプト")]
    public StickMeshController stickMeshController;
    [Tooltip("Meshが領域内にいるときのStickの移動先")]
    public Transform FixedStickPosition;

    //+++++++++++++++++++++++++++++++++
    [Tooltip("移動させたいオブジェクトのリスト")]
    public List<Transform> movingObjects;
    [Header("設定")]
    [Tooltip("回転と移動量の変換感度")]
    public float moveSensitivity = 1e-05f;
    [Tooltip("最小回転角度（進行度の下限）")]
    public float minRotation = -850f;

    [Tooltip("最大回転角度（進行度の上限）")]
    public float maxRotation = 1200f;
    
    [SerializeField]private float totalRotation;// UnityのeulerAnglesが0-360°でループするので内部で総回転量を求める
    public float TotalRotation => totalRotation;// 外部から総回転量を参照するためのプロパティ
    
    private float moveAmount;
    private float currentRotationAngle;
    private float previousRotationAngle;
    private bool Isfirst = true;
    //+++++++++++++++++++++++++++++++++



    // FixedTargetPositionへのオフセット姿勢（位置・回転）を保存する変数
    private Vector3 _OffsetPosition;
    private Quaternion _OffsetRotation;
    private bool _isFollowingWithOffset = false;
    //==============================================================================
     public float StickRotationDelta = 0f; // Stickの回転変化量
    // private float previousZRotation = 0f; // Stickの回転変化量計算用の前回値
    // private float currentZRotation = 0f; // Stickの回転変化量計算用の今回値
    //==============================================================================


    void Awake()
    {
        Assert.IsNotNull(stickMeshController, "stickMeshControllerがアサインされていません");
        Assert.IsNotNull(FixedStickPosition, "FixedStickPositionがアサインされていません");

    }
    void Start()
    {
        // 初期位置と回転を保存
        previousRotationAngle = transform.eulerAngles.z;
        totalRotation = 0f;
    }
    // Update is called once per frame
    void Update()
    {
        // Meshが 主軸穴領域内にいるかどうか で処理を分岐
        if (stickMeshController.isInside)
        {
            GrabJudge();
        }
        else
        {
            FollowMesh();
        }
    }

    // Meshが 主軸穴領域内にいる とき、選択（つかみ）か 非選択（非つかみ）か で処理を分岐
    private void GrabJudge()
    {
        if (stickMeshController.isSerected)
        {
            AlignToStick();
        }
        else
        {
            FollowSpindle();
        }
    }

    // Meshが 主軸穴領域外にいるとき、Meshの位置と回転にStickを追従させる関数
    private void FollowMesh()
    {
        // stickMeshControllerの位置と回転に追従
        transform.SetPositionAndRotation(stickMeshController.transform.position, stickMeshController.transform.rotation);
        // 主軸穴領域外なので、オフセット追従判定をfalseに
        _isFollowingWithOffset = false;

//=================================================================================
        // StickRotationDelta = 0f; // 主軸穴領域外では回転変化量をリセット
        // previousZRotation = 0f; // 主軸穴領域外では回転変化量計算用の前回値をリセット
//=================================================================================
        //+++++++++++++++++++++++++++++++++
        Isfirst = true; // 主軸穴領域外では初回フラグをtrueにリセット
        //+++++++++++++++++++++++++++++++++
        Debug.Log("主軸穴領域外、" + stickMeshController.name + "に追従");
    }

    private void AlignToStick()
    {// ※オブジェクトメッシュがずれているのでy軸回転(up)やz軸回転（foward）が逆転していたり、関数の個所が逆になったりしています。
        // オフセット追従判定をfalseに
        _isFollowingWithOffset = false;

        // FixedStickPositionの位置に移動
        transform.position = FixedStickPosition.position;

        // Stickの向きを基準に、Meshの向きを合わせ

        Vector3 TargetTopDirection = FixedStickPosition.transform.up;

        // TargetTopDirectionと同じ平面上で、stickMeshControllerの前方ベクトルを投影
        Vector3 projectedUp = Vector3.ProjectOnPlane(stickMeshController.transform.up, TargetTopDirection);

        // projectedForwardが極端に小さい場合、stickMeshControllerのforwardを使う
        if (projectedUp.sqrMagnitude < 0.001f)
        {
            projectedUp = FixedStickPosition.up;
        }

        // Stickの向きを基準にMeshの向きを設定
        transform.rotation = Quaternion.LookRotation(TargetTopDirection, projectedUp);

        //=================================================================================
        // Stickの回転変化量を計算
        // 時計回りを正、反時計回りを負とする
        // currentZRotation = stickMeshController.transform.eulerAngles.z;
        // if (previousZRotation != 0f) // 初回更新時は回転変化量を計算しない
        // {
        //     float delta = currentZRotation - previousZRotation;
        //     if (delta > 180f)
        //     {
        //         delta -= 360f;
        //     }
        //     else if (delta < -180f)
        //     {
        //         delta += 360f;
        //     }
        //     StickRotationDelta = delta;
        // }
        // previousZRotation = currentZRotation;
        // Debug.Log("StickRotationDelta: " + StickRotationDelta);
        //=================================================================================
        //+++++++++++++++++++++++++++++
            if (!Isfirst)
            {
                //オブジェクトのZ軸角度を初期値として保存(保険)
                previousRotationAngle = transform.eulerAngles.z;
            }
            //回転オブジェクトの現在の物理的な角度から、前のフレームとの差分を計算
            currentRotationAngle = transform.eulerAngles.z;
            float deltaAngle = Mathf.DeltaAngle(previousRotationAngle, currentRotationAngle);

            //　移動オブジェクトの進行度（総回転量）に差分を加算
            totalRotation += deltaAngle;

            // 移動オブジェクトの進行度を指定の範囲に制限
            totalRotation = Mathf.Clamp(totalRotation, minRotation, maxRotation);

            // 移動オブジェクト群を動かす
            moveAmount = deltaAngle * moveSensitivity;

            // 回転オブジェクトが回転限界に達していて、同じ方向に回そうとしても動かないように制限
            if ((totalRotation >= maxRotation && deltaAngle > 0) || (totalRotation <= minRotation && deltaAngle < 0))
            {
                moveAmount = 0;
            }
            // 各移動オブジェクトをそれぞれのZ軸方向に移動させる
            foreach (Transform RTransform in movingObjects)// "screwObjects"リストに入っている全オブジェクトを一つずつ取り出して処理する
            {
                if (RTransform != null)
                {
                    RTransform.position += RTransform.forward * moveAmount;
                }
            }

            // 次のフレームのために、回転オブジェクトの現在の物理的な角度を保存
            previousRotationAngle = currentRotationAngle;
        //+++++++++++++++++++++++++++++++++


        Debug.Log("主軸穴領域内、Mesh選択");
    }

    private void FollowSpindle()
    {
        if (!_isFollowingWithOffset)
        {
            // オフセット姿勢を保存
            _OffsetPosition = transform.position - FixedStickPosition.position;
            //オフセット計算時に補正を逆算しても問題ないが、適用時に補正しても良い※ローカル空間からワールド空間へ変換
            //_OffsetPosition = FixedStickPosition.InverseTransformPoint(transform.position);
            _OffsetRotation = Quaternion.Inverse(FixedStickPosition.rotation) * transform.rotation;

            _isFollowingWithOffset = true;
        }

        // 保存したオフセット位置（相対位置）で、FixedStickPositionからの相対的な位置と回転を維持
        //* _rotationCorrectionは補正値
        transform.position = FixedStickPosition.TransformPoint(_OffsetPosition);
        transform.rotation = FixedStickPosition.rotation * _OffsetRotation;
//=================================================================================
        // StickRotationDelta = 0f; // 非選択状態では回転変化量をリセット
        // previousZRotation = 0f; // 非選択状態では回転変化量計算用の前回値をリセット
//=================================================================================

        Debug.Log("主軸穴領域内、Mesh非選択、" + FixedStickPosition.name + "にオフセット追従");
    }

}
