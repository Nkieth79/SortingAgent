using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;

public class SortingAgent : Agent
{
    [Header("Agent Settings")]
    public float moveSpeed = 50f;
    private Rigidbody rBody;

    [Header("Objects to Sort")]
    public Transform[] objectsToSort;

    private Vector3[] previousObjectPositions;

    public override void Initialize()
    {
        rBody = GetComponent<Rigidbody>();
        previousObjectPositions = new Vector3[objectsToSort.Length];
    }

    public override void OnEpisodeBegin()
    {
        transform.localPosition = new Vector3(0, 0.5f, -4f);
        rBody.velocity = Vector3.zero;
        rBody.angularVelocity = Vector3.zero;

        for (int i = 0; i < objectsToSort.Length; i++)
        {
            if (objectsToSort[i] == null) continue;

            objectsToSort[i].localPosition = new Vector3(Random.Range(-3f, 3f), 0.5f, 0f);
            previousObjectPositions[i] = objectsToSort[i].localPosition;

            Rigidbody objRb = objectsToSort[i].GetComponent<Rigidbody>();
            if (objRb != null)
            {
                objRb.velocity = Vector3.zero;
                objRb.angularVelocity = Vector3.zero;
            }
        }
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(transform.localPosition);
        sensor.AddObservation(rBody.velocity);

        foreach (var obj in objectsToSort)
        {
            if (obj == null) continue;
            sensor.AddObservation(obj.localPosition);
        }
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        AddReward(-0.001f); // Small time penalty

        float moveX = actions.ContinuousActions[0];
        float moveZ = actions.ContinuousActions[1];
        rBody.AddForce(new Vector3(moveX, 0, moveZ) * moveSpeed);

        if (transform.localPosition.y < 0)
        {
            AddReward(-0.5f);
            EndEpisode();
        }
    }

    void FixedUpdate()
    {
        int sortedCount = 0; // Track how many objects are currently in the bin

        for (int i = 0; i < objectsToSort.Length; i++)
        {
            if (objectsToSort[i] == null) continue;

            Vector3 targetBin = objectsToSort[i].name.ToLower().Contains("red")
                ? new Vector3(-4.6f, 0.5f, 4f)
                : new Vector3(4.4f, 0.5f, 4f);

            float currentDistance = Vector3.Distance(objectsToSort[i].localPosition, targetBin);
            float previousDistance = Vector3.Distance(previousObjectPositions[i], targetBin);

            // Reward shaping: Did the agent push the object closer?
            if (currentDistance < previousDistance - 0.01f)
            {
                AddReward(0.05f); // Reward for getting closer
            }
            else if (currentDistance > previousDistance + 0.01f)
            {
                AddReward(-0.05f); // Penalty for pushing it away
            }

            // If this specific object is sorted, count it
            if (currentDistance < 1.5f)
            {
                sortedCount++;
            }

            previousObjectPositions[i] = objectsToSort[i].localPosition;
        }

        // Only end the episode if ALL objects are successfully sorted
        if (sortedCount == objectsToSort.Length)
        {
            AddReward(2.0f); // Big bonus for finishing the whole task
            EndEpisode();
        }
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var continuousActions = actionsOut.ContinuousActions;
        continuousActions[0] = Input.GetAxis("Horizontal");
        continuousActions[1] = Input.GetAxis("Vertical");
    }
}