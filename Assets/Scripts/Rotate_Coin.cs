using UnityEngine;

public class Rotate_Coin : MonoBehaviour
{
    public Vector3 rotateAxis;

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(rotateAxis);
    }
}
