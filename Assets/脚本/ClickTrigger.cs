using UnityEngine;
using UnityEngine.Events;

public class ClickTrigger : MonoBehaviour
{
    public UnityEvent OnClicked;
    void OnMouseDown() { OnClicked.Invoke(); }
}