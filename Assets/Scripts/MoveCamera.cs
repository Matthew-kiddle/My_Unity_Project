using UnityEngine;

public class MoveCamera : MonoBehaviour
{
     public Transform playerPosition;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = playerPosition.position + new Vector3(0,0,-3);
    }
}
