using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GearLeverLock : MonoBehaviour
{
    private int _currentZrotation;
    public int CurrentZrotation => _currentZrotation;
    public bool _SoundJudge;
    [SerializeField] private AudioSource audioSource;
    public GameObject PowerFeedChangeDialBackHandGrab;
    //public GameObject PowerFeedChangeDialMiddleHandGrab;
    public GameObject PowerFeedChangeDialFrontHandGrab;
    [SerializeField] private GameObject ATlever;
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        _SoundJudge = true;
    }

    // Update is called once per frame
    void Update()
    {
        _currentZrotation = (int)this.transform.rotation.eulerAngles.z;
        if (_currentZrotation >= 10 && _currentZrotation <= 30) {
            PowerFeedChangeDialBackHandGrab.SetActive(false);
            //PowerFeedChangeDialMiddleHandGrab.SetActive(false);
            PowerFeedChangeDialFrontHandGrab.SetActive(false);
            ATlever.SetActive(true);
            if (_SoundJudge) {
                audioSource.Play();
                _SoundJudge = false;
            }

        }
        else {
            PowerFeedChangeDialBackHandGrab.SetActive(true);
            //PowerFeedChangeDialMiddleHandGrab.SetActive(true);
            PowerFeedChangeDialFrontHandGrab.SetActive(true);
            ATlever.SetActive(false); // ATleverをロック
            _SoundJudge = true;
        }
    }
}
