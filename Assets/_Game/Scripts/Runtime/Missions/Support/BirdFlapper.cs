using UnityEngine;

namespace UnityLearn.Missions.Support
{
    /// <summary>
    /// Boru odaklı görevlerde kuşa hazır kanat: Space ile zıplar, y sınırlanır.
    /// Oyuncunun dersi borular olsa da oyun oynanabilir kalır.
    /// </summary>
    public class BirdFlapper : MonoBehaviour
    {
        private Rigidbody _rb;

        private void Start()
        {
            _rb = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            if (_rb == null || _rb.isKinematic) return;

            if (Input.GetKeyDown(KeyCode.Space))
                _rb.linearVelocity = Vector3.up * 7f;

            var y = Mathf.Clamp(transform.position.y, -4.5f, 5.5f);
            transform.position = new Vector3(transform.position.x, y, transform.position.z);
        }
    }
}
