using UnityEngine;

public class NPCVehicleMovement : MonoBehaviour
{
    public float vehicleSpeed = 5f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * vehicleSpeed * Time.deltaTime);
    }
}
