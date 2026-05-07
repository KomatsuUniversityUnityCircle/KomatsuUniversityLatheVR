using UnityEngine;


public class Zhandle_2 : MonoBehaviour
{
    public float rotationSpeed; //回転速度(度/秒)
    public bool isMovingForward = false;
    public bool isMovingBackward = false;
    public maintable  _mainTableReference; // maintableスクリプトへの参照
    private float speed;
    
    void Update()
    {
        if( _mainTableReference.hand){
            if (Input.GetKeyDown(KeyCode.D))
            {
                isMovingForward = !isMovingForward;
                isMovingBackward = false;
            }
            
            if (Input.GetKeyDown(KeyCode.A))
            {
                isMovingBackward = !isMovingBackward;
                isMovingForward = false;
            }
            
            if (isMovingForward)
            {
                transform.Rotate(0, -rotationSpeed * Time.deltaTime, 0);
            }
            else if (isMovingBackward)
            {
                transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
            }
        }

        if ( _mainTableReference.auto){
            //speed =   _mainTableReference.speedA * rotationSpeed;
            //transform.Rotate(0, 0, -rotationSpeed * Time.deltaTime);
            
            if ( _mainTableReference.isMovingForward)
            {
                // maintableが前方に移動しているとき、z軸を中心に正の方向に回転
                transform.Rotate(0, speed * Time.deltaTime, 0);
            }
            else if ( _mainTableReference.isMovingBackward)
            {
                // maintableが後方に移動しているとき、z軸を中心に負の方向に回転
                transform.Rotate(0,  -speed * Time.deltaTime,0);
            }
        }
    }
}