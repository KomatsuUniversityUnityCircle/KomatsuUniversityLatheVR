using UnityEngine;
using TMPro;
using System.Collections.Generic; 
using System.Linq; 

public class InGameConsole : MonoBehaviour
{
    [Header("UI")]
    [Tooltip("ログを表示するTextMeshProコンポーネント")]
    public TextMeshProUGUI logText;

    [Header("Settings")]
    [Tooltip("画面に表示するログの最大行数")]
    public int maxLines = 15;
    
    [Tooltip("1行のログの最大文字数。これを超えると省略されます。")]
    public int maxCharactersPerLine = 50;

    // ログメッセージを保持するためのリスト
    private List<string> logList;

    void Awake()
    {
        logList = new List<string>();
    }

    void OnEnable()
    {
        Application.logMessageReceived += HandleLog;
    }

    void OnDisable()
    {
        Application.logMessageReceived -= HandleLog;
    }
    
    private void HandleLog(string logString, string stackTrace, LogType type)
    {
        // 文字数制限の処理
        if (logString.Length > maxCharactersPerLine)
        {
            logString = logString.Substring(0, maxCharactersPerLine - 3) + "...";
        }

        // リストにログが1つ以上あり、かつ最後のログが新しいログと同じ場合
        if (logList.Count > 0 && logList[logList.Count - 1] == logString)
        {
            // 最後のログ（古い同じログ）を削除
            logList.RemoveAt(logList.Count - 1);
        }

        // 新しいログをリストに追加
        logList.Add(logString);

        // リストの行数が最大値を超えていたら、一番古いログを削除
        while (logList.Count > maxLines)
        {
            logList.RemoveAt(0);
        }

        string displayText = string.Join("\n", logList);

        if (logText != null)
        {
            logText.text = displayText;
        }
    }
}