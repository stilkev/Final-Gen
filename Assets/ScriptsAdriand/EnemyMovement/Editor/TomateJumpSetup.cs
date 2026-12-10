using Unity.AI.Navigation;
using Unity.AI.Navigation.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

// Herramienta del editor para que el tomate pueda saltar a sillas y mesones.
// Paso 1: crea el agente "Tomate" y hace el bake de su NavMesh.
// Paso 2: crea los NavMesh Links alrededor de los objetos seleccionados.
public static class TomateJumpSetup
{
    const string AgentName = "Tomate";
    const string PrefabFolder = "Assets/ScriptsAdriand/PrefabsEnemys";
    const string LinksRootName = "SaltosTomate";

    // Medidas del agente del tomate: pequeño para que quepa encima de las sillas.
    const float AgentRadius = 0.25f;
    const float AgentHeight = 1f;
    const float AgentClimb = 0.3f;
    const float AgentSlope = 45f;

    // Cuánto se separan los puntos del link del borde del objeto.
    const float InsideOffset = 0.35f;
    const float OutsideOffset = 0.6f;

    // Altura máxima que puede saltar el tomate (el mesón mide ~9; así no sube a los muebles altos).
    const float MaxJumpHeight = 9.5f;

    [MenuItem("Herramientas/Tomate/1. Preparar NavMesh del tomate")]
    static void PrepareNavMesh()
    {
        int agentTypeID = GetOrCreateAgentType();
        int prefabs = AssignAgentToPrefabs(agentTypeID);

        // Buscamos la NavMeshSurface que ya hay en la escena para copiar su configuración.
        NavMeshSurface[] surfaces = Object.FindObjectsByType<NavMeshSurface>(FindObjectsSortMode.None);
        NavMeshSurface baseSurface = null;
        NavMeshSurface tomatoSurface = null;
        foreach (NavMeshSurface s in surfaces)
        {
            if (s.agentTypeID == agentTypeID) tomatoSurface = s;
            else if (baseSurface == null) baseSurface = s;
        }

        if (tomatoSurface == null)
        {
            if (baseSurface == null)
            {
                EditorUtility.DisplayDialog("Tomate", "No encontré ninguna NavMeshSurface en la escena abierta.", "OK");
                return;
            }

            // Añadimos una segunda superficie solo para el tomate, igual que la original.
            tomatoSurface = Undo.AddComponent<NavMeshSurface>(baseSurface.gameObject);
            tomatoSurface.agentTypeID = agentTypeID;
            tomatoSurface.collectObjects = baseSurface.collectObjects;
            tomatoSurface.layerMask = baseSurface.layerMask;
            tomatoSurface.useGeometry = baseSurface.useGeometry;
            tomatoSurface.defaultArea = baseSurface.defaultArea;
        }

        NavMeshAssetManager.instance.StartBakingSurfaces(new Object[] { tomatoSurface });
        EditorSceneManager.MarkSceneDirty(tomatoSurface.gameObject.scene);

        Debug.Log($"Tomate: agente '{AgentName}' listo ({prefabs} prefabs actualizados) y bake lanzado en '{tomatoSurface.name}'.");
    }

    [MenuItem("Herramientas/Tomate/2. Crear saltos en lo seleccionado")]
    static void CreateLinks()
    {
        int agentTypeID = FindAgentType();
        if (agentTypeID == -1)
        {
            EditorUtility.DisplayDialog("Tomate", "Primero usa '1. Preparar NavMesh del tomate'.", "OK");
            return;
        }

        GameObject[] selected = Selection.gameObjects;
        if (selected.Length == 0)
        {
            EditorUtility.DisplayDialog("Tomate", "Selecciona en la Hierarchy las sillas y el mesón.", "OK");
            return;
        }

        GameObject root = GameObject.Find(LinksRootName);
        if (root == null)
        {
            root = new GameObject(LinksRootName);
            Undo.RegisterCreatedObjectUndo(root, "Saltos tomate");
        }

        int created = 0;
        foreach (GameObject target in selected)
        {
            if (!TryGetBounds(target, selected, out Bounds b)) continue;

            // Si ya tenía saltos los borramos para no duplicarlos.
            RemoveOldLinks(root, target);

            // Un link por cada lado del objeto.
            created += CreateSideLink(root, target, b, Vector3.right, agentTypeID);
            created += CreateSideLink(root, target, b, Vector3.left, agentTypeID);
            created += CreateSideLink(root, target, b, Vector3.forward, agentTypeID);
            created += CreateSideLink(root, target, b, Vector3.back, agentTypeID);
        }

        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log($"Tomate: {created} saltos creados dentro de '{LinksRootName}'.");
    }

    // Crea un link desde el suelo, fuera del objeto, hasta su parte de arriba.
    static int CreateSideLink(GameObject root, GameObject target, Bounds b, Vector3 dir, int agentTypeID)
    {
        bool alongX = dir.x != 0f;
        float halfSize = alongX ? b.extents.x : b.extents.z;
        float sideLength = alongX ? b.size.z : b.size.x;

        Vector3 center = new Vector3(b.center.x, 0f, b.center.z);
        Vector3 top = center + dir * (halfSize - InsideOffset);
        Vector3 floor = center + dir * (halfSize + OutsideOffset);

        NavMeshQueryFilter filter = new NavMeshQueryFilter { agentTypeID = agentTypeID, areaMask = NavMesh.AllAreas };

        // Buscamos el suelo junto al objeto en la NavMesh del tomate (por eso el bake va primero).
        if (!NavMesh.SamplePosition(new Vector3(floor.x, b.min.y, floor.z), out NavMeshHit floorHit, 1f, filter)) return 0;
        Vector3 floorPoint = floorHit.position;

        // Si ese suelo no conecta con donde está el jugador (p. ej. detrás de una pared), no sirve.
        if (!ReachesPlayer(floorPoint, filter)) return 0;

        // Bajamos desde la altura máxima hasta encontrar la superficie de arriba (asiento, mesón...).
        // Empezamos por arriba para no quedarnos con las repisas de dentro de los muebles.
        Vector3 topPoint = Vector3.zero;
        bool foundTop = false;
        for (float h = MaxJumpHeight; h >= AgentClimb && !foundTop; h -= 0.2f)
        {
            Vector3 probe = new Vector3(top.x, floorPoint.y + h, top.z);
            if (!NavMesh.SamplePosition(probe, out NavMeshHit hit, 0.25f, filter)) continue;
            if (hit.position.y - floorPoint.y < AgentClimb) continue;
            topPoint = hit.position;
            foundTop = true;
        }
        if (!foundTop) return 0;

        // Si casi no hay diferencia de altura no hace falta saltar; si es muy alto, no llega.
        float height = topPoint.y - floorPoint.y;
        if (height < AgentClimb || height > MaxJumpHeight) return 0;

        GameObject go = new GameObject($"Salto {target.name} {DirName(dir)}");
        Undo.RegisterCreatedObjectUndo(go, "Saltos tomate");
        go.transform.SetParent(root.transform, false);

        NavMeshLink link = go.AddComponent<NavMeshLink>();
        link.agentTypeID = agentTypeID;
        link.startPoint = floorPoint;
        link.endPoint = topPoint;
        link.width = Mathf.Max(sideLength - InsideOffset * 2f, 0.3f);
        link.bidirectional = true;
        Debug.Log($"Tomate: salto en {target.name} {DirName(dir)}, altura {height:F2}");
        return 1;
    }

    static bool ReachesPlayer(Vector3 from, NavMeshQueryFilter filter)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return true;
        if (!NavMesh.SamplePosition(player.transform.position, out NavMeshHit hit, 3f, filter)) return true;

        NavMeshPath path = new NavMeshPath();
        return NavMesh.CalculatePath(from, hit.position, filter, path) && path.status == NavMeshPathStatus.PathComplete;
    }

    static void RemoveOldLinks(GameObject root, GameObject target)
    {
        Vector3[] dirs = { Vector3.right, Vector3.left, Vector3.forward, Vector3.back };
        for (int i = root.transform.childCount - 1; i >= 0; i--)
        {
            Transform child = root.transform.GetChild(i);
            foreach (Vector3 dir in dirs)
            {
                if (child.name != $"Salto {target.name} {DirName(dir)}") continue;
                Undo.DestroyObjectImmediate(child.gameObject);
                break;
            }
        }
    }

    // Tamaño del objeto según sus colliders (o sus renderers si no tiene).
    // No contamos los hijos que también están seleccionados: en el Map 2.0 las sillas
    // son hijas de la mesa y, si las sumamos, los saltos de la mesa caen en el hueco entre ellas.
    static bool TryGetBounds(GameObject target, GameObject[] selected, out Bounds bounds)
    {
        bounds = new Bounds();
        bool found = false;
        foreach (Collider c in target.GetComponentsInChildren<Collider>())
        {
            if (c.isTrigger || BelongsToOtherSelected(c.transform, target, selected)) continue;
            if (!found) { bounds = c.bounds; found = true; }
            else bounds.Encapsulate(c.bounds);
        }
        if (found) return true;

        foreach (Renderer r in target.GetComponentsInChildren<Renderer>())
        {
            if (BelongsToOtherSelected(r.transform, target, selected)) continue;
            if (!found) { bounds = r.bounds; found = true; }
            else bounds.Encapsulate(r.bounds);
        }
        if (!found) Debug.LogWarning($"Tomate: '{target.name}' no tiene collider ni renderer, lo salto.");
        return found;
    }

    // Subimos desde la pieza hasta el objeto; si por el camino hay otro seleccionado, es suya.
    static bool BelongsToOtherSelected(Transform piece, GameObject target, GameObject[] selected)
    {
        for (Transform t = piece; t != null && t != target.transform; t = t.parent)
        {
            if (System.Array.IndexOf(selected, t.gameObject) >= 0) return true;
        }
        return false;
    }

    static string DirName(Vector3 dir)
    {
        if (dir == Vector3.right) return "derecha";
        if (dir == Vector3.left) return "izquierda";
        if (dir == Vector3.forward) return "delante";
        return "atras";
    }

    // Buscamos el agente por nombre en los ajustes de Navigation.
    static int FindAgentType()
    {
        SerializedObject so = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/NavMeshAreas.asset")[0]);
        SerializedProperty settings = so.FindProperty("m_Settings");
        SerializedProperty names = so.FindProperty("m_SettingNames");
        for (int i = 0; i < settings.arraySize && i < names.arraySize; i++)
        {
            if (names.GetArrayElementAtIndex(i).stringValue == AgentName)
                return settings.GetArrayElementAtIndex(i).FindPropertyRelative("agentTypeID").intValue;
        }
        return -1;
    }

    // Creamos el agente "Tomate" en Navigation > Agents si todavía no existe.
    static int GetOrCreateAgentType()
    {
        int existing = FindAgentType();
        if (existing != -1) return existing;

        int id = NavMesh.CreateSettings().agentTypeID;

        SerializedObject so = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/NavMeshAreas.asset")[0]);
        so.Update();
        SerializedProperty settings = so.FindProperty("m_Settings");
        SerializedProperty names = so.FindProperty("m_SettingNames");

        for (int i = 0; i < settings.arraySize; i++)
        {
            SerializedProperty s = settings.GetArrayElementAtIndex(i);
            if (s.FindPropertyRelative("agentTypeID").intValue != id) continue;

            s.FindPropertyRelative("agentRadius").floatValue = AgentRadius;
            s.FindPropertyRelative("agentHeight").floatValue = AgentHeight;
            s.FindPropertyRelative("agentClimb").floatValue = AgentClimb;
            s.FindPropertyRelative("agentSlope").floatValue = AgentSlope;

            while (names.arraySize <= i) names.InsertArrayElementAtIndex(names.arraySize);
            names.GetArrayElementAtIndex(i).stringValue = AgentName;
            break;
        }

        so.ApplyModifiedProperties();
        return id;
    }

    // Ponemos el agente "Tomate" en los prefabs que tienen TomateMovement.
    static int AssignAgentToPrefabs(int agentTypeID)
    {
        int count = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { PrefabFolder }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null || prefab.GetComponent<TomateMovement>() == null) continue;

            NavMeshAgent agent = prefab.GetComponent<NavMeshAgent>();
            if (agent == null || agent.agentTypeID == agentTypeID) continue;

            agent.agentTypeID = agentTypeID;
            EditorUtility.SetDirty(prefab);
            count++;
        }
        AssetDatabase.SaveAssets();
        return count;
    }
}
