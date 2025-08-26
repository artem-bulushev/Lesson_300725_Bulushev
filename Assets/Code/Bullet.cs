using UnityEngine;

namespace Code
{
    [RequireComponent(typeof(Rigidbody))]
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float _damage = 1.0f;
        [SerializeField] private float _force = 3.0f;
        
        private Rigidbody _rigidbody;
        
        public bool IsActive { get; private set; }

        public float Force
        {
            get
            {
                if (_force < 0)
                {
                    return 0;
                }
                return _force;
            }

            set
            {
                if (IsActive == false)
                {
                    _force = 0;
                    return;
                }
                _force = value;
            }
        }

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
        }

        private void OnBecameInvisible()
        {
            if (IsActive == false)
            {
                return;
            }
            
            Destroy(gameObject);
        }

        private void OnCollisionEnter(Collision other)
        {
            Destroy(gameObject);

            if (other.collider.TryGetComponent(out HealthController health))
            {
                if (health.CanTakeDamage(_damage))
                {
                    return;
                }

                if (other.collider.TryGetComponent(out Rigidbody rigidbody) == false)
                {
                    rigidbody = other.collider.gameObject.AddComponent<Rigidbody>();
                }
                
                rigidbody.AddForce(_rigidbody.velocity * Force, ForceMode.Impulse);
            }
        }

        public void Sleep()
        {
            _rigidbody.Sleep();
            gameObject.SetActive(false);
            IsActive = false;
        }

        public void Run(Vector3 path, Vector3 startPosition)
        {
            transform.position = startPosition;
            gameObject.SetActive(true);
            _rigidbody.WakeUp();
            _rigidbody.AddForce(path);
            IsActive = true;
        }
    }
}
