using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using wildlogicgames;

namespace RebelHeartEclipse
{

    public class BloodBehaviour : MonoBehaviour
    {

        private BattleGroundGridGenerator _cachedGridGenerator;
        private Transform _transform;
        private SpriteRenderer _spriteRenderer;
        private Animator _animator;
        private Renderer _renderer;
        private Material _material;
        private bool _process;

        private Vector3 _startPos;
        private int _x;
        private int _y;


        private const float _freq = 0.0044f;
        private float _alpha = 0f;


        //private void Awake() => Setup();
        public void Plugin(ref BattleGroundGridGenerator gridGenerator)
        {
            _cachedGridGenerator = gridGenerator;
            _process = false;
            if (_spriteRenderer == null) _spriteRenderer = this.gameObject.GetComponent<SpriteRenderer>();
            if (_animator == null) _animator = this.gameObject.GetComponent<Animator>();
            if (_renderer == null) _renderer = this.gameObject.GetComponent<Renderer>();
            if (_material == null) _material = _renderer.material; //Use the unique instance for this obj, not shared.

        }
        private void OnEnable()
        {
            _alpha = 1.0f;
            SetMaterialProperties();
            _process = true;
        }
        private void OnDisable()
        {
            _alpha = 0.011f;
            SetMaterialProperties();
            _process = false;
        }
        private void SetMaterialProperties()
        {
            if (_renderer == null) return;
            if (_material == null) return;

            //_Alpha
            _material.SetFloat("_Alpha", _alpha);
        }
        public void Setup()
        {
            _transform = this.transform;
            _process = true;

            _x = EventManager.GetSelectedCharacterCellX();
            _y = EventManager.GetSelectedCharacterCellY();

            _startPos = _cachedGridGenerator._baseGridCellObjCached[_x, _y].GetCellPosition();

            _transform.position = _startPos;


            transform.LookAt(transform.position + Camera.main.transform.rotation * Vector3.forward, Camera.main.transform.rotation * Vector3.up);
        }
        private void Update()
        {
            if (!_process) return;


            if (_alpha > 0.01)
            {
                SetMaterialProperties();
                _alpha -= _freq;
            }
            else
            {
                _process = false;
                this.gameObject.SetActive(false);
            }
            return;

        }


    }


}

