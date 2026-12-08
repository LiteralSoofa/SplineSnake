using System;
using Snake;
using UnityEngine;
using UnityEngine.Splines;

namespace Camera
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private SnakeController snakeController;
        [SerializeField] private float speed = 1.5f;
        [SerializeField] private float distance = 5;
        
        private void Update()
        {
            Vector2 headPos = (Vector3)snakeController.Spline[0].Position;
            
            float t = 1f - Mathf.Exp(-speed * Time.deltaTime);
            Vector3 newPos = Vector2.Lerp(transform.position, headPos + snakeController.Direction * distance, t);
            
            newPos.z = -10;
            transform.position = newPos;
        }
    }
}