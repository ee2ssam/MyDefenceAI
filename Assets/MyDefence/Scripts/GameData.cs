using UnityEngine;

public static class GameData
{
    public static int money = 400;

    public static bool UseMoney(int amount)
    {
        if (amount < 0)
        {
            Debug.LogWarning("Money usage amount cannot be negative.");
            return false;
        }

        if (!CheckMoney(amount))
        {
            return false;
        }

        money -= amount;
        return true;
    }

    public static bool AddMoney(int amount)
    {
        if (amount < 0)
        {
            Debug.LogWarning("Money addition amount cannot be negative.");
            return false;
        }

        if (money > int.MaxValue - amount)
        {
            Debug.LogWarning("Money balance cannot exceed the maximum integer value.");
            return false;
        }

        money += amount;
        return true;
    }

    public static bool CheckMoney(int amount)
    {
        return amount >= 0 && money >= amount;
    }
}
