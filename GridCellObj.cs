using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using wildlogicgames;


namespace RebelHeartEclipse
{
	public enum GridCellMatID
	{
		Cell_Default_Grass = 0,
		Cell_Default_Soil = 1,
		Cell_Default_Selected = 2,
		Cell_Default_Moveable = 3,
		Cell_Default_Attackable = 4,
		Cell_Default_River = 5,
	};

	public class GridCellObj : MonoBehaviour
    {
		private CharacterObj _characterObj;
		private UIManager _UIManager;
		private GridCellSurfObj _gridCellSurfObj;

		private int _cellID;
		private int _gridCellPos_X = -1;
		private int _gridCellPos_Y = -1;

		private GridCellMatID _cellObjType, _initCellObjTypeApplied;
		private Material[] _cellMaterials;
		private Renderer _renderer;
		private Transform _transform;
		private Vector3 _assignedGridPosition;

		private GameObject _timerObj;
		private WTimer _timer;
		private const float _waitime = 0.1f;//0.25f;
		private bool _process, _isCharacterOccupied;

		private void Awake() => Setup();
		private void Start()
		{

		}
		private void Setup()
		{
			_transform = this.transform;
			_assignedGridPosition = new Vector3();
			_renderer = this.gameObject.GetComponent<Renderer>();

			_cellObjType = GridCellMatID.Cell_Default_Grass;

			_timerObj = new GameObject();
			_timerObj.AddComponent<WTimer>();
			_timer = _timerObj.GetComponent<WTimer>();

			_process = true;

			_isCharacterOccupied = false;
		}
		private void OnEnable()
		{
			//This grid cell would've had its specific position in space assigned by this point.
			//Now we cache that value.
			_assignedGridPosition = this.gameObject.transform.position;
		}
        private void Update()
        {
			if (!_process) return;

			RevertBackToInitCellMatUpdate();


		}
		private void RevertBackToInitCellMatUpdate()
        {
            if (_timer.HasTimerFinished(true))
            {
                Vector3 v = _transform.position;
                v.y += 0.01f;
                _transform.position = v;

                RevertInitSurfType();
                //ApplySurfaceType(GridCellMatID.Cell_Default_Grass);

                if (_initCellObjTypeApplied == GridCellMatID.Cell_Default_Grass)
                {
                    _renderer.sharedMaterial = _cellMaterials[0];
                }
                if (_initCellObjTypeApplied == GridCellMatID.Cell_Default_Soil)
                {
                    _renderer.sharedMaterial = _cellMaterials[1];
                }
                if (_initCellObjTypeApplied == GridCellMatID.Cell_Default_Selected)
                {
                    _renderer.sharedMaterial = _cellMaterials[2];
                }
                if (_initCellObjTypeApplied == GridCellMatID.Cell_Default_Moveable)
                {
                    _renderer.sharedMaterial = _cellMaterials[3];
                }
                if (_initCellObjTypeApplied == GridCellMatID.Cell_Default_Attackable)
                {
                    _renderer.sharedMaterial = _cellMaterials[4];
                }
				if (_initCellObjTypeApplied == GridCellMatID.Cell_Default_River)
				{
					_renderer.sharedMaterial = _cellMaterials[5];
				}
				_cellObjType = _initCellObjTypeApplied;
                _process = true;
            }


            if (!_isCharacterOccupied) return;
			if (EventManager.GetGridCellClicked_X() != _gridCellPos_X || EventManager.GetGridCellClicked_Y() != _gridCellPos_Y)
			{

				if (_cellObjType == GridCellMatID.Cell_Default_Moveable) return; //Renders blue cell with character obj on.
				if (_cellObjType == GridCellMatID.Cell_Default_Attackable) return; //Renders red cell with character obj on, yay.


				if (_initCellObjTypeApplied != _cellObjType)
				{
					if (_renderer != null)
					{
						if (_initCellObjTypeApplied == GridCellMatID.Cell_Default_Grass)
						{
							_renderer.sharedMaterial = _cellMaterials[0];
							ApplySurfaceType(GridCellMatID.Cell_Default_Grass);
						}
						if (_initCellObjTypeApplied == GridCellMatID.Cell_Default_Soil)
						{
							_renderer.sharedMaterial = _cellMaterials[1];
							ApplySurfaceType(GridCellMatID.Cell_Default_Soil);
						}
						if (_initCellObjTypeApplied == GridCellMatID.Cell_Default_Selected)
						{
							_renderer.sharedMaterial = _cellMaterials[2];
							ApplySurfaceType(GridCellMatID.Cell_Default_Selected);
						}
						if (_initCellObjTypeApplied == GridCellMatID.Cell_Default_Moveable)
						{
							_renderer.sharedMaterial = _cellMaterials[3];
							ApplySurfaceType(GridCellMatID.Cell_Default_Moveable);
						}
						if (_initCellObjTypeApplied == GridCellMatID.Cell_Default_Attackable)
						{
							_renderer.sharedMaterial = _cellMaterials[4];
							ApplySurfaceType(GridCellMatID.Cell_Default_Attackable);
						}
						if (_initCellObjTypeApplied == GridCellMatID.Cell_Default_River)
						{
							_renderer.sharedMaterial = _cellMaterials[5];
							ApplySurfaceType(GridCellMatID.Cell_Default_Attackable);
						}
						_cellObjType = _initCellObjTypeApplied;
					}
				}
			}
		}

		
		private void ApplyCharacterOnCellClick(Vector3 pos)
        {
			Camera.main.transform.LookAt(pos);

			//print("ApplyCharacterOnCellClick");
			
			_characterObj.InitSelectionFX(_gridCellPos_X, _gridCellPos_Y);
			ApplyCellType(GridCellMatID.Cell_Default_Selected);


			_UIManager.EnableCharacterUIWindow();
			_UIManager.SetCharacterPortrait(ref _characterObj);
			_UIManager.UpdateCharacterUI(ref _characterObj);

			if (_characterObj.IsPlayerCharacter())
			{
				_UIManager.EnableEngageMenuUIWindow();
				_UIManager._squadManager.SetCurrentPlayerObj(ref _characterObj);
			}






		}
        
		public void CellOnClick(Vector3 pos)
        {
			_UIManager.DisableEngageMenuUIWindow();

			if (_characterObj != null)
			{
				ApplyCharacterOnCellClick(pos);
				return;
			}

			_UIManager.DisableCharacterUIWindow();

			Vector3 v = _transform.position;
			v.y -= 0.01f;
			_transform.position = v;

			_timer.Reset();
			_timer.StartTimer(_waitime);

			if (_characterObj == null)
			{
				ApplyCellType(GridCellMatID.Cell_Default_Selected);
				ApplySurfaceType(GridCellMatID.Cell_Default_Selected);
			}
			

			return;
		}
		
		
		
		
		
		
		public void AssignCharacterObj(CharacterObj characterObj)// => _characterObj = characterObj;
        {
			if (_characterObj != null) return;
			_characterObj = characterObj;
			_isCharacterOccupied = true;
		}
		public void AssignCharacterObj(CharacterObj characterObj, Vector3 newPosition)
		{
			AssignCharacterObj(characterObj);
			_characterObj.SetPosition(newPosition);
		}
		public CharacterObj GetAssignedCharacterObj() => _characterObj;
		public void RemoveCharacterObj()
        {
			_characterObj = null;
			_isCharacterOccupied = false;
		}


		public bool IsCharacterOnCell()
		{
			bool b = false;

			if (_characterObj != null) b = true;

			return b;
		}

		public Vector3 GetCellPosition() => _assignedGridPosition;
		public void SetCellPosition(Vector3 v) //=> _assignedGridPosition = v;
        {
			_assignedGridPosition = v;
			_transform.position = _assignedGridPosition;
		}
		public void SetCellPosition(int x, int y)
		{
			if (_gridCellPos_X == -1) _gridCellPos_X = x;
			if (_gridCellPos_Y == -1) _gridCellPos_Y = y;
		}
		
		
		
		
		
		public void PopulateSharedMaterialReference(Material[] cellMaterials)
		{
			_cellMaterials = cellMaterials;
		}
		
		
		public void PluginUIManager(ref UIManager UIManager) => _UIManager = UIManager;
		
		
		
		public void ApplyInitCellType(GridCellMatID startCellID)
        {
			_initCellObjTypeApplied = startCellID;
			ApplyCellType(startCellID);
			
		}
		public void RevertInitCellType()
        {
			ApplyCellType(_initCellObjTypeApplied);

		}
		public void RevertInitSurfType()
        {
			if (_gridCellSurfObj == null) return;
			_gridCellSurfObj.RevertBackToInitMat();
        }
		public void ApplyCellType(GridCellMatID cellObjType)
        {

			if (_cellObjType == cellObjType) return; //Prevent duplicate assignments.

			_cellObjType = cellObjType;



			if (_renderer != null)
			{
				if (_cellObjType == GridCellMatID.Cell_Default_Grass)
				{
					_renderer.sharedMaterial = _cellMaterials[0];
					ApplySurfaceType(GridCellMatID.Cell_Default_Grass);
				}
				if (_cellObjType == GridCellMatID.Cell_Default_Soil)
				{
					_renderer.sharedMaterial = _cellMaterials[1];
					ApplySurfaceType(GridCellMatID.Cell_Default_Soil);
				}
				if (_cellObjType == GridCellMatID.Cell_Default_Selected)
				{
					_renderer.sharedMaterial = _cellMaterials[2];
					ApplySurfaceType(GridCellMatID.Cell_Default_Selected);
				}
				if (_cellObjType == GridCellMatID.Cell_Default_Moveable)
				{
					_renderer.sharedMaterial = _cellMaterials[3];
					ApplySurfaceType(GridCellMatID.Cell_Default_Moveable);
				}
				if (_cellObjType == GridCellMatID.Cell_Default_Attackable)
				{
					_renderer.sharedMaterial = _cellMaterials[4];
					ApplySurfaceType(GridCellMatID.Cell_Default_Attackable);
				}
				if (_cellObjType == GridCellMatID.Cell_Default_River)
				{
					_renderer.sharedMaterial = _cellMaterials[5];
					ApplySurfaceType(GridCellMatID.Cell_Default_River);

					Vector3 thinCellScale = this.gameObject.transform.localScale;
					float height = thinCellScale.y;
					thinCellScale.y = height / 8;
					this.gameObject.transform.localScale = thinCellScale;
				}
			}





		}
		public GridCellMatID GetCurrentCellMatID() => _cellObjType;
		public void ApplySurfaceType(GridCellMatID cellObjType)
        {
			if (_gridCellSurfObj == null) return;

			if (_cellObjType == GridCellMatID.Cell_Default_Grass)
			{
				_gridCellSurfObj.ApplyOriginalMat();
			}
			if (_cellObjType == GridCellMatID.Cell_Default_Soil)
			{
				_gridCellSurfObj.ApplyOriginalMat();
			}
			if (_cellObjType == GridCellMatID.Cell_Default_Selected)
			{
				_gridCellSurfObj.ApplySelectedMat();
			}
			if (_cellObjType == GridCellMatID.Cell_Default_Moveable)
			{
				if (!IsCharacterOnCell())
					_gridCellSurfObj.ApplyMoveableMat();
				else
					_gridCellSurfObj.ApplyOriginalMat();
			}
			if (_cellObjType == GridCellMatID.Cell_Default_Attackable)
			{
				_gridCellSurfObj.ApplyAttackableMat();
			}
			if (_cellObjType == GridCellMatID.Cell_Default_River)
			{
				_gridCellSurfObj.ApplyRiverMat();
			}
		}

		public void SetCellSurfaceObj(GridCellSurfObj gridCellSurfObj)
		{
			_gridCellSurfObj = gridCellSurfObj;


		}
	}


}
