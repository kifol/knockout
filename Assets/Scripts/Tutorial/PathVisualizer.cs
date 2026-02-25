//using UnityEngine;
//using UnityEngine.AI;
//using System.Collections.Generic; // Добавили для списков

//[RequireComponent(typeof(LineRenderer))]
//public class PathVisualizer : MonoBehaviour
//{
//    [Header("Ссылки")]
//    public Transform target;
//    public Transform player;

//    [Header("Настройки")]
//    public float pathHeight = 0.5f; // Чуть выше, чтобы не проваливалась в текстуры
//    public float textureScrollSpeed = 2f;

//    private LineRenderer lineRen;
//    private NavMeshPath path;

//    void Start()
//    {
//        lineRen = GetComponent<LineRenderer>();
//        path = new NavMeshPath();

//        if (player == null)
//        {
//            var p = GameObject.FindGameObjectWithTag("Player");
//            if (p) player = p.transform;
//        }
//    }

//    void Update()
//    {
//        // Анимация текстуры
//        float offset = Time.time * textureScrollSpeed;
//        lineRen.material.mainTextureOffset = new Vector2(-offset, 0);

//        if (target == null || player == null || !target.gameObject.activeInHierarchy)
//        {
//            lineRen.positionCount = 0;
//            return;
//        }

//        // Вычисляем путь
//        NavMesh.CalculatePath(player.position, target.position, NavMesh.AllAreas, path);

//        // Создаем список точек для линии
//        List<Vector3> points = new List<Vector3>();

//        // 1. Добавляем все точки, которые смог найти NavMesh
//        for (int i = 0; i < path.corners.Length; i++)
//        {
//            Vector3 point = path.corners[i];
//            point.y += pathHeight;
//            points.Add(point);
//        }

//        // 2. МАГИЯ ЗДЕСЬ: Если путь неполный (обрыв/траншея)
//        if (path.status == NavMeshPathStatus.PathPartial)
//        {
//            // Мы берем конечную точку цели и тоже добавляем её в линию
//            // Получается прямая линия от края обрыва до цели
//            Vector3 flyingEndPoint = target.position;
//            flyingEndPoint.y += pathHeight;
//            points.Add(flyingEndPoint);
//        }

//        // Применяем точки к LineRenderer
//        lineRen.positionCount = points.Count;
//        lineRen.SetPositions(points.ToArray());
//    }
//}