using UnityEngine;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    int nuber = 0;
    string player = "four";
    bool isPlayer = false;
    string grade = "A";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(player);
    }

    // Update is called once per frame
    void Update()
    {
        Transform t = gameObject.GetComponent<Transform>();
        t.Translate(0, 0, 01f);
    }
}
