using AllIn1SpriteShader;
using UnityEngine;
using wildlogicgames;



namespace RebelHeartEclipse
{


	public class Indicator : MonoBehaviour
    {
        private Transform _transform;
        private SpriteRenderer _spriteRenderer;
        private float _rotationSpeed = 90f;

        private void Awake() => Setup();
        private void Setup()
        {
            _transform = this.transform;
            _spriteRenderer = this.gameObject.GetComponent<SpriteRenderer>();


        }

        private void Update()
        {
            _transform.Rotate(Vector3.forward * _rotationSpeed * Time.deltaTime);
        }
    }
}
