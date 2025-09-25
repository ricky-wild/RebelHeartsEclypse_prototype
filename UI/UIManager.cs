
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace RebelHeartEclipse
{
    public class UIManager : MonoBehaviour
    {
		[Header("--------------------SQUAD MANAGER PLUGIN")]
		[Header("Plugin the squad manager here.")]
		[SerializeField] public SquadManager _squadManager;


		[Header("--------------------BATTLE GROUND GRIDGEN PLUGIN")]
		[Header("Plugin the grid generator here.")]
		[SerializeField] public BattleGroundGridGenerator _battleGroundGridGenerator;

		[Header("--------------------CAMERA MANAGER PLUGIN")]
		[Header("Plugin the camera manager manager here.")]
		[SerializeField]
		public CameraController _cameraController;

		[Header("--------------------PORTRAIT UI")]
		[Header("Character Portrait Raw Img Ref")]
		[SerializeField] public RawImage _characterPortraitRawImg;
		[Header("Player Battle Portrait Raw Img Ref")]
		[SerializeField] public RawImage _playerBattlePortraitRawImg;
		[Header("Enemy Battle Portrait Raw Img Ref")]
		[SerializeField] public RawImage _enemyBattlePortraitRawImg;


		[Header("--------------------ENGAGE MENU UI")]

		[Header("Engage Menu UI Window Ref")]
		[SerializeField] public GameObject _engageMenuUIWindowObj;
		[Header("Engage Menu UI Buttons Ref")]
		[SerializeField] public Button[] _engageMenuButtons;
		private TMP_Text[] _engageMenuButtonTextCached = new TMP_Text[3];


		[Header("--------------------BATTLE PARTICIPANTS UI")]

		[Header("Battle Menu UI Window Ref")]
		[SerializeField] public GameObject _battleUIWindowObj;
		[Header("Battle-Proceed Menu UI Window Ref")]
		[SerializeField] public GameObject _battleProceedUIWindowObj;
		[Header("Damage Dealt Text")]
		[SerializeField] public TMP_Text _damageDealtText;

		[Header("--------------------BATTLE ENEMY UI")]

		[Header("Battle Enemy Menu UI Window Ref")]
		[SerializeField] public GameObject _battleEnemyUIWindowObj;
		[Header("Enemy Battle Indicator Col Img")]
		[SerializeField] public Image _enemyBattleColourImg;
		[Header("Enemy Battle Level Text")]
		[SerializeField] public TMP_Text _enemyBattleLevelText;
		[Header("Enemy Battle Class Text")]
		[SerializeField] public TMP_Text _enemyBattleClassText;
		[Header("Enemy Battle HP Text")]
		[SerializeField] public TMP_Text _enemyBattleHPText;
		[Header("Enemy Battle HP Bar Img")]
		[SerializeField] public Image _battleEnemyHPBarImg;


		[Header("--------------------BATTLE PLAYER UI")]

		[Header("Battle Player Menu UI Window Ref")]
		[SerializeField] public GameObject _battlePlayerUIWindowObj;
		[Header("Player Battle Indicator Col Img")]
		[SerializeField] public Image _playerBattleColourImg;
		[Header("Player Battle Level Text")]
		[SerializeField] public TMP_Text _playerBattleLevelText;
		[Header("Player Battle Class Text")]
		[SerializeField] public TMP_Text _playerBattleClassText;
		[Header("Player Battle  HP Text")]
		[SerializeField] public TMP_Text _playerBattleHPText;
		[Header("Player Battle HP Bar Img")]
		[SerializeField] public Image _battlePlayerHPBarImg;


		[Header("--------------------CHARACTER SELECTED UI")]


		[Header("Character UI Window Ref")]
		[SerializeField] public GameObject _characterUIWindowObj;
		[Header("Character Side Indicator Col Img")]
		[SerializeField] public Image _characterSideColourImg;
		[Header("Character HP Text")]
		[SerializeField] public TMP_Text _characterHPText;
		[Header("Character HP Bar Img")]
		[SerializeField] public Image _characterHPBarImg;
		[Header("Character Level Text")]
		[SerializeField] public TMP_Text _characterLevelText;
		[Header("Character Class Text")]
		[SerializeField] public TMP_Text _characterClassText;



		private float _currentTargetValue;
		private const float _deductionFreq = 0.0066f;//0.0025f;



		private void Awake() => Setup();
        private void Setup()
        {

			for (int i = 0; i < _engageMenuButtons.Length; i++)
			{
				_engageMenuButtonTextCached[i] = _engageMenuButtons[i].GetComponentInChildren<TMP_Text>();
			}



			DisableCharacterUIWindow();
			DisableEngageMenuUIWindow();
		}












		public void SetCharacterPortrait(ref CharacterObj characterObj)
		{
			_characterPortraitRawImg.texture = characterObj.GetPortraitRenderTex();

			_characterClassText.text = characterObj.GetCharacterClassStr();
			_characterLevelText.text = characterObj.GetCharacterLevelStr();

			string max = characterObj.GetCharacterHPTotalStr();
			string cur = characterObj.GetCharacterHPCurrentStr();

			_characterHPText.text = cur.ToString() + "/" + max.ToString();

			Color col = _characterSideColourImg.color;
			col.a = 0.25f;
			
			if (!characterObj.IsPlayerCharacter())
            {
				col.r = 1.0f;
				col.b = 0.0f;
				col.g = 0.25f;
			}
			if (characterObj.IsPlayerCharacter())
			{
				col.r = 0.25f;
				col.b = 0.8f;
				col.g = 0.45f;
			}



			_characterSideColourImg.color = col;
		}
		public void SetPlayerBattlePortrait(ref CharacterObj playerObj)
		{
			_playerBattlePortraitRawImg.texture = playerObj.GetPortraitRenderTex();

			_playerBattleClassText.text = playerObj.GetCharacterClassStr();
			_playerBattleLevelText.text = playerObj.GetCharacterLevelStr();

			string max = playerObj.GetCharacterHPTotalStr();
			string cur = playerObj.GetCharacterHPCurrentStr();

			_playerBattleHPText.text = cur.ToString() + "/" + max.ToString();

			Color col = _playerBattleColourImg.color;
			col.a = 0.25f;


			if (!playerObj.IsPlayerCharacter())
			{
				col.r = 1.0f;
				col.b = 0.0f;
				col.g = 0.25f;
			}
			if (playerObj.IsPlayerCharacter())
			{
				col.r = 0.25f;
				col.b = 0.8f;
				col.g = 0.45f;
			}

			_playerBattleColourImg.color = col;
		}
		public void SetEnemyBattlePortrait(ref CharacterObj enemyObj)
		{
			_enemyBattlePortraitRawImg.texture = enemyObj.GetPortraitRenderTex();

			_enemyBattleClassText.text = enemyObj.GetCharacterClassStr();
			_enemyBattleLevelText.text = enemyObj.GetCharacterLevelStr();

			string max = enemyObj.GetCharacterHPTotalStr();
			string cur = enemyObj.GetCharacterHPCurrentStr();

			_enemyBattleHPText.text = cur.ToString() + "/" + max.ToString();

			Color col = _enemyBattleColourImg.color;
			col.a = 0.25f;

			if (!enemyObj.IsPlayerCharacter())
			{
				col.r = 1.0f;
				col.b = 0.0f;
				col.g = 0.25f;
			}
			if (enemyObj.IsPlayerCharacter())
			{
				col.r = 0.25f;
				col.b = 0.8f;
				col.g = 0.45f;
			}

			_enemyBattleColourImg.color = col;
		}
		public void UpdateBattleParticipantUI()
		{
			CharacterObj characterObj = _squadManager.GetCurrentEnemyObj();

			string max = characterObj.GetCharacterHPTotalStr();
			string cur = characterObj.GetCharacterHPCurrentStr();
			_enemyBattleHPText.text = cur.ToString() + "/" + max.ToString();

			int maxHP = characterObj.GetCharacterStat()._hitPointTotal;
			float value = ((float)characterObj.GetCharacterStat()._hitPointCurrent / maxHP);

			_battleEnemyHPBarImg.fillAmount = value;


			characterObj = _squadManager.GetCurrentPlayerObj();

			max = characterObj.GetCharacterHPTotalStr();
			cur = characterObj.GetCharacterHPCurrentStr();
			_playerBattleHPText.text = cur.ToString() + "/" + max.ToString();

			maxHP = characterObj.GetCharacterStat()._hitPointTotal;
			value = ((float)characterObj.GetCharacterStat()._hitPointCurrent / maxHP);

			_battlePlayerHPBarImg.fillAmount = value;
		}
		public CharacterObj InitEnemyBattleUI()
		{
			CharacterObj characterObj = _squadManager.GetCurrentEnemyObj();

			string max = characterObj.GetCharacterHPTotalStr();
			string cur = characterObj.GetCharacterHPCurrentStr();
			_enemyBattleHPText.text = cur.ToString() + "/" + max.ToString();

			int maxHP = characterObj.GetCharacterStat()._hitPointTotal;
			_currentTargetValue = ((float)characterObj.GetCharacterStat()._hitPointCurrent / maxHP);

			return characterObj;
		}
		public CharacterObj InitPlayerBattleUI()
		{
			CharacterObj characterObj = _squadManager.GetCurrentPlayerObj();

			string max = characterObj.GetCharacterHPTotalStr();
			string cur = characterObj.GetCharacterHPCurrentStr();
			_playerBattleHPText.text = cur.ToString() + "/" + max.ToString();

			int maxHP = characterObj.GetCharacterStat()._hitPointTotal;
			_currentTargetValue = ((float)characterObj.GetCharacterStat()._hitPointCurrent / maxHP);

			return characterObj;
		}
		public bool ProcessEnemyBattleUIUpdate()
		{
			CharacterObj characterObj = _squadManager.GetCurrentEnemyObj();

			if (_battleEnemyHPBarImg.fillAmount >= _currentTargetValue)
			{
				_battleEnemyHPBarImg.fillAmount -= _deductionFreq;

				string max = characterObj.GetCharacterHPTotalStr();
				string cur = characterObj.GetCharacterHPCurrentStr();
				_enemyBattleHPText.text = cur.ToString() + "/" + max.ToString();

				string damageRecievedFromPlayer = "";
				int playerDmg = _squadManager.GetCurrentPlayerObj().GetCharacterStat()._atkPointTotal;
				damageRecievedFromPlayer = playerDmg.ToString();
				_damageDealtText.text = damageRecievedFromPlayer;

				if (_battleEnemyHPBarImg.fillAmount <= 0)
				{
					characterObj.SetState(CharacterStateID.Dead);
					int x = EventManager.GetGridCellClicked_X(); //_squadManager.GetCurrentEnemyObj().GetAssignedGridX();//EventManager.GetSelectedCharacterCellX();//characterObj.GetAssignedGridX();
					int y = EventManager.GetGridCellClicked_Y();//_squadManager.GetCurrentEnemyObj().GetAssignedGridY();//EventManager.GetSelectedCharacterCellY();//characterObj.GetAssignedGridY();
					_battleGroundGridGenerator._baseGridCellObjCached[x, y].RemoveCharacterObj();
					_damageDealtText.text = "";
					return true;
				}
			}
			else
			{
				_battleEnemyHPBarImg.fillAmount = _currentTargetValue;
				_damageDealtText.text = "";
				//print("hp=" + (float)_currentEnemyObj.GetCharacterStat()._hitPointCurrent);
				return true;
			}
			return false;
		}
		public void UpdateCharacterUI(ref CharacterObj characterObj)
		{

			string max = characterObj.GetCharacterHPTotalStr();
			string cur = characterObj.GetCharacterHPCurrentStr();
			_characterHPText.text = cur.ToString() + "/" + max.ToString();

			int maxHP = characterObj.GetCharacterStat()._hitPointTotal;
			float value = ((float)characterObj.GetCharacterStat()._hitPointCurrent / maxHP);

			_characterHPBarImg.fillAmount = value;
		}














		public void EngageBattleMenu(int i)
		{

			if (EventManager.GetEventFlag() != EventFlagID.EventFlag_Idle_Player_Attack) return;
			//if (EventManager.GetEventFlag() == EventFlagID.EventFlag_Update_UI_Status) return;



			int x = EventManager.GetCurrentPlayerCellX();
			int y = EventManager.GetCurrentPlayerCellX();
			CharacterObj characterObj = _squadManager.GetCurrentPlayerObj();

			x = characterObj.GetAssignedGridX();
			y = characterObj.GetAssignedGridY();

			switch (i)
			{
				case 0:

					EventManager.SetEventFlag(EventFlagID.EventFlag_Process_Player_Attack);
					_battleGroundGridGenerator.DeactivateAttackableCells(x, y, characterObj.GetCharacterStat()._characterClass);
					//DisableBattleUIWindow();
					DisableProceedBattleUIWindow();
					break;
				case 1:

					EventManager.SetEventFlag(EventFlagID.EventFlag_Idle);
					_battleGroundGridGenerator.DeactivateAttackableCells(x, y, characterObj.GetCharacterStat()._characterClass);
					DisableBattleUIWindow();
					_cameraController.ApplyCamFilter(1);

					break;

			}
		}
		public void ActionMenu(int i)
		{
			int x = EventManager.GetCurrentPlayerCellX();
			int y = EventManager.GetCurrentPlayerCellY();
			CharacterObj characterObj = _squadManager.GetCurrentPlayerObj();

			switch (i)
			{
				case 0:
					EventManager.SetEventFlag(EventFlagID.EventFlag_Idle);
					break;
				case 1:

					EventManager.SetEventFlag(EventFlagID.EventFlag_Click_Move);
					_battleGroundGridGenerator.ActivateMoveableCells(x, y, characterObj.GetCharacterStat()._characterClass);

					break;
				case 2:

					EventManager.SetEventFlag(EventFlagID.EventFlag_Click_Attack);
					_battleGroundGridGenerator.ActivateAttackableCells(x, y, characterObj.GetCharacterStat()._characterClass);

					break;
				case 3:
					EventManager.SetEventFlag(EventFlagID.EventFlag_Click_Done);
					break;
			}

			DisableEngageMenuUIWindow();


		}
		public void SetActionMenuButton(bool enable, int buttonIndex)
		{
			_engageMenuButtons[buttonIndex].interactable = enable;

			if (!enable)
			{
				_engageMenuButtonTextCached[buttonIndex].color = Color.gray;
			}
			if (enable)
			{
				_engageMenuButtonTextCached[buttonIndex].color = Color.white;
			}
		}
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		public void EnableEngageMenuUIWindow() => _engageMenuUIWindowObj.SetActive(true);
		public void DisableEngageMenuUIWindow() => _engageMenuUIWindowObj.SetActive(false);
		public void EnableCharacterUIWindow() => _characterUIWindowObj.SetActive(true);
		public void DisableCharacterUIWindow() => _characterUIWindowObj.SetActive(false);
		public void EnableBattleUIWindow() => _battleUIWindowObj.SetActive(true);
		public void DisableBattleUIWindow() => _battleUIWindowObj.SetActive(false);
		public void EnablePlayerBattleUIWindow() => _battlePlayerUIWindowObj.SetActive(true);
		public void DisablePlayerBattleUIWindow() => _battlePlayerUIWindowObj.SetActive(false);
		public void EnableProceedBattleUIWindow() => _battleProceedUIWindowObj.SetActive(true);
		public void DisableProceedBattleUIWindow() => _battleProceedUIWindowObj.SetActive(false);
	}
}
