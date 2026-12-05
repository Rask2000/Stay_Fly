
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class NPCBehaviour : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform[] wanderPoints;
    [SerializeField] private OpenCloseWindow[] windows;
    [SerializeField] private Transform[] stepAwayPoints;
    [SerializeField] private WindowManager windowManager;

//starting wander
    private void Start()
    {
        StartCoroutine(Wander());
    }

//chooses a randon wnader point object and sets destionation to its postition
    private Transform ChooseRandomPoint()
    {
        int randomIndex = Random.Range(0, wanderPoints.Length);

        Transform target = wanderPoints[randomIndex];

        agent.SetDestination(target.position);

        return target;
    }

//doesnt stop till its at its destination
    private IEnumerator WaitUntilArrived()
    {
        while (agent.pathPending)
        {
            yield return null;
        }

        while (agent.remainingDistance > agent.stoppingDistance)
        {
            yield return null;
        }
    }
    
    private IEnumerator WalkToWindow(OpenCloseWindow targetWindow)
    {
    
// sets destination to a window and then wiats to proceed till arrived
    agent.SetDestination(targetWindow.transform.position);

    yield return WaitUntilArrived();

//uses OpenWindow from windowManager, to open the target window
    windowManager.OpenWindow(targetWindow);

        // Walk away
        int randomIndex = Random.Range(0, stepAwayPoints.Length);
        Transform stepAwayPoint = stepAwayPoints[randomIndex];

        agent.SetDestination(stepAwayPoint.position);

        yield return WaitUntilArrived();

        // Wait for 3 seconds
        yield return new WaitForSeconds(3f);

        // Return to the window
        agent.SetDestination(targetWindow.transform.position);

        yield return WaitUntilArrived();

    //close window again
        windowManager.CloseWindow(targetWindow);
    }


    private IEnumerator Wander()
{
    while (true)
    {
        //walk to a random spot
        ChooseRandomPoint();
        yield return WaitUntilArrived();

//if theres a window and random value match (just to add randomness to the behaviour)
        if (windows.Length > 0 && Random.value < 0.3f)
        {
            //checks if it can open window (just on open at a time)
            if (windowManager.CanOpenWindow())
            {
                int randomIndex = Random.Range(0, windows.Length);
                OpenCloseWindow selectedWindow = windows[randomIndex];

                Debug.Log("Selected window: " + selectedWindow.name);
 //run the window routine
                yield return WalkToWindow(selectedWindow);
            }
        }

        float waitTime = Random.Range(2f, 5f);
        yield return new WaitForSeconds(waitTime);
    }
}
}
