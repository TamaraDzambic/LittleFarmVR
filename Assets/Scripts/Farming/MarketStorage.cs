
using UnityEngine;

public class MarketStorage : MonoBehaviour
{
    public int Carrots { get; private set; }
    public int Tomatoes { get; private set; }
    public int Onions { get; private set; }

    public int Total => Carrots + Tomatoes + Onions;

    public void Add(CropType crop)
    {
        switch (crop)
        {
            case CropType.Carrot:
                Carrots++;
                break;

            case CropType.Tomato:
                Tomatoes++;
                break;

            case CropType.Onion:
                Onions++;
                break;
        }

        Debug.Log(
            $"Market storage: Carrot {Carrots}, " +
            $"Tomato {Tomatoes}, Onion {Onions}"
        );
    }
}
