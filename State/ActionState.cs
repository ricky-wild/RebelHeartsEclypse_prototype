
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using wildlogicgames;

namespace RebelHeartEclipse
{

    public class ActionState : MonoBehaviour
    {

        [Header("Action-State Text")]
        [SerializeField] public TMP_Text _actionStateText;

        private const string _textIdleStr = "Idle";
        private const string _textIdleAtkStr = "Standby Attack";
        private const string _textDoneStr = "Done";
        private const string _textAtkSelectStr = "Engage Battle";
        private const string _textProcessAtkStr = "Engaging Battle";
        private const string _textCompletedAtkStr = "Attack Complete";
        private const string _textMoveSelectStr = "Engage Movement";
        private const string _textProcessMoveStr = "Engaing Movement";
        private const string _textCompletedMoveStr = "Movement Complete";
        private bool _process;

        //private GameObject _timerObj;
        //private WTimer _timer;
        //private const float _waitime = 0.1f;//0.25f;

        private void Awake() => Setup();
        private void Start()
        {

        }
        private void Setup()
        {
            _process = true;

            if (_actionStateText == null)
            {
                _process = false;
                return;
            }

            _actionStateText.text = _textIdleStr;

            //_timerObj = new GameObject();
            //_timerObj.AddComponent<WTimer>();
            //_timer = _timerObj.GetComponent<WTimer>();

            //_timer.Reset();
            //_timer.StartTimer(_waitime);
        }

        private void Update()
        {


            if (!_process) return;

            if (EventManager.GetEventFlag() == EventFlagID.EventFlag_Idle) _actionStateText.text = _textIdleStr;
            if (EventManager.GetEventFlag() == EventFlagID.EventFlag_Idle_Player_Attack) _actionStateText.text = _textIdleAtkStr;

            if (EventManager.GetEventFlag() == EventFlagID.EventFlag_Click_Done) _actionStateText.text = _textDoneStr;

            if (EventManager.GetEventFlag() == EventFlagID.EventFlag_Click_Attack) _actionStateText.text = _textAtkSelectStr;
            if (EventManager.GetEventFlag() == EventFlagID.EventFlag_Process_Player_Attack) _actionStateText.text = _textProcessAtkStr;
            if (EventManager.GetEventFlag() == EventFlagID.EventFlag_Update_UI_Status) _actionStateText.text = _textCompletedAtkStr;


            if (EventManager.GetEventFlag() == EventFlagID.EventFlag_Click_Move) _actionStateText.text = _textMoveSelectStr;
            if (EventManager.GetEventFlag() == EventFlagID.EventFlag_Process_Player_Move) _actionStateText.text = _textProcessMoveStr;
            if (EventManager.GetEventFlag() == EventFlagID.EventFlag_Completed_Player_Move) _actionStateText.text = _textCompletedMoveStr;

            //if (_timer.HasTimerFinished(true))
            //{


            //    _timer.Reset();
            //    _timer.StartTimer(_waitime);
            //}



        }
    }
}
