using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class test_AdvancedGrabbableController : MonoBehaviour
{
    [Header("連携オブジェクト設定")]
    [Tooltip("同期・制限されるオブジェクトB")]
    [SerializeField] private Transform objectB;

    [Tooltip("オブジェクトAが吸着する、オブジェクトB上のアンカーポイント")]
    [SerializeField] private Transform anchorPointOnB;

    [Header("領域設定")]
    [Tooltip("オブジェクトBの挙動を制限するトリガー領域")]
    [SerializeField] private Collider triggerZone;

    [Tooltip("領域内でオブジェクトBを固定するワールド座標")]
    [SerializeField] private Vector3 fixedPositionForB = Vector3.zero;

    [Tooltip("領域内でオブジェクトBに許可する回転軸（Bのローカル座標）")]
    [SerializeField] private Vector3 rotationAxisForB = Vector3.up;

    [Header("動作設定")]
    [Tooltip("手を離した時にアンカーへ吸着する速さ")]
    [SerializeField] private float snapSpeed = 10f;


    // 内部変数
    private XRGrabInteractable grabInteractable;
    private IXRSelectInteractor interactor;
    private bool isInZone = false;
    private bool isSnapping = false; // 吸着中かどうかを管理するフラグ

    // 掴んだ瞬間の情報を保存する変数
    private Quaternion initialGrabRotation;
    private Quaternion initialObjectBRotation;
    private Vector3 worldRotationAxisForB;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
    }

    private void OnEnable()
    {
        grabInteractable.selectEntered.AddListener(OnGrabStart);
        grabInteractable.selectExited.AddListener(OnGrabEnd);
    }

    private void OnDisable()
    {
        grabInteractable.selectEntered.RemoveListener(OnGrabStart);
        grabInteractable.selectExited.RemoveListener(OnGrabEnd);
    }

    private void OnTriggerEnter(Collider other)
    {
        // オブジェクトAがトリガー領域に入ったかを判定
        if (other == triggerZone)
        {
            isInZone = true;
            // 領域に入った瞬間にBの位置を固定
            if (grabInteractable.isSelected)
            {
                objectB.position = fixedPositionForB;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // オブジェクトAがトリガー領域から出たかを判定
        if (other == triggerZone)
        {
            isInZone = false;
        }
    }

    private void OnGrabStart(SelectEnterEventArgs args)
    {
        isSnapping = false; // 掴んだら吸着処理を中断
        interactor = args.interactorObject;

        // 掴んだ瞬間の情報を記録
        initialGrabRotation = interactor.transform.rotation;
        initialObjectBRotation = objectB.rotation;

        // 掴んだ瞬間のBの向きを基準に、ワールド座標での回転軸を計算
        worldRotationAxisForB = objectB.TransformDirection(rotationAxisForB.normalized);
    }

    private void OnGrabEnd(SelectExitEventArgs args)
    {
        interactor = null;
        isSnapping = true; // 手を離したら吸着処理を開始
    }

    void Update()
    {
        // 掴まれている時の処理
        if (grabInteractable.isSelected)
        {
            HandleGrabbing();
        }
        // 手が離されて、吸着処理中の処理
        else if (isSnapping)
        {
            HandleSnapping();
        }
    }

    private void HandleGrabbing()
    {
        // 領域内にいる場合
        if (isInZone)
        {
            // Bの位置を固定し、回転を制限
            objectB.position = fixedPositionForB;
            UpdateConstrainedRotationForB();
        }
        // 領域外にいる場合
        else
        {
            // BをAに同期させる
            objectB.position = transform.position;
            objectB.rotation = transform.rotation;
        }
    }

    private void UpdateConstrainedRotationForB()
    {
        // 手の回転差分を計算
        Quaternion handDeltaRotation = interactor.transform.rotation * Quaternion.Inverse(initialGrabRotation);
        handDeltaRotation.ToAngleAxis(out float angle, out Vector3 axis);

        // 手の回転を制限軸に射影
        float dot = Vector3.Dot(axis.normalized, worldRotationAxisForB);
        Quaternion constrainedRotation = Quaternion.AngleAxis(angle * dot, worldRotationAxisForB);
        
        // Bの初期回転に適用
        objectB.rotation = constrainedRotation * initialObjectBRotation;
    }

    private void HandleSnapping()
    {
        // Aの位置と回転を、Bのアンカーポイントに滑らかに移動させる
        transform.position = Vector3.Lerp(transform.position, anchorPointOnB.position, Time.deltaTime * snapSpeed);
        transform.rotation = Quaternion.Lerp(transform.rotation, anchorPointOnB.rotation, Time.deltaTime * snapSpeed);

        // BもAに追従させる（見た目上、一体化しているように見せるため）
        objectB.position = transform.position;
        objectB.rotation = transform.rotation;

        // 十分に近づいたら吸着処理を完了とする
        if (Vector3.Distance(transform.position, anchorPointOnB.position) < 0.001f)
        {
            transform.position = anchorPointOnB.position;
            transform.rotation = anchorPointOnB.rotation;
            objectB.position = anchorPointOnB.position;
            objectB.rotation = anchorPointOnB.rotation;
            isSnapping = false;
        }
    }
}