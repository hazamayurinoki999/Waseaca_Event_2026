using UnityEngine;
using System.Collections.Generic;

namespace EscapeGame.Systems
{
    public class TimeFreezeEngine : MonoBehaviour
    {
        public static TimeFreezeEngine Instance { get; private set; }
        
        [Header("Time Settings")]
        [SerializeField] private bool isTimeStopped = true;
        [SerializeField] private float floatingAmplitude = 0.2f;
        [SerializeField] private float floatingFrequency = 1f;

        [Header("Environment")]
        [SerializeField] private List<Rigidbody2D> floatingObjects = new List<Rigidbody2D>();

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        private void Start()
        {
            // Initialize world state
            if (isTimeStopped)
            {
                StopTime();
            }
        }

        private void Update()
        {
            if (isTimeStopped)
            {
                ApplyFloatingEffect();
            }
        }

        public void StopTime()
        {
            isTimeStopped = true;
            Debug.Log("Time Stopped: Gravity suspended.");
            
            // Find all floating objects if list is empty
            if (floatingObjects.Count == 0)
            {
                var bodies = FindObjectsByType<Rigidbody2D>(FindObjectsSortMode.None);
                foreach(var rb in bodies)
                {
                    if (rb.gameObject.tag == "FloatingObject")
                    {
                        floatingObjects.Add(rb);
                        rb.gravityScale = 0;
                        rb.linearVelocity = Vector2.zero;
                        rb.angularVelocity = 0;
                    }
                }
            }
        }

        public void ResumeTime()
        {
            isTimeStopped = false;
            Debug.Log("Time Resumed.");
            foreach (var rb in floatingObjects)
            {
                rb.gravityScale = 1f;
            }
        }

        private void ApplyFloatingEffect()
        {
            foreach (var rb in floatingObjects)
            {
                if (rb == null) continue;
                // Simple sine wave float
                float yOffset = Mathf.Sin(Time.time * floatingFrequency + rb.GetInstanceID()) * floatingAmplitude * Time.deltaTime;
                rb.transform.position += new Vector3(0, yOffset, 0);
            }
        }

        // Apply specialized gravity force (Inertia Arrow)
        public void ApplyInertiaVector(GameObject target, Vector2 direction, float force)
        {
            var rb = target.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.AddForce(direction * force, ForceMode2D.Impulse);
                Debug.Log($"Applied Inertia to {target.name}: {direction}");
            }
        }
    }
}
