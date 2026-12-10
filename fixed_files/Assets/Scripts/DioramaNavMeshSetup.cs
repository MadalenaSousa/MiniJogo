using System;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(NavMeshSurface))]
public class DioramaNavMeshSetup : MonoBehaviour
{
    private const float WaterSurfaceMargin = 0.05f;
    private const float WaterDepthMargin = 1.5f;
    private const float WaterLengthMargin = 2f;

    [SerializeField] private NavMeshSurface navMeshSurface;
    [SerializeField] private Transform dioramaRoot;
    [SerializeField] private bool rebuildOnPlay = true;

    private void Reset()
    {
        navMeshSurface = GetComponent<NavMeshSurface>();
    }

    private void Awake()
    {
        if (navMeshSurface == null)
        {
            navMeshSurface = GetComponent<NavMeshSurface>();
        }

        if (!Application.isPlaying)
        {
            return;
        }

        ConfigureDiorama();
        Physics.SyncTransforms();

        if (navMeshSurface != null && (rebuildOnPlay || navMeshSurface.navMeshData == null))
        {
            navMeshSurface.BuildNavMesh();
            RebindAgentsToNavMesh();
        }
    }

    private void OnEnable()
    {
        if (Application.isPlaying)
        {
            return;
        }

#if UNITY_EDITOR
        EditorApplication.delayCall -= ConfigureInEditor;
        EditorApplication.delayCall += ConfigureInEditor;
#endif
    }

#if UNITY_EDITOR
    private void OnDisable()
    {
        EditorApplication.delayCall -= ConfigureInEditor;
    }

    private void ConfigureInEditor()
    {
        if (this == null || Application.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            return;
        }

        if (!gameObject.scene.IsValid() || !gameObject.scene.isLoaded)
        {
            return;
        }

        if (navMeshSurface == null)
        {
            navMeshSurface = GetComponent<NavMeshSurface>();
        }

        ConfigureDiorama();
    }
#endif

    [ContextMenu("Configure Diorama For NavMesh")]
    public void ConfigureDiorama()
    {
        if (navMeshSurface == null)
        {
            navMeshSurface = GetComponent<NavMeshSurface>();
        }

        if (dioramaRoot == null)
        {
            GameObject dioramaObj = GameObject.Find("diorama");
            if (dioramaObj != null)
            {
                dioramaRoot = dioramaObj.transform;
                MarkDirty(this);
            }
        }

        if (dioramaRoot == null)
        {
            return;
        }

        int notWalkableArea = NavMesh.GetAreaFromName("Not Walkable");
        if (notWalkableArea < 0)
        {
            notWalkableArea = 1;
        }

        int waterLayer = LayerMask.NameToLayer("Water");
        GameObject waterObject = null;

        Transform[] children = dioramaRoot.GetComponentsInChildren<Transform>(true);
        for (int i = 0; i < children.Length; i++)
        {
            Transform child = children[i];
            if (child == dioramaRoot)
            {
                continue;
            }

            string objName = child.name;

            if (objName.Equals("Water", StringComparison.OrdinalIgnoreCase))
            {
                waterObject = child.gameObject;
                EnsureMeshCollider(waterObject);

                if (waterLayer >= 0 && waterObject.layer != waterLayer)
                {
                    waterObject.layer = waterLayer;
                    MarkDirty(waterObject);
                }

                ConfigureModifier(waterObject, notWalkableArea, ignoreFromBuild: false);
            }
            else if (objName.Equals("Floor", StringComparison.OrdinalIgnoreCase)
                || objName.StartsWith("Rock", StringComparison.OrdinalIgnoreCase)
                || objName.StartsWith("CrossoverRock", StringComparison.OrdinalIgnoreCase))
            {
                EnsureMeshCollider(child.gameObject);
            }
            else if (objName.Equals("Outer", StringComparison.OrdinalIgnoreCase))
            {
                EnsureMeshCollider(child.gameObject);
                ConfigureModifier(child.gameObject, notWalkableArea, ignoreFromBuild: false);
            }
        }

        if (waterObject != null)
        {
            ConfigureWaterVolume(waterObject, notWalkableArea);
        }
    }

    private static void EnsureMeshCollider(GameObject target)
    {
        MeshFilter meshFilter = target.GetComponent<MeshFilter>();
        if (meshFilter == null || meshFilter.sharedMesh == null)
        {
            return;
        }

        MeshCollider meshCollider = target.GetComponent<MeshCollider>();
        bool changed = false;

        if (meshCollider == null)
        {
            meshCollider = target.AddComponent<MeshCollider>();
            changed = true;
        }

        if (meshCollider.sharedMesh == null)
        {
            meshCollider.sharedMesh = meshFilter.sharedMesh;
            changed = true;
        }

        if (changed)
        {
            MarkDirty(meshCollider);
        }
    }

    private static void ConfigureModifier(GameObject target, int area, bool ignoreFromBuild)
    {
        NavMeshModifier modifier = target.GetComponent<NavMeshModifier>();
        bool changed = false;

        if (modifier == null)
        {
            modifier = target.AddComponent<NavMeshModifier>();
            changed = true;
        }

        if (!modifier.overrideArea)
        {
            modifier.overrideArea = true;
            changed = true;
        }

        if (modifier.area != area)
        {
            modifier.area = area;
            changed = true;
        }

        if (modifier.ignoreFromBuild != ignoreFromBuild)
        {
            modifier.ignoreFromBuild = ignoreFromBuild;
            changed = true;
        }

        if (modifier.applyToChildren)
        {
            modifier.applyToChildren = false;
            changed = true;
        }

        if (changed)
        {
            MarkDirty(modifier);
        }
    }

    private void ConfigureWaterVolume(GameObject waterObject, int notWalkableArea)
    {
        Renderer waterRenderer = waterObject.GetComponent<Renderer>();
        if (waterRenderer == null || waterRenderer.bounds.size == Vector3.zero)
        {
            return;
        }

        Bounds waterBounds = waterRenderer.bounds;
        Vector3 worldMin = new Vector3(
            waterBounds.min.x,
            waterBounds.min.y - WaterDepthMargin,
            waterBounds.min.z - WaterLengthMargin);
        Vector3 worldMax = new Vector3(
            waterBounds.max.x,
            waterBounds.max.y + WaterSurfaceMargin,
            waterBounds.max.z + WaterLengthMargin);

        Vector3 worldCenter = (worldMin + worldMax) * 0.5f;
        Vector3 worldSize = worldMax - worldMin;

        Vector3 lossyScale = transform.lossyScale;
        Vector3 localCenter = transform.InverseTransformPoint(worldCenter);
        Vector3 localSize = new Vector3(
            Mathf.Abs(lossyScale.x) > 1e-5f ? worldSize.x / Mathf.Abs(lossyScale.x) : worldSize.x,
            Mathf.Abs(lossyScale.y) > 1e-5f ? worldSize.y / Mathf.Abs(lossyScale.y) : worldSize.y,
            Mathf.Abs(lossyScale.z) > 1e-5f ? worldSize.z / Mathf.Abs(lossyScale.z) : worldSize.z);

        NavMeshModifierVolume volume = GetComponent<NavMeshModifierVolume>();
        bool changed = false;

        if (volume == null)
        {
            volume = gameObject.AddComponent<NavMeshModifierVolume>();
            changed = true;
        }

        if (volume.area != notWalkableArea)
        {
            volume.area = notWalkableArea;
            changed = true;
        }

        if ((volume.center - localCenter).sqrMagnitude > 1e-6f)
        {
            volume.center = localCenter;
            changed = true;
        }

        if ((volume.size - localSize).sqrMagnitude > 1e-6f)
        {
            volume.size = localSize;
            changed = true;
        }

        if (changed)
        {
            MarkDirty(volume);
        }
    }

    private static void RebindAgentsToNavMesh()
    {
        NavMeshAgent[] agents = FindObjectsByType<NavMeshAgent>(FindObjectsSortMode.None);
        for (int i = 0; i < agents.Length; i++)
        {
            NavMeshAgent agent = agents[i];
            if (agent == null || !agent.enabled || !agent.gameObject.activeInHierarchy)
            {
                continue;
            }

            if (!agent.isOnNavMesh)
            {
                if (NavMesh.SamplePosition(agent.transform.position, out NavMeshHit hit, 5f, NavMesh.AllAreas))
                {
                    agent.transform.position = hit.position + Vector3.up * agent.baseOffset;
                }

                agent.enabled = false;
                agent.enabled = true;
            }
        }
    }

    private static void MarkDirty(UnityEngine.Object target)
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            PrefabUtility.RecordPrefabInstancePropertyModifications(target);
            EditorUtility.SetDirty(target);
        }
#endif
    }
}
