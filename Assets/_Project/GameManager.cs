using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] Player _player;
    [SerializeField] private double _fastForwardSpeed = 1.5;
    [SerializeField] private TextMeshProUGUI _moneyText;
    [SerializeField] private TextMeshProUGUI _roundText;
    [SerializeField] private TextMeshProUGUI _livesLeftText;
    [SerializeField] private int _enemyReachEndLimit = 10;
    [SerializeField] private int _money = 30;
    [SerializeField] private Path _path;
    [SerializeField] private float _difficultyMultiplier = 2;
    [SerializeField] private int _spawnAmount = 10;
    [SerializeField] private float _spawnInterval = .3f;
    [SerializeField] private int _currentRound = 1;
    [SerializeField] List<Enemy> _spawnedEnemies;
    [SerializeField] private GameObject _enemyPrefab;
    [SerializeField] private AnimationCurve _difficultyCurve;
    public UnityEvent onRoundEnd;
    public UnityEvent onRoundStart;
    public UnityEvent onGameLost;
    private float _spawnTimer = 0;
    private int _enemiesReachEndCount = 0;
    [SerializeField] private bool _canSpawn = false;
    private int _amountSpawned = 0;
    private bool _isFastForward;

    [SerializeField] private GameObject _gameOverScreen;
    [SerializeField] private GameObject _mainScreen;

    [SerializeField] private GameObject _tower1Prefab;
    [SerializeField] private GameObject _tower2Prefab;
    [SerializeField] private GameObject _tower3Prefab;

    public int Money => _money;
    public int CurrentRound => _currentRound;
    public bool CanSpawn => _canSpawn;
    public List<Enemy> SpawnedEnemies => _spawnedEnemies;

    public void SetCanSpawn(bool canSpawn)
    {
        _canSpawn = canSpawn;
    }

    public void AddMoney(int amount)
    {
        _money += amount;
    }

    public bool SpendMoney(int amount)
    {
        if (_money >= amount)
        {
            _money -= amount;
            return true;
        }
        return false;
    }

    public void RefundTower(Tower tower)
    {
        _money += tower.cost;

        Destroy(tower.gameObject);

        _moneyText.text = "$" + _money;
    }

    public void PurchaseTower(int towerNumber)
    {
        if (_player.IsHoldingTower())
        {
            return;
        }

        Debug.Log("Purchase");
        int cost = 0;
        Tower tower = null;
        GameObject prefab = null;

        switch (towerNumber)
        {
            case 1:
                tower = _tower1Prefab.GetComponent<Tower>();

                prefab = _tower1Prefab;
                break;
            case 2:
                tower = _tower2Prefab.GetComponent<Tower>();

                prefab = _tower2Prefab;
                break;
            case 3:
                tower = _tower3Prefab.GetComponent<Tower>();

                prefab = _tower3Prefab;
                break;
        }

        if (tower == null)
        {
            return;
        }

        cost = tower.cost;

        if (_money - cost < 0)
        {
            return;
        }

        _money -= cost;

        _moneyText.text = "$" + _money;

        tower = Instantiate(prefab, transform.position, Quaternion.identity).GetComponent<Tower>();

        _player.StartTowerPlacement(tower);


    }

    private void HandleEnemySpawning()
    {
        if (_amountSpawned >= _spawnAmount)
        {
            return;
        }
        _spawnTimer += Time.deltaTime;
        if (_spawnTimer >= _spawnInterval)
        {
            Enemy enemy = Instantiate(_enemyPrefab, _path.points[0].position, _path.points[0].rotation).GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.Initialize(_path);

                enemy.SetHealth(enemy.health + _difficultyCurve.Evaluate(_currentRound) / 10);

                _spawnedEnemies.Add(enemy);
            }
            _amountSpawned++;
            _spawnTimer = 0;
        }
    }

    public void OnEnemyKilled(Enemy enemy)
    {
        _money += enemy.moneyReward;
        RemoveEnemy(enemy);
        _moneyText.text = "$" + _money;
    }

    public void OnEnemyReachedEnd(Enemy enemy)
    {
        RemoveEnemy(enemy);
        _enemiesReachEndCount++;
        _livesLeftText.text = (_enemyReachEndLimit - _enemiesReachEndCount).ToString();
        if (_enemiesReachEndCount >= _enemyReachEndLimit)
        {
            _canSpawn = false;
            ClearEnemies();
            onGameLost.Invoke();
            Time.timeScale = 0;
            _gameOverScreen.SetActive(true);
        }
    }

    public void RestartGame()
    {
        ClearEnemies();

        _currentRound = 1;

        _spawnTimer = 0;

        _gameOverScreen.SetActive(false);

        _canSpawn = true;

        _enemiesReachEndCount = 0;
        
        _amountSpawned = 0;

        Time.timeScale = 1;

        _money = 30;

        _moneyText.text = "$" + _money;

        _isFastForward = false;

        _mainScreen.SetActive(true);

        _roundText.text = "Round " + _currentRound;

        _livesLeftText.text = (_enemyReachEndLimit - _enemiesReachEndCount).ToString();
    }

    public void PauseAllMovement()
    {
        for (int i = 0; i < _spawnedEnemies.Count; i++)
        {
            _spawnedEnemies[i].SetIsMoving(false);
        }
    }

    public void RemoveEnemy(Enemy enemy)
    {
        _spawnedEnemies.Remove(enemy);

        Destroy(enemy.gameObject);

        if (_spawnedEnemies.Count == 0 && _spawnAmount >= _amountSpawned)
        {
            onRoundEnd.Invoke();
            NextRound();
            onRoundStart.Invoke();
        }
    }

    public void NextRound()
    {
        ClearEnemies();
        _spawnTimer = 0;
        _amountSpawned = 0;
        _currentRound++;

        _spawnAmount = (int)_difficultyCurve.Evaluate(_currentRound);

        _roundText.text = "Round " + _currentRound;
    }

    public void ClearEnemies()
    {
        for (int i = _spawnedEnemies.Count - 1; i >= 0; i--)
        {
            if (_spawnedEnemies[i] != null)
            {
                Destroy(_spawnedEnemies[i].gameObject);
            }
        }
        _spawnedEnemies.Clear();
    }

    public void ToggleFastForward()
    {
        _isFastForward = !_isFastForward;

        if (_isFastForward)
        {
            Time.timeScale = (float)_fastForwardSpeed;
        }
        else
        {
            Time.timeScale = 1;
        }
    }

    private void Update()
    {
        if (_canSpawn)
        {
            HandleEnemySpawning();
        }
    }


    private static GameManager _instance;
    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<GameManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("GameManager");
                    _instance = go.AddComponent<GameManager>();
                }
            }
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }

        _roundText.text = "Round " + _currentRound;
        _moneyText.text = "$" + _money;
        _livesLeftText.text = (_enemyReachEndLimit - _enemiesReachEndCount).ToString();
    }
}