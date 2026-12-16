using UnityEngine;

public class joyStick : MonoBehaviour
{
    public RectTransform joyStickObj;
    public RectTransform stick;

    private void Awake()
    {
        joyStickObj = GetComponent<RectTransform>();
    }
}
