using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using wildlogicgames;

namespace RebelHeartEclipse
{

	public class ArrowBehaviour : MonoBehaviour
    {

        private BattleGroundGridGenerator _cachedGridGenerator;
        private SpriteRenderer _spriteRenderer;
        private bool _process;

        private Vector3 _targetPos;
        private Vector3 _startPos;
        private Vector3 _lastPos;
        private float _travelTime = 2.0f; 
        private float _elapsedTime;
        private float _arcHeight = 2.5f;
        private bool _journiedHalfwayFlag;


        //private void Awake() => Setup();
        public void Plugin(ref BattleGroundGridGenerator gridGenerator)
        {
            _cachedGridGenerator = gridGenerator;
            _process = false;
            if (_spriteRenderer == null) _spriteRenderer = this.gameObject.GetComponent<SpriteRenderer>();
            _journiedHalfwayFlag = false;
        }
        private void OnDisable()
        {
            _process = false;
            _journiedHalfwayFlag = false;

        }
        public void Setup()
        {
            _process = true;

            int targX = EventManager.GetGridCellClicked_X();
            int targY = EventManager.GetGridCellClicked_Y();

            int curX = EventManager.GetCurrentPlayerCellX();
            int curY = EventManager.GetCurrentPlayerCellY();

            _targetPos = _cachedGridGenerator._baseGridCellObjCached[targX, targY].GetCellPosition();
            _startPos = _cachedGridGenerator._baseGridCellObjCached[curX, curY].GetCellPosition();

            _lastPos = _startPos;
            transform.position = _startPos;

            EventManager.SetPlayerProjectileAttackStatus(false);

            transform.LookAt(transform.position + Camera.main.transform.rotation * Vector3.forward, Camera.main.transform.rotation * Vector3.up);
        }
        private void Update()
        {
            if (!_process) return;

            //*Omitted.


        }


    }


}

