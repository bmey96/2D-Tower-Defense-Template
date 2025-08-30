using UnityEngine;

public class Player : MonoBehaviour
{

    [SerializeField] private Tower _towerInstance;

    
    public bool IsHoldingTower()
    {
        return _towerInstance != null;
    }

    public bool StartTowerPlacement(Tower tower)
    {
        if (_towerInstance != null) return false;

        _towerInstance = tower;

        _towerInstance.SetCanTarget(false);

        return true;
    }

    private void HandleTowerPlacement()
    {
        if(_towerInstance != null)
        {
            Vector2 mouseScreen = Input.mousePosition;

            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(mouseScreen);

            mouseWorld.z = 0;

            _towerInstance.transform.position = mouseWorld;

            if (Input.GetMouseButton(0))
            {
                bool isPlacementAllowed = _towerInstance.Place(mouseWorld);

                if (isPlacementAllowed)
                {
                    _towerInstance.SetCanTarget(true);

                    _towerInstance = null;
                }
            }
            else if (Input.GetMouseButton(1))
            {
                GameManager.Instance.RefundTower(_towerInstance);

                _towerInstance = null;
            }
        }
    }

    private void Start()
    {

    }

    private void Update()
    {
        HandleTowerPlacement();
    }
}
