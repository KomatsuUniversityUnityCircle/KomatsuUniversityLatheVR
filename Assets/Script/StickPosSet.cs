
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StickPosSet : MonoBehaviour
{
    private bool _isGrabbed;
    private bool _isHitting;
    private AudioSource _audioSource; // TODO 効果音を新規録音してアタッチ(4/18)
    private bool _hasPlayed;
    [SerializeField] private GameObject _stick;
    [System.NonSerialized]public bool SafetyKey; // チャックが定位置にあるかのチェック　trueの時、主軸が回転できるようになる。

    // Start is called before the first frame update
    void Start()
    {
        _isGrabbed = false;
        _isHitting = true;
        _audioSource = GetComponent<AudioSource>();
        _hasPlayed = true;
    }  

    // Update is called once per frame
    void Update()
    {
        if (_isHitting)
        {
            if (!_isGrabbed)
            {
                //_stick.transform.localPosition = new Vector3(0, 0, 0);
                _stick.transform.localPosition = new Vector3(7.654f, 6.870f, -0.354f);
                _stick.transform.localEulerAngles = new Vector3(-90f, 0f, 0f);
                SafetyKey = true;
                if (!_hasPlayed)
                {
                    _audioSource.Play();
                    _hasPlayed = true;
                }
            }
        }
        else
        {
            SafetyKey = false;
            // if (_hasPlayed) {
            //     _hasPlayed = false;
            // }
        }
    }

    public void Select()
    {
        _isGrabbed = true;
    }

    public void UnSelect()
    {
        _isGrabbed = false;
        _hasPlayed = false;
    }

    void OnTriggerEnter(Collider collider) {
        if (collider.gameObject.name == "stick HitBox") {
            _isHitting = true;
        }
    }

    void OnTriggerExit(Collider collider) {
        if (collider.gameObject.name == "stick HitBox") {
            _isHitting = false;
        }
    }
}
