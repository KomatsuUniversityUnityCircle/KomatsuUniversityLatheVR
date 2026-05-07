using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AttentionUI : MonoBehaviour
{
    [SerializeField] private TMP_Text attentionUI;
    
    private List<string> attentions;

    void Awake()
    {
        attentions = new List<string>
        {
            "主軸切替レバーが中立になっていません",      // 0
            "送り変換ダイヤルがロックされていません"      // 1
        };
    }

    // 単一の警告を表示
    public void SetAttentionText(int index)
    {
        if (attentionUI != null && index >= 0 && index < attentions.Count)
        {
            attentionUI.text = attentions[index];
        }
    }

    // 複数の警告を連結して表示
    public void SetAttentionTexts(params int[] indices)
    {
        if (attentionUI == null || indices.Length == 0) return;
        
        List<string> messages = new List<string>();
        foreach (int index in indices)
        {
            if (index >= 0 && index < attentions.Count)
            {
                messages.Add(attentions[index]);
            }
        }
        
        attentionUI.text = string.Join("\n", messages);
    }
}