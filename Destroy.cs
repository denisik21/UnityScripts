using UnityEngine;

public class Destroy : MonoBehaviour
{
    // Метод Start вызывается один раз в начале игры
    void Start()
    {
        // Уничтожаем объект, к которому прикреплён данный скрипт
        Destroy(gameObject);
    }
}