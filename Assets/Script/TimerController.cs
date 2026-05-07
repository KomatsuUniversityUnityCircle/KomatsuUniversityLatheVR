using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TimerController : MonoBehaviour
{
    // タイマー関連のUI
    [SerializeField] private Image _timerBar;
    [SerializeField] private TextMeshProUGUI _timerText;
    [SerializeField] private GameObject _timerUI;
    private float _countdownTime = 15.0f;

    private float _currentTime;
    public bool isTimeUp = false;
    
    void Start()
    {
        // タイマーの初期化
        _currentTime = _countdownTime;
        isTimeUp = false;

        // タイマーUIを表示
        if (_timerUI != null)
            _timerUI.SetActive(true);
        
        // 初期タイマー表示を更新
        UpdateTimerDisplay();
    }

    void Update()
    {
        // タイマー処理
        if (!isTimeUp && _currentTime > 0)
        {
            _currentTime -= Time.deltaTime;
            UpdateTimerDisplay();
            
            if (_currentTime <= 0)
            {
                _currentTime = 0;
                isTimeUp = true;
                
                // タイマーUIを非表示
                if (_timerUI != null)
                    _timerUI.SetActive(false);
            }
        }
    }

    private void UpdateTimerDisplay()
    {
        // 分と秒を計算
        int minutes = Mathf.FloorToInt(_currentTime / 60);
        int seconds = Mathf.FloorToInt(_currentTime % 60);
        
        // テキスト表示を更新（MM:SS形式）
        if (_timerText != null)
        {
            _timerText.text = minutes.ToString("00") + ":" + seconds.ToString("00");
        }
        
        // フィルバーを更新（残り時間の割合で表示）
        if (_timerBar != null)
        {
            _timerBar.fillAmount = Mathf.InverseLerp(0, _countdownTime, _currentTime);
        }
    }

    // 外部から残り時間を取得
    public float GetRemainingTime()
    {
        return _currentTime;
    }
}