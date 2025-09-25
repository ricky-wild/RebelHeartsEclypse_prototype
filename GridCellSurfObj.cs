using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using wildlogicgames;


namespace RebelHeartEclipse
{

	public class GridCellSurfObj : MonoBehaviour
    {
		[Header("Surface Obj Materials")]
		[Tooltip("[0] is original material, [1] is cellSelectedMat, [2] is moveMat")]
		public Material[] _materials;

		[Header("Surface Obj Meshrenderers")]
		[Tooltip("All the child meshrenderers need adding to this.")]
		public Renderer[] _renderers;


		private Transform _transform;


		private void Awake() => Setup();
		private void Start()
		{

		}
		private void Setup()
		{
			_transform = this.gameObject.transform;
		}
		void LateUpdate()
		{
			_transform.LookAt(_transform.position + Camera.main.transform.rotation * Vector3.forward, Camera.main.transform.rotation * Vector3.up);
		}

		public void ApplySelectedMat()
        {
			for (int i = 0; i < _renderers.Length; i++)
				_renderers[i].sharedMaterial = _materials[1];
		}
		public void ApplyMoveableMat()
		{
			for (int i = 0; i < _renderers.Length; i++)
				_renderers[i].sharedMaterial = _materials[2];
		}
		public void ApplyAttackableMat()
		{
			for (int i = 0; i < _renderers.Length; i++)
				_renderers[i].sharedMaterial = _materials[3];
		}
		public void ApplyRiverMat()
		{
			for (int i = 0; i < _renderers.Length; i++)
				_renderers[i].sharedMaterial = _materials[4];
		}
		public void ApplyOriginalMat()
		{
			for (int i = 0; i < _renderers.Length; i++)
				_renderers[i].sharedMaterial = _materials[0];
		}
		public void RevertBackToInitMat() => ApplyOriginalMat();

	}
}
