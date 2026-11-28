using UnityEngine;
using NAAD.World;

namespace NAAD.Environment.Crowd
{
    /// <summary>
    /// Simple crowd NPC controller for background presence.
    /// Provides ambient crowd visuals without full AI simulation.
    /// </summary>
    public sealed class CrowdNPCController : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private float _moveSpeed = 1.5f;
        [SerializeField] private float _idleTime = 3f;
        [SerializeField] private float _moveTime = 5f;
        [SerializeField] private float _wanderRadius = 10f;

        [Header("Animation")]
        [SerializeField] private Animator _animator;
        [SerializeField] private string _walkAnimation = "Walk";
        [SerializeField] private string _idleAnimation = "Idle";

        private Vector3 _startPosition;
        private Vector3 _targetPosition;
        private float _timer;
        private bool _isMoving;
        private bool _isIdle;

        private void Awake()
        {
            _startPosition = transform.position;
            _targetPosition = _startPosition;
            _timer = Random.Range(0f, _idleTime);
            _isIdle = true;

            if (_animator == null)
            {
                _animator = GetComponent<Animator>();
            }
        }

        private void Update()
        {
            _timer += Time.deltaTime;

            if (_isIdle && _timer >= _idleTime)
            {
                // Start moving
                _isIdle = false;
                _isMoving = true;
                _timer = 0f;
                GenerateRandomTarget();
                PlayAnimation(_walkAnimation);
            }
            else if (_isMoving)
            {
                // Move towards target
                Vector3 direction = (_targetPosition - transform.position).normalized;
                transform.position += direction * _moveSpeed * Time.deltaTime;

                // Rotate towards movement direction
                if (direction != Vector3.zero)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(direction);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
                }

                // Check if reached target
                if (Vector3.Distance(transform.position, _targetPosition) < 0.5f)
                {
                    _isMoving = false;
                    _isIdle = true;
                    _timer = 0f;
                    PlayAnimation(_idleAnimation);
                }
            }

            // Force idle after move time
            if (_isMoving && _timer >= _moveTime)
            {
                _isMoving = false;
                _isIdle = true;
                _timer = 0f;
                PlayAnimation(_idleAnimation);
            }
        }

        private void GenerateRandomTarget()
        {
            Vector2 randomOffset = Random.insideUnitCircle * _wanderRadius;
            _targetPosition = _startPosition + new Vector3(randomOffset.x, 0f, randomOffset.y);
        }

        private void PlayAnimation(string animationName)
        {
            if (_animator != null && !string.IsNullOrEmpty(animationName))
            {
                _animator.Play(animationName);
            }
        }

        /// <summary>
        /// Set the crowd NPC to a specific position (for scene placement).
        /// </summary>
        public void SetPosition(Vector3 position)
        {
            transform.position = position;
            _startPosition = position;
            _targetPosition = position;
        }

        /// <summary>
        /// Get the current state of the crowd NPC.
        /// </summary>
        public string GetState()
        {
            if (_isIdle) return "Idle";
            if (_isMoving) return "Moving";
            return "Unknown";
        }
    }

    /// <summary>
    /// Manages crowd NPC spawning and presence based on location and time.
    /// </summary>
    public sealed class CrowdPresenceManager : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private GameObject _crowdNPCPrefab;
        [SerializeField] private int _maxCrowdCount = 20;
        [SerializeField] private float _spawnRadius = 30f;

        [Header("Spawn Points")]
        [SerializeField] private Transform[] _spawnPoints;

        private CrowdNPCController[] _activeCrowd;
        private int _currentCrowdCount;

        private void Start()
        {
            if (_crowdNPCPrefab == null)
            {
                Debug.LogWarning("[CrowdPresenceManager] No crowd NPC prefab assigned");
                return;
            }

            _activeCrowd = new CrowdNPCController[_maxCrowdCount];
            SpawnInitialCrowd();
        }

        private void SpawnInitialCrowd()
        {
            int spawnCount = Mathf.Min(_maxCrowdCount, _spawnPoints != null ? _spawnPoints.Length : _maxCrowdCount);
            
            for (int i = 0; i < spawnCount; i++)
            {
                SpawnCrowdNPC(i);
            }
            
            _currentCrowdCount = spawnCount;
            Debug.Log($"[CrowdPresenceManager] Spawned {_currentCrowdCount} crowd NPCs");
        }

        private void SpawnCrowdNPC(int index)
        {
            Vector3 spawnPosition;
            
            if (_spawnPoints != null && _spawnPoints.Length > 0)
            {
                Transform spawnPoint = _spawnPoints[index % _spawnPoints.Length];
                spawnPosition = spawnPoint.position + Random.insideUnitSphere * _spawnRadius;
                spawnPosition.y = spawnPoint.position.y;
            }
            else
            {
                spawnPosition = transform.position + Random.insideUnitSphere * _spawnRadius;
                spawnPosition.y = transform.position.y;
            }

            GameObject crowdObj = Instantiate(_crowdNPCPrefab, spawnPosition, Quaternion.identity);
            CrowdNPCController controller = crowdObj.GetComponent<CrowdNPCController>();
            
            if (controller != null)
            {
                controller.SetPosition(spawnPosition);
                _activeCrowd[index] = controller;
            }
        }

        /// <summary>
        /// Adjust crowd density based on location and time of day.
        /// </summary>
        public void AdjustCrowdDensity(string locationType, string period)
        {
            int targetCount = GetTargetCrowdCount(locationType, period);
            
            if (targetCount > _currentCrowdCount)
            {
                // Spawn more crowd
                for (int i = _currentCrowdCount; i < targetCount && i < _maxCrowdCount; i++)
                {
                    SpawnCrowdNPC(i);
                }
                _currentCrowdCount = Mathf.Min(targetCount, _maxCrowdCount);
            }
            else if (targetCount < _currentCrowdCount)
            {
                // Despawn excess crowd
                for (int i = targetCount; i < _currentCrowdCount; i++)
                {
                    if (_activeCrowd[i] != null)
                    {
                        Destroy(_activeCrowd[i].gameObject);
                        _activeCrowd[i] = null;
                    }
                }
                _currentCrowdCount = targetCount;
            }

            Debug.Log($"[CrowdPresenceManager] Adjusted crowd density to {targetCount} for {locationType} at {period}");
        }

        private int GetTargetCrowdCount(string locationType, string period)
        {
            // Base crowd count by location type
            int baseCount = locationType switch
            {
                "nightclub" => 30,
                "beach" => 25,
                "suya_spot" => 15,
                "street" => 10,
                "apartment" => 3,
                _ => 10
            };

            // Adjust by time of day
            float timeMultiplier = period switch
            {
                "DAY" => 0.3f,
                "TRANSITION" => 0.6f,
                "NIGHT" => 1.0f,
                "LATE_NIGHT" => 0.8f,
                "AFTER_HOURS" => 0.5f,
                _ => 0.5f
            };

            return Mathf.RoundToInt(baseCount * timeMultiplier);
        }

        /// <summary>
        /// Get current crowd count.
        /// </summary>
        public int GetCurrentCrowdCount()
        {
            return _currentCrowdCount;
        }
    }
}
