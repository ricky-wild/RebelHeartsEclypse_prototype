using System;
using System.Collections.Generic;
using UnityEngine;



namespace RebelHeartEclipse
{
    public enum EventFlagID
    {
        EventFlag_Idle,
        EventFlag_Click_Move,
        EventFlag_Click_Attack,
        EventFlag_Click_Done,

        EventFlag_Process_Player_Move,
        EventFlag_Completed_Player_Move,

        EventFlag_Idle_Player_Attack,
        EventFlag_Process_Player_Attack,
        EventFlag_Completed_Player_Attack,

        EventFlag_Update_UI_Status,
    };

    public class EventManager : MonoBehaviour
    {

        private static EventManager _eventManager;
        private Dictionary<string, Action> _eventDictionary;

        private static EventFlagID _eventState;
        private static int _clickedCell_X;
        private static int _clickedCell_Y;


        private static int _selectedCharacterCell_X;
        private static int _selectedCharacterCell_Y;


        private static int _currentPlayerCell_X;
        private static int _currentPlayerCell_Y;

        private static bool _playerProjectileAttackCompleted;
        private static bool _enemyProjectileAttackCompleted;


        public static EventManager _instance
        {
            get //When we access our instance from another place, we'll setup as appropriate if required.
            {
                if (!_eventManager)
                {
                    //FindObjectOfType isn't a cheap call but we only do this once, if not at all.
                    _eventManager = FindObjectOfType(typeof(EventManager)) as EventManager;

                    if (!_eventManager)
                    {
                        //print("\nEventManager= You need an active EventManager script attached to a GameObject within the scene!");
                    }
                    else
                        _eventManager.Setup();
                }

                return _eventManager;
            }
        }
        public static void Subscribe(string eventName, Action listener)
        {
            Action thisEvent;

            //out: differs from the ref keyword in that it does not require parameter variables to be
            //initialized before they are passed to a method. Must be explicitly declared in the method
            //definition​ as well as in the calling method.
            if (_instance._eventDictionary.TryGetValue(eventName, out thisEvent))
            {
                //Add another event to the existing ones.
                thisEvent += listener;

                //Update the dictionary.
                _instance._eventDictionary[eventName] = thisEvent;
            }
            else
            {
                //Add the event to the dictionary for the first time.
                thisEvent += listener;
                _instance._eventDictionary.Add(eventName, thisEvent);
            }
        }
        public static void Unsubscribe(string eventName, Action listener)
        {
            if (_instance == null) return;

            Action thisEvent;
            if (_instance._eventDictionary.TryGetValue(eventName, out thisEvent))
            {
                //Remove the event from the existing ones.
                thisEvent -= listener;

                //Now update the dictionary.
                _instance._eventDictionary[eventName] = thisEvent;
            }
        }
        public static void TriggerEvent(string eventName)
        {
            Action thisEvent = null;
            if (_instance._eventDictionary.TryGetValue(eventName, out thisEvent))
            {
                _instance._eventDictionary[eventName]();
                //thisEvent.Invoke();
            }
        }









        private void Setup()
        {
            if (_eventDictionary == null) _eventDictionary = new Dictionary<string, Action>();

            _eventState = EventFlagID.EventFlag_Idle;
            _playerProjectileAttackCompleted = false;
            _enemyProjectileAttackCompleted = false;
        }
        private void OnDisable() => FreeMemory();
        public void FreeMemory()
        {
            if (_eventDictionary != null) _eventDictionary.Clear();
        }



        public static bool IsPlayerProjectileAttackComplete() => _playerProjectileAttackCompleted;
        public static void SetPlayerProjectileAttackStatus(bool complete) => _playerProjectileAttackCompleted = complete;
        public static bool IsEnemyProjectileAttackComplete() => _enemyProjectileAttackCompleted;
        public static void SetEnemyProjectileAttackStatus(bool complete) => _enemyProjectileAttackCompleted = complete;






        public static void SetGridCellIDClicked(int x, int y)
        {
            _clickedCell_X = x;
            _clickedCell_Y = y;
        }
        public static int GetGridCellClicked_X() => _clickedCell_X;
        public static int GetGridCellClicked_Y() => _clickedCell_Y;

        
        
        
        
        public static void SetSelectedCharacterCell(int x, int y)
        {
            _selectedCharacterCell_X = x;
            _selectedCharacterCell_Y = y;
        }
        public static int GetSelectedCharacterCellX() => _selectedCharacterCell_X;
        public static int GetSelectedCharacterCellY() => _selectedCharacterCell_Y;



        public static void SetCurrentPlayerCell(int x, int y)
        {
            _currentPlayerCell_X = x;
            _currentPlayerCell_Y = y;
        }
        public static int GetCurrentPlayerCellX() => _currentPlayerCell_X;
        public static int GetCurrentPlayerCellY() => _currentPlayerCell_Y;



        public static void SetEventFlag(EventFlagID eventFlagID) => _eventState = eventFlagID;
        public static EventFlagID GetEventFlag() => _eventState;
    }
}
