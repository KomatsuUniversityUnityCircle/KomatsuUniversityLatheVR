using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Oculus.Interaction;
using Unity.VisualScripting;

public class StickContrain_SetActive : MonoBehaviour
{

    private bool _StickContrainSet;
    [SerializeField] private GameObject _stick;
    
    // Start is called before the first frame update
    void Start()
    {
        _StickContrainSet = true;
        var ComponentOGTT = _stick.GetComponent<OneGrabTranslateTransformer>();
    }

    // Update is called once per frame
    void Update()
    {

        if (_StickContrainSet)
        {
            _stick.transform.localEulerAngles = new Vector3(-90f, 0f, 0f);
            Vector3 sticklocalPos = _stick.transform.position;
            sticklocalPos.x = 0f; // y座標を0に固定
            sticklocalPos.z = 0f; // x座標を0に固定
        }

    }
    void OnTriggerEnter(Collider collider) {
        if (collider.gameObject.name == "StickContrainSet") {
            _StickContrainSet = true;
        }
    }

    void OnTriggerExit(Collider collider) {
        if (collider.gameObject.name == "StickContrainSet") {
            _StickContrainSet = false;
        }
    }
}
