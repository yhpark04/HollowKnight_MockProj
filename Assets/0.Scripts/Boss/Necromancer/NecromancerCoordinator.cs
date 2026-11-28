using UnityEngine;
using System.Collections;

public class NecromancerCoordinator : MonoBehaviour
{
    [Header("Bosses")]
    [SerializeField] private NecromancerBoss _bossA;
    [SerializeField] private NecromancerBoss _bossB;

    [Header("Attack Timing")]
    [SerializeField] private float _minStaggerDelay = 0.4f;
    [SerializeField] private float _maxStaggerDelay = 1.0f;

    private bool _hasSelectionA;
    private bool _hasSelectionB;

    private bool _canExecuteA;
    private bool _canExecuteB;

    private bool _finishedA;
    private bool _finishedB;

    private bool _roundResolved;
    private bool _isSynchronized;

    private int _roundId;
    public int RoundId => _roundId;

    private NecromancerBoss Partner(NecromancerBoss b) => b == _bossA ? _bossB : _bossA;
    private bool PartnerGone(NecromancerBoss b) => Partner(b).IsDefeated;
    private bool HasSelection(NecromancerBoss b) => b == _bossA ? _hasSelectionA : _hasSelectionB;
    private bool HasFinished(NecromancerBoss b) => b == _bossA ? _finishedA : _finishedB;

    private NecromancerAttackSelector _selectionA;
    private NecromancerAttackSelector _selectionB;

    private NecromancerBoss _firstBoss;
    private NecromancerBoss _secondBoss;

    //private bool _firstFinished;
    //private bool _secondStarted;
    //private bool _secondFinished;

    private bool _isWaitingForSecond;
    private Coroutine _staggerCoroutine;

    private bool _discardBoomerangRound;

    public bool IsRoundComplete => !_roundResolved;

    private void Awake()
    {
        _bossA.SetCoordinator(this);
        _bossB.SetCoordinator(this);
    }
    public void SubmitSelection(NecromancerBoss boss, NecromancerAttackSelector selection)
    {

        if (boss == _bossA)
        {
            _selectionA = selection;
            _hasSelectionA = true;
        }
        else if(boss == _bossB)
        {
            _selectionB = selection;
            _hasSelectionB = true;
        }

        if(PartnerGone(boss))
        {
            ResolveSolo(boss);
            return;
        }

        if (_hasSelectionA && _hasSelectionB && !_roundResolved)
        {
            ResolveSelections(); 
        }
    }

    private void ResolveSelections()
    {
        _roundResolved = true;

        _canExecuteA = false;
        _canExecuteB = false;

        //_firstFinished = false;
        //_secondStarted = false;

        NecromancerAttackType typeA = _selectionA.AttackType;
        NecromancerAttackType typeB = _selectionB.AttackType;

        // Synchronized Attacks
        if(typeA == NecromancerAttackType.Dash && typeB == NecromancerAttackType.Dash)
        {
            ResolveDash();
            return;
        }

        if(typeA == NecromancerAttackType.Boomerang && typeB == NecromancerAttackType.Boomerang)
        {
            ResolveBoomerang();
            return;
        }

        // Independent Attacks
        if(typeA == NecromancerAttackType.Boomerang || typeB == NecromancerAttackType.Boomerang)
        {
            ResolveSingleBoomerang();
            return;
        }

        ResolveStaggered();
    }

    private void ResolveDash()
    {
        bool sameDirection = _selectionA.StartFromLeft == _selectionB.StartFromLeft;

        // 다른 방향이면 같은 시간에 공격, 아니면 다른 시간에 공격
        if (!sameDirection)
        {
            _isSynchronized = true;

            _bossA.SetCoordinatedAttack(_selectionA);
            _bossB.SetCoordinatedAttack(_selectionB);

            _canExecuteA = true;
            _canExecuteB = true;
        }
        else
        {
            ResolveStaggered();
        }
    }

    private void ResolveBoomerang()
    {
        _isSynchronized = true;

        bool highPosition = Random.value >= 0.5f;

        _selectionA.HighPosition = highPosition;
        _selectionB.HighPosition = highPosition;

        _bossA.SetCoordinatedAttack(_selectionA);
        _bossB.SetCoordinatedAttack(_selectionB);

        _canExecuteA = true;
        _canExecuteB = true;
    }

    private void ResolveSingleBoomerang()
    {
        _isSynchronized = false;
        _discardBoomerangRound = true;

        if(_selectionA.AttackType == NecromancerAttackType.Boomerang)
        {
            _firstBoss = _bossB;
            _secondBoss = _bossA;
        }
        else
        {
            _firstBoss = _bossA;
            _secondBoss = _bossB;
        }

        StartStaggeredExecution();
    }

    private void ResolveStaggered()
    {
        _isSynchronized = false;

        // 먼저 공격할 보스 랜덤 
        if (Random.value < 0.5f)
        {
            _firstBoss = _bossA;
            _secondBoss = _bossB;
        }
        else
        {
            _firstBoss = _bossB;
            _secondBoss = _bossA;
        }

        StartStaggeredExecution();
    }

    private void StartStaggeredExecution()
    {
        SetCanExecute(_firstBoss, true);

        if(_secondBoss != null)
        {
            _isWaitingForSecond = true;
            _staggerCoroutine = StartCoroutine(StartSecondBoss());
        }
    }

    public bool CanExecute(NecromancerBoss boss)
    {

        if (!_roundResolved)
            return false;

        if (boss == _bossA)
            return _canExecuteA;
        if (boss == _bossB)
            return _canExecuteB;


        return false;
    }



    public void NotifyAttackFinished(NecromancerBoss boss)
    {
        if(PartnerGone(boss))
        {
            FinishRound();
            return;
        }

        if(_discardBoomerangRound && boss == _firstBoss)
        {
            FinishRound();
            return;
        }

        if (boss == _bossA)
        {
            _finishedA = true;
            _canExecuteA = false;
        }
        else if (boss == _bossB)
        {
            _finishedB = true;
            _canExecuteB = false;
        }

        //if (_isSynchronized)
        //{
        //    if (_finishedA && _finishedB)
        //        FinishRound();

        //    return;
        //}

        //if(boss == _firstBoss)
        //{

        //    if(!_isWaitingForSecond)
        //    {
        //        _isWaitingForSecond = true;
        //        _staggerCoroutine = StartCoroutine(StartSecondBoss());
        //    }
        //}

        if (_finishedA && _finishedB)
            FinishRound();
    }

    public void OnBossDefeated(NecromancerBoss dead)
    {
        NecromancerBoss survivor = Partner(dead);

        if(_staggerCoroutine != null)
        {
            StopCoroutine(_staggerCoroutine);
            _staggerCoroutine = null;
        }
        _isWaitingForSecond = false;

        ClearBoss(dead);

        if (survivor.IsDefeated) return;

        if(_roundResolved)
        {
            _isSynchronized = false;
            _discardBoomerangRound = false;
            _firstBoss = survivor;
            _secondBoss = null;

            if (HasFinished(survivor))
                FinishRound();
            else if (HasSelection(survivor))
                SetCanExecute(survivor, true);
        }
        else if(HasSelection(survivor))
        {
            ResolveSolo(survivor);
        }
    }

    private void ResolveSolo(NecromancerBoss boss)
    {
        _roundResolved = true;
        _isSynchronized = false;
        _discardBoomerangRound = false;
        _firstBoss = boss;
        _secondBoss = null;
        SetCanExecute(boss, true);
    }

    private void SetCanExecute(NecromancerBoss b, bool value)
    {
        if (b == _bossA) _canExecuteA = value;
        else _canExecuteB = value;
    }

    private void ClearBoss(NecromancerBoss b)
    {
        if(b == _bossA)
        {
            _hasSelectionA = false;
            _selectionA = null;
            _canExecuteA = false;
            _finishedA = false;
        }
        else
        {
            _hasSelectionB = false;
            _selectionB = null;
            _canExecuteB = false;
            _finishedB = false;
        }
    }

    private IEnumerator StartSecondBoss()
    {
        float delay = Random.Range(_minStaggerDelay, _maxStaggerDelay);

        yield return new WaitForSeconds(delay);

        SetCanExecute(_secondBoss, true);
        _isWaitingForSecond = false;
        _staggerCoroutine = null;
    }

    private void FinishRound()
    {
        if (!_roundResolved)
            return;

        if(_staggerCoroutine != null)
        {
            StopCoroutine(_staggerCoroutine);
            _staggerCoroutine = null;
        }

        _hasSelectionA = false;
        _hasSelectionB = false;

        _canExecuteA = false;
        _canExecuteB = false;

        _finishedA = false;
        _finishedB = false;

        _roundResolved = false;
        _isSynchronized = false;

        _firstBoss = null;
        _secondBoss = null;

        //_firstFinished = false;
        //_secondStarted = false;
        //_secondFinished = false;
        _isWaitingForSecond = false;

        _selectionA = null;
        _selectionB = null;

        _discardBoomerangRound = false;

        _roundId++;
    }

    public void ResetCoordinator()
    {
        if (_staggerCoroutine != null) StopCoroutine(_staggerCoroutine);
        _staggerCoroutine = null;

        _hasSelectionA = _hasSelectionB = false;
        _canExecuteA = _canExecuteB = false;
        _finishedA = _finishedB = false;
        _roundResolved = _isSynchronized = _isWaitingForSecond = false;
        _discardBoomerangRound = false;
        _selectionA = _selectionB = null;
        _firstBoss = _secondBoss = null;

        _roundId++;
    }

}
