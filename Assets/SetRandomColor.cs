using UnityEngine;

public class SetRandomColor : MonoBehaviour
{
    void Awake()
    {
        this.GetComponent<MeshRenderer>().material.color = new Color(Random.Range(0, 1f), Random.Range(0, 1f), Random.Range(0, 1f));
    }

}
