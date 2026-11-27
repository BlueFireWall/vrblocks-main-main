
#nullable enable

using UnityEngine;

public class DetectTurtle
{
    private PlayerUIManager? playerUIManager;
    public GameObject? Goal;
    public GameObject? Turtle;

    private readonly float distanceActivationThreshold = 0.25f;
    private bool isNearby;

    void AddTurtleListener()
    {
        if (Turtle != null)
        {
            TurtleMovement? movement = Turtle.GetComponent<TurtleMovement>();

            if (movement != null)
            {
                movement.EndOfMovementEvent.RemoveListener(CheckDistance);
                movement.EndOfMovementEvent.AddListener(CheckDistance);
            }
        }

        GameObject? managerObject = GameObject.Find("PlayerUIManager");

        if (managerObject != null)
        {
            playerUIManager = managerObject.GetComponent<PlayerUIManager>();
        }
        else
        {
            playerUIManager = null;
            Debug.LogWarning("PlayerUIManager not found.");
        }
    }

    void RemoveTurtleListener()
    {
        if (Turtle != null)
        {
            TurtleMovement? movement = Turtle.GetComponent<TurtleMovement>();

            if (movement != null)
            {
                movement.EndOfMovementEvent.RemoveListener(CheckDistance);
            }
        }
    }

    public void FindTurtle()
    {
        RemoveTurtleListener();

        Turtle = GameObject.Find("/MapSpawner/Turtle");
        Goal = GameObject.Find("/MapSpawner/GoalFlag");

        isNearby = false;

        if (Turtle == null || Goal == null)
        {
            Debug.LogError("Turtle or Goal not found.");
            return;
        }

        AddTurtleListener();
    }

    public void SetTurtleAndGoal(TurtleMovement tempTurtle, GameObject goal)
    {
        RemoveTurtleListener();

        Turtle = tempTurtle != null ? tempTurtle.gameObject : null;
        Goal = goal;

        isNearby = false;

        AddTurtleListener();
    }

    void CheckDistance()
    {
        if (Turtle == null || Goal == null || playerUIManager == null)
        {
            Debug.LogError(
                "Turtle, Goal, or PlayerUIManager is null for CheckDistance."
            );
            return;
        }

        float distance = Vector3.Distance(
            Goal.transform.position,
            Turtle.transform.position
        );

        if (distance <= distanceActivationThreshold)
        {
            if (!isNearby)
            {
                isNearby = true;

                Debug.Log("Goal reached!");

                TurtleMovement? movement = Turtle.GetComponent<TurtleMovement>();

                if (movement != null)
                {
                    movement.Success();
                }

                playerUIManager.EnableEndScreen();
            }
        }
        else
        {
            isNearby = false;
        }
    }
}
