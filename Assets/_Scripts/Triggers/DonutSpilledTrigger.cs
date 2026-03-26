using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DonutSpilledTrigger : MonoBehaviour
{
    public DonutSpilledTriggerEnter donutSpilledTriggerEnter;

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Collectible collectible))
        {
            donutSpilledTriggerEnter?.Invoke(collectible);
        }
    }
}

[System.Serializable]
public class DonutSpilledTriggerEnter : UnityEvent<Collectible>
{

}
