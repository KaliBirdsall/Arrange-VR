using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class FloatHover : MonoBehaviour
{
    public float hoverHeight = 0.1f;
    public float hoverSpeed = 1f;

    private Vector3 startPosition;
    private bool isGrabbed = false;
    private bool inZone = false;
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;

    void Start()
    {
        startPosition = transform.position;
        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(OnGrab);
            grabInteractable.selectExited.AddListener(OnRelease);
        }
    }

    void Update()
    {
        if (!isGrabbed && !inZone)
        {
            float newY = startPosition.y + Mathf.Sin(Time.time * hoverSpeed) * hoverHeight;
            transform.position = new Vector3(startPosition.x, newY, startPosition.z);
        }
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        isGrabbed = true;
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        isGrabbed = false;
        if (!inZone)
        {
            startPosition = transform.position;
        }
    }

    public void EnteredZone()
    {
        inZone = true;
    }

    public void ExitedZone()
    {
        inZone = false;
        startPosition = transform.position;
    }
}