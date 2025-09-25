using AllIn1SpriteShader;
using UnityEngine;
using wildlogicgames;



namespace RebelHeartEclipse
{
    public enum CharacterClass
    {
        Bandit,
        Rogue,
        Bowman,
        Knight,
    };
	public class CharacterStat
    {
        [SerializeField] public CharacterClass _characterClass;
        [SerializeField] public int _characterLevel;
        [SerializeField] public int _hitPointTotal;
        [SerializeField] public int _hitPointCurrent;


        [SerializeField] public int _atkPointTotal;
        [SerializeField] public int _atkPointCurrent;

        private int _basePoints;
        private int _baseMultiplier;

        public void InitStatus(CharacterClass characterClass, int characterLevel)
        {
            _characterClass = characterClass;
            _characterLevel = characterLevel;

            CalculateHitPointTotal();
            CalculateAtkPointTotal();
        }

        private void CalculateHitPointTotal()
        {
            if (_characterClass == CharacterClass.Knight)
            {
                _basePoints = 7;
                _baseMultiplier = 6 + _characterLevel;

                _hitPointTotal = _basePoints * _baseMultiplier;

            }

            if (_characterClass == CharacterClass.Bowman)
            {
                _basePoints = 6;
                _baseMultiplier = 5 + _characterLevel;

                _hitPointTotal = _basePoints * _baseMultiplier;
            }

            if (_characterClass == CharacterClass.Bandit)
            {
                _basePoints = 4;
                _baseMultiplier = 3 + _characterLevel;

                _hitPointTotal = _basePoints * _baseMultiplier;
            }

            if (_characterClass == CharacterClass.Rogue)
            {
                _basePoints = 4;
                _baseMultiplier = 4 + _characterLevel;

                _hitPointTotal = _basePoints * _baseMultiplier;
            }

            _hitPointCurrent = _hitPointTotal;
        }
        private void CalculateAtkPointTotal()
        {
            if (_characterClass == CharacterClass.Knight)
            {

                _atkPointCurrent = 8;
                _baseMultiplier = _atkPointCurrent * _characterLevel;

                _atkPointTotal = _baseMultiplier;//  * _baseMultiplier;
            }

            if (_characterClass == CharacterClass.Bowman)
            {
                _atkPointCurrent = 7;
                _baseMultiplier = _atkPointCurrent * _characterLevel;

                _atkPointTotal = _baseMultiplier;//  * _baseMultiplier;
            }

            if (_characterClass == CharacterClass.Bandit)
            {
                _atkPointCurrent = 5;
                _baseMultiplier = _atkPointCurrent * _characterLevel;

                _atkPointTotal = _baseMultiplier;//  * _baseMultiplier;
            }

            if (_characterClass == CharacterClass.Rogue)
            {
                _atkPointCurrent = 4;
                _baseMultiplier = _atkPointCurrent * _characterLevel;

                _atkPointTotal = _baseMultiplier;// * _baseMultiplier;
            }


        }

        public void DeductHealthPoints(int amount)
        {
            _hitPointCurrent -= amount;

            if (_hitPointCurrent <= 0) _hitPointCurrent = 0;
        }

    
    }
}
