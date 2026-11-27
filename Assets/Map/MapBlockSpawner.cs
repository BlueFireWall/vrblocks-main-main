
#nullable enable

using UnityEngine;
using System.Linq;

#if UNITY_EDITOR
using UnityEditor;

[CustomEditor(typeof(MapBlockSpawner))]
public class MapBlockSpawnerMenu : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        MapBlockSpawner mapBlockSpawner =
            (MapBlockSpawner)target;

        if (GUILayout.Button("Spawn Entities"))
        {
            if (mapBlockSpawner.transform.childCount == 0)
            {
                mapBlockSpawner.SpawnEntities();
            }
            else
            {
                Debug.Log(
                    "Map GameObject contains children. Skipping Spawn"
                );
            }
        }

        if (GUILayout.Button("Clear Children"))
        {
            mapBlockSpawner.ClearMap();
        }
    }
}
#endif

[ExecuteInEditMode]
public class MapBlockSpawner : MonoBehaviour
{
    public GameObject mapBlock = null!;
    public GameObject goalObject = null!;
    public TurtleMovement turtle = null!;
    public MapBlockScriptableObject mapValues = null!;

    private readonly DetectTurtle detectTurtle = new DetectTurtle();

    private void Start()
    {
        if (transform.childCount == 0)
        {
            SpawnEntities();
        }
        else
        {
            detectTurtle.FindTurtle();
        }
    }

    public void SpawnEntities()
    {
        if (mapBlock == null ||
            goalObject == null ||
            turtle == null ||
            mapValues == null)
        {
            Debug.LogError(
                "MapBlockSpawner: Required references are missing."
            );
            return;
        }

        Vector3 startPositionOffset = mapValues.blockScale / 2f;

        GameObject? currentEntity = null;

        for (int i = 0; i < mapValues.spawnPoints.Length; i++)
        {
            Vector3 coords =
                startPositionOffset +
                Vector3.Scale(
                    mapValues.spawnPoints[i],
                    mapValues.blockScale
                );

            currentEntity = Instantiate(
                mapBlock,
                coords,
                Quaternion.identity
            );

            currentEntity.transform.SetParent(
                transform,
                false
            );

            currentEntity.name =
                mapValues.blockPrefabName + i;

            currentEntity.transform.localScale =
                mapValues.blockScale;
        }

        Vector3 goalCoords =
            startPositionOffset +
            Vector3.Scale(
                mapValues.goalSpawnPoint,
                mapValues.blockScale
            );

        GameObject generatedGoalObject = Instantiate(
            goalObject,
            goalCoords,
            Quaternion.Euler(mapValues.goalRotation)
        );

        generatedGoalObject.transform.SetParent(
            transform,
            false
        );

        generatedGoalObject.transform.localScale =
            mapValues.goalScale;

        generatedGoalObject.transform.position +=
            mapValues.goalPositionOffset;

        generatedGoalObject.name =
            mapValues.goalPrefabName;

        Vector3 turtleCoords =
            startPositionOffset +
            Vector3.Scale(
                mapValues.turtleSpawnPoint,
                mapValues.blockScale
            );

        TurtleMovement turtleEntity = Instantiate(
            turtle,
            turtleCoords,
            Quaternion.Euler(
                0f,
                mapValues.turtleRotation,
                0f
            )
        );

        turtleEntity.transform.SetParent(
            transform,
            false
        );

        turtleEntity.name =
            mapValues.turtlePrefabName;

        turtleEntity.movementDuration =
            mapValues.movementDuration;

        turtleEntity.animationSpeed =
            mapValues.animationSpeed;

        if (currentEntity != null)
        {
            BoxCollider? blockCollider =
                currentEntity.GetComponent<BoxCollider>();

            if (blockCollider != null)
            {
                turtleEntity.moveDistance = Vector3.Scale(
                    blockCollider.bounds.size,
                    mapValues.blockScale
                );
            }
        }

        detectTurtle.SetTurtleAndGoal(
            turtleEntity,
            generatedGoalObject
        );
    }

    public void ClearMap()
    {
        foreach (Transform child in
                 transform.Cast<Transform>().ToList())
        {
            DestroyImmediate(child.gameObject);
        }

        foreach (SphereCollider sCollider in
                 gameObject.GetComponents<SphereCollider>().ToList())
        {
            DestroyImmediate(sCollider);
        }
    }
}
