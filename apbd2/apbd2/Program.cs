static double CalculateAvarage(int[] values)
{
    double avarage = 0;
    for (int i = 0; i < values.Length; i++)
    {
        avarage += values[i];
    }

    avarage /= values.Length;
    return avarage;
}

