using UnityEngine;

public class Crystal : MonoBehaviour
{
    [SerializeField] private GameObject _collectEffectPrefab;

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Collector collector))
        {
            // Создаем вспышку искр в точке сбора
            if (_collectEffectPrefab != null)
            {
                Instantiate(_collectEffectPrefab, transform.position, Quaternion.identity);
            }

            collector.AddCrystal();
            Destroy(gameObject); // Кристалл исчезает
        }
    }
}