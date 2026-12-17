using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(ParticleSystem))]
    public sealed class PlayerRunDust : MonoBehaviour
    {
        PlayerController _player;
        ParticleSystem _particles;
        Vector3 _rightOffset;
        Quaternion _rightRotation;

        void Awake()
        {
            _player = GetComponentInParent<PlayerController>();
            _particles = GetComponent<ParticleSystem>();
            _rightOffset = transform.localPosition;
            _rightOffset.x = -Mathf.Abs(_rightOffset.x);
            _rightRotation = transform.localRotation;

            var main = _particles.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
        }

        void LateUpdate()
        {
            float speedX = _player != null ? _player.Velocity.x : 0f;
            bool running = _player != null && _player.ControlEnabled &&
                _player.State == PlayerState.Grounded &&
                Mathf.Abs(speedX) > CharacterAnimatorDriver.RunThreshold;
            if (!running)
            {
                if (_particles.isEmitting)
                    _particles.Stop(false, ParticleSystemStopBehavior.StopEmitting);
                return;
            }

            var offset = _rightOffset;
            if (speedX < 0f) offset.x = -offset.x;
            transform.localPosition = offset;
            transform.localRotation = speedX < 0f
                ? Quaternion.Euler(0f, 180f, 0f) * _rightRotation
                : _rightRotation;
            if (!_particles.isEmitting) _particles.Play(false);
        }

        void OnDisable()
        {
            _particles.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
