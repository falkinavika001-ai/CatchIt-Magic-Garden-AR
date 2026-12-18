
using UnityEngine;

public class CatchItFallingItem : MonoBehaviour
{
    public int Points { get; private set; }
    public bool IsBad { get; private set; }

    private float fallSpeed;

    public void Setup(int fruitType, float speed)
    {
        fallSpeed = speed;

        // Индекс 4 — гнилое яблоко.
        IsBad = fruitType == 4;

        // Начисление очков в соответствии с дизайн-документом.
        switch (fruitType)
        {
            case 0: // Красное яблоко
                Points = 1;
                break;

            case 1: // Груша
                Points = 2;
                break;

            case 2: // Банан
                Points = 3;
                break;

            case 3: // Апельсин
                Points = 2;
                break;

            case 5: // Золотое яблоко
                Points = 5;
                break;

            default:
                Points = 0;
                break;
        }
    }

    private void Update()
    {
        transform.position +=
            Vector3.down * fallSpeed * Time.deltaTime;

        if (transform.position.y < -6f)
            Destroy(gameObject);
    }
}
