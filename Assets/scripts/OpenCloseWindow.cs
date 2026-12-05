
using UnityEngine;
using System.Collections;

public class OpenCloseWindow : MonoBehaviour
{
    [SerializeField] private float openHeight = 6f;
    [SerializeField] private float openDuration = 5f;

    private Vector3 closedPosition;
    private Vector3 openPosition;

    private bool isOpen = false;
    private bool isMoving = false;

//sets the closed postion as the initial position, making sure that we dont have a moment of opening, and then just pushing it further up.
//open position is closed position + the amount that it can get opened
    private void Start()
    {
        closedPosition = transform.position;
        openPosition = closedPosition + Vector3.up * openHeight;
    }

//lets us know if window is open
    public bool IsOpen()
    {
        return isOpen;
    }

//checks whether window is already open or its currently being opened, if not it opens window.
    public void Open()
    {
        if (isOpen || isMoving)
        {
            return;
        }

        StopAllCoroutines();
        StartCoroutine(MoveWindow(closedPosition, openPosition, true));
    }

//same as for opening but opposite. here its closing
    public void Close()
    {
        if (!isOpen || isMoving)
        {
            return;
        }

        StopAllCoroutines();
        StartCoroutine(MoveWindow(openPosition, closedPosition, false));
    }

//smoothly moves window from its position to its target position
    private IEnumerator MoveWindow(
        Vector3 startPosition,
        Vector3 targetPosition,
        bool opening)
    {
        isMoving = true;

        float elapsed = 0f;

        while (elapsed < openDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / openDuration);

            transform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                t

                
            );

            yield return null;
        }

        transform.position = targetPosition;

        isOpen = opening;
        isMoving = false;
    }

   
}
