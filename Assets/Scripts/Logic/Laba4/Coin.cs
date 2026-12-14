using System;
using UnityEngine;

public sealed class Coin : MonoBehaviour
{
    [SerializeField] private float _lifetime = 3f;

    private CoinPool _pool;
    private Vector3 _velocity;
    private float _timer;

    public int Value { get; private set; }

    public void SetPool(CoinPool pool) => _pool = pool;

    public void Spawn(int value, Vector3 position, Vector3 velocity)
    {
        Value = value;
        _timer = 0f;
        transform.position = position;
        _velocity = velocity;
        gameObject.SetActive(true);
    }

    private void Update()
    {
        transform.position += _velocity * Time.deltaTime;
        _timer += Time.deltaTime;
        if (_timer >= _lifetime) Collect();
    }

    public void Collect()
    {
        if (_pool != null) _pool.Return(this);
        else Destroy(gameObject);
    }

    public void ResetState()
    {
        Value = 0;
        _velocity = Vector3.zero;
        _timer = 0f;
        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;
    }
}