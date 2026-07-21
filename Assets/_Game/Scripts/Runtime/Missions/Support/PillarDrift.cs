using UnityEngine;

namespace UnityLearn.Missions.Support
{
    /// <summary>
    /// Görev kurulumlarının kullandığı basit sürüklenme: nesneyi sola taşır,
    /// ekran dışına çıkınca yok eder (Flappy görevlerinde hazır engel/kapı için).
    /// </summary>
    public class PillarDrift : MonoBehaviour
    {
        public float Speed = 3f;

        private void Update()
        {
            transform.Translate(Vector3.left * Speed * Time.deltaTime, Space.World);
            if (transform.position.x < -12f) Destroy(gameObject);
        }
    }
}
