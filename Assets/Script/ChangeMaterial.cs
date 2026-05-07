using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class SequentialLightManager : MonoBehaviour
{
    [System.Serializable]
    public class LightObject
    {
        [Header("オブジェクト設定")]
        public GameObject targetObject;
        public Material normalMaterial;
        public Material alertMaterial;
        
        [Header("Bloomエフェクト設定")]
        public PostProcessVolume postProcessVolume;
        [Range(0f, 20f)]
        public float bloomIntensity = 10f;
        
        [Header("このオブジェクトが光るプロセス番号")]
        public int lightProcessIndex = 0; // 各オブジェクト個別に設定
        
        [Header("オブジェクト識別名（動的制御用）")]
        public string objectIdentifier = ""; // 動的制御用の識別名
        
        [HideInInspector]
        public Bloom bloomEffect;
        [HideInInspector]
        public MeshRenderer meshRenderer;
    }

    [Header("光らせるオブジェクト一覧")]
    [SerializeField] private List<LightObject> lightObjects = new List<LightObject>();
    
    [Header("プロセス連携設定")]
    [SerializeField] private ProcessUI processUI;
    
    private int previousProcessIndex = -1;

    void Start()
    {
        InitializeLightObjects();
        
        // 初期状態を設定
        if (processUI != null)
        {
            previousProcessIndex = processUI.currentProcessIndex;
            UpdateLightState();
        }
    }

    void Update()
    {
        // プロセスインデックスの変化を監視
        if (processUI != null && processUI.currentProcessIndex != previousProcessIndex)
        {
            previousProcessIndex = processUI.currentProcessIndex;
            UpdateLightState();
        }
    }

    /// <summary>
    /// LightObjectsの初期化
    /// </summary>
    private void InitializeLightObjects()
    {
        for (int i = 0; i < lightObjects.Count; i++)
        {
            LightObject lightObj = lightObjects[i];
            
            if (lightObj.targetObject != null)
            {
                // MeshRendererを取得
                lightObj.meshRenderer = lightObj.targetObject.GetComponent<MeshRenderer>();
                
                if (lightObj.meshRenderer == null)
                {
                    Debug.LogWarning($"LightObject[{i}]: MeshRendererが見つかりません - {lightObj.targetObject.name}");
                    continue;
                }
                
                // Bloomエフェクトを取得
                if (lightObj.postProcessVolume != null)
                {
                    lightObj.postProcessVolume.profile.TryGetSettings(out lightObj.bloomEffect);
                }
                
                // オブジェクト識別名が設定されていない場合、オブジェクト名を使用
                if (string.IsNullOrEmpty(lightObj.objectIdentifier))
                {
                    lightObj.objectIdentifier = lightObj.targetObject.name;
                }
                
                // 初期状態を通常マテリアルに設定
                SetObjectToNormal(lightObj);
            }
        }
    }

    /// <summary>
    /// 現在のプロセスに応じて光る状態を更新（個別制御）
    /// </summary>
    private void UpdateLightState()
    {
        int currentProcess = processUI.currentProcessIndex;
        
        foreach (LightObject lightObj in lightObjects)
        {
            if (lightObj.targetObject != null)
            {
                // このオブジェクトが現在のプロセスで光る設定かチェック
                if (lightObj.lightProcessIndex == currentProcess && lightObj.lightProcessIndex >= 0)
                {
                    SetObjectToAlert(lightObj);
                    Debug.Log($"Process[{currentProcess}]: {lightObj.targetObject.name} が光りました");
                }
                else
                {
                    SetObjectToNormal(lightObj);
                }
            }
        }
        
        Debug.Log($"現在のプロセス: {currentProcess}");
    }

    /// <summary>
    /// 特定のオブジェクトを通常状態に設定
    /// </summary>
    private void SetObjectToNormal(LightObject lightObj)
    {
        if (lightObj.meshRenderer != null && lightObj.normalMaterial != null)
        {
            lightObj.meshRenderer.material = lightObj.normalMaterial;
        }
        
        if (lightObj.bloomEffect != null)
        {
            lightObj.bloomEffect.enabled.value = false;
        }
    }

    /// <summary>
    /// 特定のオブジェクトをアラート状態に設定
    /// </summary>
    private void SetObjectToAlert(LightObject lightObj)
    {
        if (lightObj.meshRenderer != null && lightObj.alertMaterial != null)
        {
            lightObj.meshRenderer.material = lightObj.alertMaterial;
        }
        
        if (lightObj.bloomEffect != null)
        {
            lightObj.bloomEffect.enabled.value = true;
            lightObj.bloomEffect.intensity.value = lightObj.bloomIntensity;
        }
    }

    /// <summary>
    /// 全オブジェクトを通常状態に設定
    /// </summary>
    public void SetAllObjectsToNormal()
    {
        foreach (LightObject lightObj in lightObjects)
        {
            SetObjectToNormal(lightObj);
        }
    }

    /// <summary>
    /// 全オブジェクトをアラート状態に設定
    /// </summary>
    public void SetAllObjectsToAlert()
    {
        foreach (LightObject lightObj in lightObjects)
        {
            SetObjectToAlert(lightObj);
        }
    }

    /// <summary>
    /// 特定のオブジェクトのプロセス番号を動的に変更
    /// </summary>
    public void SetObjectLightProcess(int objectIndex, int processIndex)
    {
        if (objectIndex >= 0 && objectIndex < lightObjects.Count)
        {
            lightObjects[objectIndex].lightProcessIndex = processIndex;
            UpdateLightState(); // 即座に更新
        }
    }

    /// <summary>
    /// オブジェクト名でプロセス番号を動的に変更
    /// </summary>
    public void SetObjectLightProcessByName(string objectName, int processIndex)
    {
        for (int i = 0; i < lightObjects.Count; i++)
        {
            LightObject lightObj = lightObjects[i];
            if (lightObj.objectIdentifier == objectName || 
                (lightObj.targetObject != null && lightObj.targetObject.name == objectName))
            {
                lightObj.lightProcessIndex = processIndex;
                Debug.Log($"{objectName}のプロセス番号を{processIndex}に変更しました");
            }
        }
        UpdateLightState(); // 即座に更新
    }

    /// <summary>
    /// 指定したプロセスで光るオブジェクトを全て取得
    /// </summary>
    public List<GameObject> GetObjectsForProcess(int processIndex)
    {
        List<GameObject> objectsForProcess = new List<GameObject>();
        
        foreach (LightObject lightObj in lightObjects)
        {
            if (lightObj.lightProcessIndex == processIndex && lightObj.targetObject != null && processIndex >= 0)
            {
                objectsForProcess.Add(lightObj.targetObject);
            }
        }
        
        return objectsForProcess;
    }


}