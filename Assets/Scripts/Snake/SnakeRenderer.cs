using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

namespace Snake
{
    public class SnakeRenderer : MonoBehaviour
    {
        [SerializeField] private GameObject cellPrefab;
        [SerializeField] private float cellSpacing = 1;
        [SerializeField] private SnakeController snakeController;
        
        private readonly List<Transform> cells = new();
        private Spline spline;
        
        private void Awake()
        {
            spline = snakeController.Spline;
        }

        private void Start()
        {
            int numCells = (int)(snakeController.length / cellSpacing);

            for (int i = 0; i < numCells; i++)
            {
                cells.Add(Instantiate(cellPrefab).transform);
            }
        }


        private void Update()
        {
            int numCells = (int)(snakeController.length / cellSpacing);
            if (numCells <= cells.Count) return;
            
            for (int i = cells.Count - 1; i < numCells; i++)
            {
                cells.Add(Instantiate(cellPrefab).transform);
            }
        }

        private void LateUpdate()
        {
            float splineLength = spline.GetLength();

            for (int i = 0; i < cells.Count; i++)
            {
                float distance = i * cellSpacing;
                float t = Mathf.Clamp01(distance / splineLength);
                float3 position = spline.EvaluatePosition(t);

                cells[i].position = position;
            }
        }
    }
}