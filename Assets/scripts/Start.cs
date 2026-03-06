using Mono.Cecil.Cil;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI.Table;

public class StartLevel : MonoBehaviour
{
    [Header("Room Bounds")]
    public GameObject Room;
    public Vector3 roomCenter;
    public float roomWidth = 20f;
    public float roomDepth = 15f;
    public float floorY = 0f;

    [Header("Grid Settings")]
    public int rows = 4;
    public int columns = 5;
    public float seatSpacingX = 2.5f;
    public float seatSpacingZ = 2.5f;

    [Header("Prefabs")]
    public GameObject[] studentPrefabs;
    public GameObject[] tablePrefab;
    public GameObject[] collectiblePrefab;
    public GameObject professorPrefab;

    [Header("Player")]
    public GameObject playerPrefab;
    private GameObject playerObject;
    public Transform playerSpawnPoint;

    [Header("Collectibles")]
    public string[] possibleItemNames = { "Eraser", "Pencil", "Ruler" };

    [Header("NavMesh")]
    public NavMeshSurface navMeshSurface;

    private GameObject spawnedProfessor;
    private List<GameObject> spawnedStudents = new List<GameObject>();
    private List<GameObject> spawnedTables = new List<GameObject>();
    private List<GameObject> spawnedCollectibles = new List<GameObject>();
    private List<GameObject> spawnedPatrolPoints = new List<GameObject>();
    private List<Vector3> seatPositions = new List<Vector3>();

    private void Start()
    {
        StartCoroutine(WaitForGameManagerThenInit());
    }

    private IEnumerator WaitForGameManagerThenInit()
    {

        yield return new WaitUntil(() => GameManager.Instance != null);

        roomCenter = Room.transform.position;
        roomWidth = Room.transform.localScale.x * 10f;
        roomDepth = Room.transform.localScale.z * 10f;

        ReinitializeForNextLevel();
    }

    public void ReinitializeForNextLevel() => StartCoroutine(InitializeLevel());

    private IEnumerator InitializeLevel()
    {
        CleanupPreviousObjects();
        GenerateGridPositions();
        PlaceTables();
        PlaceCollectibles();

        yield return null;
        yield return null;
        navMeshSurface.BuildNavMesh();
        yield return new WaitUntil(() => IsNavMeshReady());

        GeneratePatrolPoints();
        PlaceProfessor();
        PlaceStudents();
        ResetPlayer();

        GameManager.Instance.answersCollected = 0;
    }


    private void GenerateGridPositions()
    {
        seatPositions.Clear();

        float totalWidth = (columns - 1) * seatSpacingX;
        float totalDepth = (rows - 1) * seatSpacingZ;

        Vector3 start = new Vector3(
            roomCenter.x - totalWidth / 2f,
            floorY,
            roomCenter.z - totalDepth / 2f
        );


        for (int row = 0; row < rows; row++)
            for (int col = 0; col < columns; col++)
{                seatPositions.Add(start + new Vector3(col * seatSpacingX, 0f, row * seatSpacingZ));            }

    }


    private Dictionary<Vector3, GameObject> seatToTable = new Dictionary<Vector3, GameObject>();

    private void PlaceTables()
    {
        if (tablePrefab == null || tablePrefab.Length == 0) return;
        seatToTable.Clear();

        List<Vector3> shuffledSeats = Shuffle(new List<Vector3>(seatPositions));

        foreach (Vector3 pos in shuffledSeats)
        {
            int tableLayer = LayerMask.GetMask("Tables", "Wall");
            if (Physics.CheckSphere(pos, 0.5f, tableLayer))
                continue;

            int index = Random.Range(0, tablePrefab.Length);
            var table = Instantiate(tablePrefab[index], pos, Quaternion.identity);
            table.transform.localScale *= 2f;
            spawnedTables.Add(table);
            seatToTable[pos] = table;
        }
    }


    private void PlaceCollectibles()
    {
        if (collectiblePrefab == null) return;

        int needed = GameManager.Instance.answersNeededPerLevel;
        List<Vector3> shuffled = Shuffle(new List<Vector3>(seatPositions));

        for (int i = 0; i < needed && i < shuffled.Count; i++)
        {
            int index = Random.Range(0, collectiblePrefab.Length);
            GameObject go = Instantiate(collectiblePrefab[index], shuffled[i] + Vector3.up*3, Quaternion.identity);
            CollectibleObject col = go.GetComponent<CollectibleObject>();
            if (col != null)
                col.objectName = possibleItemNames[Random.Range(0, possibleItemNames.Length)];
            spawnedCollectibles.Add(go);
        }
    }


    private void GeneratePatrolPoints()
    {
        foreach (var p in spawnedPatrolPoints) if (p != null) Destroy(p);
        spawnedPatrolPoints.Clear();

        float totalDepth = (rows - 1) * seatSpacingZ;
        float startZ = roomCenter.z - totalDepth / 2f;
        float leftX = roomCenter.x - roomWidth / 2f + 1f;
        float rightX = roomCenter.x + roomWidth / 2f - 1f;
        float y = floorY + 0.1f;

        for (int row = 0; row < rows - 1; row++)
        {

            float aisleZ = startZ + row * seatSpacingZ + seatSpacingZ / 2f;

            bool leftToRight = row % 2 == 0;

            AddPatrolPoint(new Vector3(leftToRight ? leftX : rightX, y, aisleZ));
            AddPatrolPoint(new Vector3(leftToRight ? rightX : leftX, y, aisleZ));
        }
    }

    private void AddPatrolPoint(Vector3 pos)
    {

        NavMeshHit hit;
        if (NavMesh.SamplePosition(pos, out hit, 2f, NavMesh.AllAreas))
            pos = hit.position;

        GameObject pp = new GameObject("PatrolPoint");
        pp.transform.position = pos;
        spawnedPatrolPoints.Add(pp);
    }


    private void PlaceProfessor()
    {
        if (professorPrefab == null) return;

        Vector3 spawnPos = new Vector3(roomCenter.x, floorY, roomCenter.z - roomDepth / 2f + 1f);

        NavMeshHit hit;
        if (NavMesh.SamplePosition(spawnPos, out hit, 3f, NavMesh.AllAreas))
            spawnPos = hit.position;

        spawnedProfessor = Instantiate(professorPrefab, spawnPos, Quaternion.identity);

        ProfessorAI ai = spawnedProfessor.GetComponent<ProfessorAI>();
        if (ai != null)
        {
            ai.patrolPoints = new Transform[spawnedPatrolPoints.Count];
            for (int i = 0; i < spawnedPatrolPoints.Count; i++)
                ai.patrolPoints[i] = spawnedPatrolPoints[i].transform;
        }
    }


    private void PlaceStudents()
    {
        if (studentPrefabs == null || studentPrefabs.Length == 0) return;

        foreach (var kvp in seatToTable)
        {
            Vector3 seatPos = kvp.Key;
            GameObject table = kvp.Value;

            GameObject matchingStudent = GetMatchingStudentPrefab(table.name);
            if (matchingStudent == null) continue;

            GameObject student = Instantiate(matchingStudent, seatPos + Vector3.up * 0.5f, Quaternion.identity);

            NeedingClassmate needing = student.GetComponent<NeedingClassmate>();
            if (needing != null)
                needing.requiredObjectName = possibleItemNames[Random.Range(0, possibleItemNames.Length)];

            spawnedStudents.Add(student);
        }
    }

    private GameObject GetMatchingStudentPrefab(string tableName)
    {

        foreach (var prefab in studentPrefabs)
        {
            if (tableName.Contains(prefab.name.Replace("Student", "").Replace("Prefab", "")))
                return prefab;
        }
        return studentPrefabs[Random.Range(0, studentPrefabs.Length)];
    }

    private void ResetPlayer()
    {
        if (playerSpawnPoint == null) { Debug.LogError("No spawn point!"); return; }

    if (playerObject == null)
        playerObject = Instantiate(playerPrefab, playerSpawnPoint.position, playerSpawnPoint.rotation);

    playerObject.transform.SetPositionAndRotation(
        playerSpawnPoint.position, playerSpawnPoint.rotation);

        playerObject.transform.SetPositionAndRotation(
            playerSpawnPoint.position, playerSpawnPoint.rotation);

        PlayerController pc = playerObject.GetComponent<PlayerController>();
        if (pc?.heldObject != null)
        {
            Destroy(pc.heldObject.gameObject);
            pc.heldObject = null;
        }

        Rigidbody rb = playerObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity  = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        
    }

    private void OnDrawGizmos()
    {
        if (Room != null)
        {
            roomCenter = Room.transform.position;
            roomWidth  = Room.transform.localScale.x;
            roomDepth  = Room.transform.localScale.z;
            floorY     = Room.transform.position.y;
        }

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(roomCenter, new Vector3(roomWidth, 1f, roomDepth));
       
        float totalWidth = (columns - 1) * seatSpacingX;
        float totalDepth = (rows - 1) * seatSpacingZ;
        Vector3 start = new Vector3(
            roomCenter.x - totalWidth / 2f,
            floorY,
            roomCenter.z - totalDepth / 2f
        );

        Gizmos.color = Color.red;
        for (int row = 0; row < rows; row++)
            for (int col = 0; col < columns; col++)
                Gizmos.DrawSphere(start + new Vector3(col * seatSpacingX, 0f, row * seatSpacingZ), 0.2f);
    }
    private void CleanupPreviousObjects()
    {
        foreach (var o in spawnedStudents) if (o != null) Destroy(o);
        foreach (var o in spawnedTables) if (o != null) Destroy(o);
        foreach (var o in spawnedCollectibles) if (o != null) Destroy(o);
        foreach (var o in spawnedPatrolPoints) if (o != null) Destroy(o);
        if (spawnedProfessor != null) Destroy(spawnedProfessor);

        spawnedStudents.Clear();
        spawnedTables.Clear();
        spawnedCollectibles.Clear();
        spawnedPatrolPoints.Clear();
    }


    private bool IsNavMeshReady()
    {
        NavMeshHit hit;
        return NavMesh.SamplePosition(roomCenter, out hit, 10f, NavMesh.AllAreas);
    }



    private List<T> Shuffle<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rand = Random.Range(i, list.Count);
            (list[i], list[rand]) = (list[rand], list[i]);
        }
        return list;
    }


}