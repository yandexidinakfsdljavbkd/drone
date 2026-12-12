using UnityEngine;
using UnityEngine.InputSystem;

namespace SimulationCourse
{
    [RequireComponent(typeof(DroneAutoLevel))]
    public sealed class DroneHud : MonoBehaviour
    {
        [SerializeField] private GateCourse course;

        private DroneAutoLevel _autoLevel;
        private int _hits;

        private void Awake()
        {
            _autoLevel = GetComponent<DroneAutoLevel>();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.tKey.wasPressedThisFrame)
                _autoLevel.enabled = !_autoLevel.enabled;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.collider.GetComponentInParent<Gate>() != null) _hits++;
        }

        private void OnGUI()
        {
            GUI.skin.label.fontSize = 22;
            string text = $"Рамки: {course.Passed}/{course.Total}\n"
                + $"Время: {course.Elapsed:F1} с\n"
                + $"Касания рамок: {_hits}\n"
                + $"Стабилизатор [T]: {(_autoLevel.enabled ? "вкл" : "выкл")}";
            if (course.Finished) text += _hits == 0 ? "\nЧистый пролёт!" : "\nФиниш, но с касаниями";
            GUI.Label(new Rect(16f, 16f, 500f, 200f), text);
        }
    }
}
