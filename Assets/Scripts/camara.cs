using UnityEngine;

public class camara : MonoBehaviour
{

    public Transform target;

    public void LateUpdate(){
        transform.position = new Vector3(target.position.x, target.position.y, 1);
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }


}
