using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class PlacementZone : MonoBehaviour
{
    [SerializeField] private List<Tower> _towers;
    [SerializeField] private int _limit = 3;

    public bool AddTower(Tower tower)
    {
        if (_towers.Count >= _limit) return false;

        _towers.Add(tower);

        return true;
    }
}
