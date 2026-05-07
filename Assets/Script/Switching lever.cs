using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Switchinglever : MonoBehaviour
{
    private int _correction =6; //補正値
    private bool _hasPlayed = true; //音を鳴らすためのフラグ
    private AudioSource _audioSource;

    // Start is called before the first frame update
    void Start()
    {
        _audioSource = GetComponent<AudioSource>();  
    }
    // Update is called once per frame
    void Update()
    {
        switchinglever();
    }
    
    public maintable._enum switchinglever()
    {
        float currentXrotation = this.transform.rotation.eulerAngles.x - _correction; //初期270(補正込)反時計回りで＋ 何故Zじゃない
        if (currentXrotation <= 275)
        {
            PlayAudio();
            return maintable._enum.left;
        }
        else if(currentXrotation >= 345)
        {
            PlayAudio();
            return maintable._enum.right;
        }
        else
        {
            _hasPlayed = false;
            return maintable._enum.Neutral;
        }
    }

    void PlayAudio()
    {
        // AudioSourceが再生中でない場合かつ一度の入力に一度だけに音を鳴らす
        if (!_audioSource.isPlaying && !_hasPlayed) 
        {
            _audioSource.Play();
            _hasPlayed = true; 
        } 

    }

    public float switchinglever2()//debag用
    {
        float currentXrotation = this.transform.rotation.eulerAngles.x - _correction;//269.9~348.09が可動域になる。
        return currentXrotation;
    }
}
