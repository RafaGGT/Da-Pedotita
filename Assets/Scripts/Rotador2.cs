using UnityEngine;

public class Rotador2 : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(new Vector3(45, 90, 135) * Time.deltaTime);
    }
}