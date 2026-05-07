using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TextMG : MonoBehaviour
{
    [SerializeField] private SequentialLightManager _lightManager;
    [SerializeField] private StickPosSet _safety; 
    [SerializeField] private ShaftSpeedConvert _rotator;
    [SerializeField] private ProcessUI _processUI;
    [SerializeField] private AttentionUI _attentionUI;
    [SerializeField] private GearLeverLock _gear;
    [SerializeField] private PowerFeedChangeDial _dial;
    [SerializeField] private ShaftSpeedCenter _shaftspeed;
    [SerializeField] private StickToSpindle _chuck;
    [SerializeField] private TimerController _timerController;
    [SerializeField] private StartJudge _startlever;

    private ObjectRotator.Lever _prevLeverState;
    private bool _prevSafetyKey;
    private bool _wasTimeUpLastFrame = false;
    private int _prevgear;
    private bool _prevChuckOpen = false;
    private bool _prevChuckClose = false;
    private bool _start;
    private Vector3 _prevTmp;
    
    // 切削工具のキャッシュ
    private GameObject _cuttingTool;
    
    // タイムアップ後の条件チェック用フラグ
    private bool _isWaitingForConditions = false;
    
    void Start()
    {
        _prevLeverState = _rotator.getValue();
        _prevSafetyKey = _safety.SafetyKey;
        _prevgear = _gear.CurrentZrotation;
        _start = _startlever.startbool;
        
        // Start()で一度だけGameObjectを検索してキャッシュ
        _cuttingTool = GameObject.Find("LCuttingTool center");
        if (_cuttingTool != null)
        {
            _prevTmp = _cuttingTool.transform.position;
        }
        else
        {
            Debug.LogWarning("LCuttingTool centerが見つかりません");
        }

        // 初期状態の設定
        _processUI.SetTopicText(0);
        _processUI.SetProcessText(0);
        _processUI.gameObject.SetActive(true);
        _attentionUI.gameObject.SetActive(false);

        SetLightForCurrentProcess();
    }

    void Update()
    {
        ObjectRotator.Lever currentLeverState = _rotator.getValue();
        ObjectRotator.RotationSpeed speedNumber = _shaftspeed.getValue();
        bool currentSafetyKey = _safety.SafetyKey;
        int currentGear = _gear.CurrentZrotation;
        int currentProcessIndex = _processUI.currentProcessIndex;
        bool isTimeUp = _timerController.isTimeUp;
        _start = _startlever.startbool; // 毎フレーム更新

        // TimeUp時の初期処理(一度だけ実行)
        if (isTimeUp && !_wasTimeUpLastFrame)
        {
            HandleTimeUp(currentLeverState, currentGear);
        }
        
        // TimeUp後、条件待ち状態の場合は条件チェックを継続
        if (_isWaitingForConditions)
        {
            CheckConditionsAfterTimeUp(currentLeverState, currentGear);
        }
        
        // TimeUp後の各種状態変化処理
        if (isTimeUp && !_isWaitingForConditions)
        {
            // レバー状態の変化
            if (currentLeverState != _prevLeverState)
            {
                HandleLeverChange(currentLeverState, currentProcessIndex);
            }

            // SafetyKeyの変化
            if (currentSafetyKey != _prevSafetyKey && currentLeverState == ObjectRotator.Lever.Neutral)
            {
                HandleSafetyKeyChange(currentSafetyKey, currentProcessIndex);
            }

            // チャック開閉の変化
            bool isChuckOpen = (_chuck.TotalRotation <= -700f);
            bool isChuckClose = (_chuck.TotalRotation >= 1000f);
            
            if (isChuckOpen && !_prevChuckOpen && currentProcessIndex == 2)
            {
                TransitionProcess(3);
            }
            if (isChuckClose && !_prevChuckClose && currentProcessIndex == 3)
            {
                TransitionProcess(4);
            }
            
            _prevChuckOpen = isChuckOpen;
            _prevChuckClose = isChuckClose;
        }

        // ギア変更処理
        if (currentGear != _prevgear)
        {
            GearChange(currentGear, _dial.DialSpeed(false));
        }

        // 速度番号チェック
        if (speedNumber == ObjectRotator.RotationSpeed.speed7 && currentProcessIndex == 8)
        {
            TransitionProcess(9);
        }
        
        // 主軸切り替えレバーが高速に変更された場合
        if (currentLeverState == ObjectRotator.Lever.High && currentProcessIndex == 9)
        {
            TransitionProcess(10);
            _processUI.SetTopicText(3);
        }

        if (_start && currentProcessIndex == 10)
        {
            TransitionProcess(11);
        }

        // 切削工具の位置チェック（キャッシュしたGameObjectを使用）
        if (_cuttingTool != null)
        {
            Vector3 currentTmp = _cuttingTool.transform.position;

            // 位置変化の判定
            if (currentTmp.x == 0.004f && currentProcessIndex == 11)
            {
                TransitionProcess(12);
            }

            if (currentTmp.z == -4.8f && currentProcessIndex == 12)
            {
                TransitionProcess(13);
            }

            if (Mathf.Abs(_prevTmp.x - currentTmp.x) >= 0.01f && currentProcessIndex == 13)
            {
                TransitionProcess(14);
            }

            if (Mathf.Abs(_prevTmp.z - currentTmp.z) >= 0.01f && currentProcessIndex == 14)
            {
                TransitionProcess(15);
            }

            _prevTmp = currentTmp;
        }

        // 前回値の更新
        _prevLeverState = currentLeverState;
        _prevSafetyKey = currentSafetyKey;
        _wasTimeUpLastFrame = isTimeUp;
        _prevgear = currentGear;
    }

    private void HandleTimeUp(ObjectRotator.Lever leverState, int currentGear)
    {
        // ギアがロックされている範囲: 10-30度
        bool isGearLocked = (currentGear >= 10 && currentGear <= 30);
        bool isLeverNeutral = (leverState == ObjectRotator.Lever.Neutral);
        
        // 両方の条件を満たしている場合
        if (isLeverNeutral && isGearLocked)
        {
            TransitionProcess(1);
            _isWaitingForConditions = false;
        }
        else
        {
            // 条件を満たしていない場合は警告を表示し、条件待ち状態にする
            _attentionUI.gameObject.SetActive(true);
            
            // どちらの条件も満たしていない場合
            if (!isLeverNeutral && !isGearLocked)
            {
                _attentionUI.SetAttentionTexts(0, 1);
            }
            // レバーのみ問題
            else if (!isLeverNeutral)
            {
                _attentionUI.SetAttentionText(0);
            }
            // ギアのみ問題
            else
            {
                _attentionUI.SetAttentionText(1);
            }
            
            _isWaitingForConditions = true;
        }
    }

    private void CheckConditionsAfterTimeUp(ObjectRotator.Lever currentLeverState, int currentGear)
    {
        bool isGearLocked = (currentGear >= 10 && currentGear <= 30);
        bool isLeverNeutral = (currentLeverState == ObjectRotator.Lever.Neutral);
        
        // 両方の条件を満たしたら次のプロセスへ
        if (isLeverNeutral && isGearLocked)
        {
            _attentionUI.gameObject.SetActive(false);
            TransitionProcess(1);
            _isWaitingForConditions = false;
        }
        else
        {
            // 警告表示を更新
            if (!isLeverNeutral && !isGearLocked)
            {
                _attentionUI.SetAttentionTexts(0, 1);
            }
            else if (!isLeverNeutral)
            {
                _attentionUI.SetAttentionText(0);
            }
            else
            {
                _attentionUI.SetAttentionText(1);
            }
        }
    }

    private void HandleLeverChange(ObjectRotator.Lever currentLever, int processIndex)
    {
        if (currentLever != ObjectRotator.Lever.Neutral)
        {
            _attentionUI.gameObject.SetActive(true);
            _attentionUI.SetAttentionText(0);
        }
        else if (processIndex == 0)
        {
            _attentionUI.gameObject.SetActive(false);
            TransitionProcess(1);
        }
    }

    private void HandleSafetyKeyChange(bool currentSafetyKey, int processIndex)
    {
        if (!currentSafetyKey && _prevSafetyKey && processIndex == 1)
        {
            TransitionProcess(2);
        }
        else if (currentSafetyKey && !_prevSafetyKey && processIndex == 4)
        {
            _processUI.SetTopicText(1);
            TransitionProcess(5);
        }
    }

    private void TransitionProcess(int nextProcessIndex)
    {
        _processUI.SetProcessText(nextProcessIndex);
        SetLightForCurrentProcess();
    }

    private void GearChange(int currentGear, maintable.ChangeDialEnum dialValue)
    {
        int currentProcessIndex = _processUI.currentProcessIndex;
        
        if ((currentGear < 10 || currentGear > 30) && currentProcessIndex == 5)
        {
            TransitionProcess(6);
        }
        else if (dialValue == maintable.ChangeDialEnum.D6 && currentProcessIndex == 6)
        {
            TransitionProcess(7);
        }
        else if ((currentGear >= 10 && currentGear <= 30) && currentProcessIndex == 7)
        {
            _processUI.SetTopicText(2);
            TransitionProcess(8);
        }
    }

    private void SetLightForCurrentProcess()
    {
        if (_lightManager == null) return;

        // 全てのライトをリセット
        string[] allObjects = { "shaftspeed change lever", "stick", "spindle", "gear lever", 
                                "PowerFeedChangeDialBack", "PowerFeedChangeDialFront", "speed hundle",
                                "start lever", "z handle center_reset", "Cube(xhandle)", "Cube(saddle)", "Zbutton" };
        foreach (string obj in allObjects)
        {
            SetObjectLightProcessByName(obj, -1);
        }

        // 現在のプロセスに応じてライトを設定
        switch (_processUI.currentProcessIndex)
        {
            case 0:
                SetObjectLightProcessByName("shaftspeed change lever", 0);
                SetObjectLightProcessByName("gear lever", 0);
                break;  
            case 1:
                SetObjectLightProcessByName("stick", 1);
                break;
            case 2:
            case 3:
                SetObjectLightProcessByName("stick", _processUI.currentProcessIndex);
                SetObjectLightProcessByName("spindle", _processUI.currentProcessIndex);
                break;
            case 4:
                SetObjectLightProcessByName("stick", 4);
                break;
            case 5:
                SetObjectLightProcessByName("gear lever", 5);
                break;
            case 6:
                SetObjectLightProcessByName("PowerFeedChangeDialBack", 6);
                SetObjectLightProcessByName("PowerFeedChangeDialFront", 6);
                SetObjectLightProcessByName("gear lever", 6);
                break;
            case 7:
                SetObjectLightProcessByName("gear lever", 7);
                break;
            case 8:
                SetObjectLightProcessByName("speed hundle", 8);
                break;
            case 9:
                SetObjectLightProcessByName("shaftspeed change lever", 9);
                break;
            case 10:
                SetObjectLightProcessByName("start lever", 10);
                break;
            case 11:
                SetObjectLightProcessByName("z handle center_reset", 11);
                break;
            case 12:
                SetObjectLightProcessByName("Cube(xhandle)", 12);
                break;
            case 13:
                SetObjectLightProcessByName("Cube(saddle)", 13);
                break;
            case 14:
                SetObjectLightProcessByName("Cube(xhandle)", 14);
                break;
            case 15:
                SetObjectLightProcessByName("Zbutton", 15);
                break;
        }
    }

    private void SetObjectLightProcessByName(string objectName, int processIndex)
    {
        if (_lightManager == null) return;
        _lightManager.SetObjectLightProcessByName(objectName, processIndex);
    }
}