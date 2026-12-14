using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class CoinSpawnerScene : MonoBehaviour
{
    [Header("ѕрефаб")]
    [SerializeField] private Coin _coinPrefab;
    [SerializeField] private Transform _parent;

    [Header("ѕул")]
    [SerializeField] private bool _usePool = true;
    [SerializeField] private int _prewarm = 200;

    [Header("UI")]
    [SerializeField] private Button _spawnButton;
    [SerializeField] private Text _counterText;

    [Header("ѕараметры сценари€")]
    [SerializeField] private int _coinsPerClick = 200;

    private CoinPool _pool;
    private int _aliveCount;

    private void Awake()
    {
        if (_usePool)
        {
            _pool = new CoinPool(_coinPrefab, _prewarm, _parent);
        }
        _spawnButton.onClick.AddListener(OnSpawn);
    }

    private void OnSpawn()
    {
        for (int i = 0; i < _coinsPerClick; i++)
        {
            var pos = new Vector3(UnityEngine.Random.Range(-5f, 5f), 3f, UnityEngine.Random.Range(-5f, 5f));
            var vel = new Vector3(UnityEngine.Random.Range(-1f, 1f), 0f, UnityEngine.Random.Range(-1f, 1f));

            Coin c;
            if (_usePool)
            {
                c = _pool.Get();
                c.SetPool(_pool);
            }
            else
            {
                c = Instantiate(_coinPrefab, _parent);   // без пула Ч жЄсткий Instantiate
                c.SetPool(null);
                // без пула монета при Collect() просто исчезает:
                // в демо-режиме без пула Destroy сделает сама Unity после lifetime
            }
            c.Spawn(1, pos, vel);
            _aliveCount++;
        }
        UpdateCounter();
    }

    private void UpdateCounter()
    {
        // счЄтчик живых Ч груба€ оценка, дл€ нагл€дности
        int alive = 0;
        if (_parent != null)
            foreach (Transform t in _parent)
                if (t.gameObject.activeSelf) alive++;
        _counterText.text = $"јктивных монет: {alive}";
    }

    private void Update() => UpdateCounter();
}