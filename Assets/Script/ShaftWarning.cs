using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShaftWarning : MonoBehaviour
{
    public GameObject OculusHand_L;
    public GameObject OculusHand_R;
    [SerializeField] private ObjectRotator _objectRotator;
    [SerializeField] private AudioSource _warningAudioSource;
    private bool _isHitting = false; // ハンドが主軸に触れているかどうか
    private bool _hasPlayed = false; // 警告音が再生されたかどうか

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (_isHitting && _objectRotator.isRotating && !_hasPlayed)
        {
            _warningAudioSource.Play();
            _hasPlayed = true;
        }
        else if (!_isHitting || !_objectRotator.isRotating)
        {
            _hasPlayed = false;
        }
    }

    // void OnCollisionEnter(Collision collision)
    // {
    //     if (collision.gameObject == OculusHand_L || collision.gameObject == OculusHand_R)
    //         _isHitting = true;
    // }

    // void OnCollisionExit(Collision collision)
    // {
    //     if (collision.gameObject == OculusHand_L || collision.gameObject == OculusHand_R)
    //         _isHitting = false;
    // }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "l_handMeshNode" || collision.gameObject.name == "r_handMeshNode")
        {
            _isHitting = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.name == "l_handMeshNode" || collision.gameObject.name == "r_handMeshNode")
        {
            _isHitting = false;
        }
    }
}
