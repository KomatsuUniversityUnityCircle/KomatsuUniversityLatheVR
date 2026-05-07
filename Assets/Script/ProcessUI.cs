using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ProcessUI : MonoBehaviour
{
    [SerializeField] private TMP_Text topictext;
    [SerializeField] private TMP_Text processtext;
    
    public int currentProcessIndex { get; private set; } = 0;
    public int currentTopicIndex { get; private set; } = 0;

    private List<string> topics;
    private List<string> processes;

    void Awake()
    {
        topics = new List<string>
        {
            "<取り付け>",              // 0
            "<送り速度の設定>",         // 1
            "<主軸回転速度の設定>",     // 2
            "<端面の加工準備>",         // 3
            "<端面の加工>",             // 4
            "<センター穴加工>",         // 5　以下未実装
            "<回転センターをセット>",   // 6
            "<外径の加工準備>",         // 7
            "<外径の加工>"              // 8
        };

        processes = new List<string>
        {
            "主軸切換レバーが中立になっているか、送り変換ダイヤルがロックされているか確認する",  // 0
            "チャックハンドルを取り外す",                                                // 1
            "チャックハンドルでチャックを開く",                                          // 2
            "チャックハンドルでチャックを締める",                                        // 3
            "チャックハンドルを元に戻す",                                                // 4
            "送り変換ダイヤルのロックを解除する",                                        // 5
            "送り速度を0.075mm/rev(D6)に設定する",                              // 6
            "送り変換ダイヤルをロックする",                                              // 7
            "主軸変速ダイヤルで主軸回転速度を795rpmに設定する",                          // 8
            "主軸切替レバーを高速にする",                                                // 9
            "起動レバーを上げる",                                                        // 10
            "縦送りハンドルを左に回し、刃物を素材に近づける",                              // 11
            "横送りハンドルを右に回し、端面の内側へ移動させる",                            // 12
            "刃物送り台ハンドルを使い、ゆっくり右に回しながら端面にすらす",                 // 13
            "横送りハンドルを左に回し、外側に逃がす",                                     // 14
            "デジタルカウンターのZを押す"                                        // 15
        };
    }

    public void SetProcessText(int index)
    {
        if (processtext != null && index >= 0 && index < processes.Count)
        {
            processtext.text = processes[index];
            currentProcessIndex = index;
        }
    }

    public void SetTopicText(int index)
    {
        if (topictext != null && index >= 0 && index < topics.Count)
        {
            topictext.text = topics[index];
            currentTopicIndex = index;
        }
    }
}