using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Splines;

namespace Snake
{
    public class SnakeController : MonoBehaviour
    {
        private GameInput input;
        
        [SerializeField] private float angularSpeed = 5f;
        [SerializeField] private float speed = 5f;
        [SerializeField] private float knotSpacing = 1f;
        
        [SerializeField] public float length = 10f;
        
        
        public Spline Spline { get; private set; } = new();
        public Vector2 Direction { get; private set; }
        

        private void Awake()
        {
            input = new GameInput();
            input.Snake.Test.started += OnTest;
            
            Spline.Add(new BezierKnot(new float3(0, 0, 0)), TangentMode.AutoSmooth);
            Spline.Add(new BezierKnot(new float3(0, 0, 0)), TangentMode.AutoSmooth);
        }

        private void OnTest(InputAction.CallbackContext obj)
        {
            length += 1;
        }
        

        private void OnEnable()
        {
            input.Snake.Enable();
        }

        private void OnDisable()
        {
            input.Snake.Disable();
        }


        private void Update()
        {
            BezierKnot headKnot = Spline[0];
            Vector2 mouseScreenPos = input.Snake.Move.ReadValue<Vector2>();
            Vector2 mouseWorldPosition = UnityEngine.Camera.main!.ScreenToWorldPoint(mouseScreenPos);

            Direction = Vector2.Lerp(Direction, 
                (mouseWorldPosition - (Vector2)(Vector3)headKnot.Position).normalized,
                angularSpeed * Time.deltaTime).normalized;

            
            float3 headPosition = headKnot.Position + (float3)(Vector3)Direction * (speed * Time.deltaTime);
            headKnot.Position = headPosition;
            Spline[0] = headKnot;

            float distance = Vector3.Distance(headKnot.Position, Spline[1].Position);

            if (distance >= knotSpacing)
            {
                Spline.Insert(0, new BezierKnot(headPosition), TangentMode.AutoSmooth);
            }

            while (Spline.Count > 2 && Spline.GetLength() > length)
            {
                Spline.RemoveAt(Spline.Count - 1);
            }
        }
    }
}