using UnityEngine;

public class Scroll : MonoBehaviour
{
    public float Speed = .001f;


    void FixedUpdate()
    {
        gameObject.GetComponent<Transform>().position = transform.position - new Vector3(0, 0, Speed);
    }
}
