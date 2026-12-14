using NUnit.Framework;
using UnityEngine;

public class CoinPoolTests
{
    private Coin _prefab;

    [SetUp]
    public void Setup()
    {
        var go = new GameObject("CoinPrefab");
        _prefab = go.AddComponent<Coin>();
        go.SetActive(false);
    }

    [Test]
    public void ReusedCoin_IsReset()
    {
        var pool = new CoinPool(_prefab, 1, null);
        var c1 = pool.Get();
        c1.Spawn(10, new Vector3(5, 5, 5), Vector3.one);
        pool.Return(c1);

        var c2 = pool.Get();

        Assert.AreSame(c1, c2, "Пул должен вернуть тот же объект");
        Assert.AreEqual(0, c2.Value);
        Assert.AreEqual(Vector3.zero, c2.transform.position);
    }
}