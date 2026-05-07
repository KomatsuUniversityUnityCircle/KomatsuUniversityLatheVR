using System.Collections;
using System.Collections.Generic;
using Oculus.Interaction;
using UnityEngine;
using UnityEngine.Assertions;

public class StickMeshController : MonoBehaviour
{
    public bool isInside = false;   // Meshが主軸穴領域内にいるかどうか
    public bool isSerected = true; // Meshが選択されているかどうか

    [Tooltip("相対位置初期化用ターゲット")]
    public Transform WarpTarget;    // wrapTarget(Stick)の位置と回転に"Meshが移動する"

    // Start is called before the first frame update
    void Awake()
    {
        Assert.IsNotNull(WarpTarget, "WarpTargetがアサインされていません");
    }

    // Update is called once per frame
    void Update()
    {
        // Meshが領域内で非選択状態のとき、WarpTargetの位置と回転に移動
        if (isInside && !isSerected)
        {
            MoveToTarget(WarpTarget);
        }
    }

    // Meshをターゲットの位置と回転に移動させる関数
    private void MoveToTarget(Transform target)
    {
        transform.position = target.position;
        transform.rotation = target.rotation;
        Debug.Log("相対位置を初期化");
    }

    // 主軸穴領域のColliderに入ったときの処理
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SpindleHole"))
        {
            isInside = true;
            Debug.Log("Meshが主軸穴領域内に入りました");
        }
    }

    // 主軸穴領域のColliderから出たときの処理
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("SpindleHole"))
        {
            isInside = false;
            Debug.Log("Meshが主軸穴領域外に出ました");
        }
    }

    // Meshの選択・非選択状態を切り替える関数
    public void Select()
    {
        isSerected = true;
        Debug.Log("Meshが選択されました");
    }
    public void Unselect()
    {
        isSerected = false;
        Debug.Log("Meshの選択が解除されました");
    }
}
