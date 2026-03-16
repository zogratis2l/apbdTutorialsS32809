
public class Calculations {

    static double CalculateAvarage(int[] values)
    {
        double sum = 0;
        for (int i = 0; i < values.Length; i++)
        {
            sum += values[i];
        }

        return sum / values.Length;
        
        public static int CalculateMax(int[] values)
        {
            int max = values[0];

            foreach (int value in values)
            {
                Console.WriteLine(v);
                if (value > max)
                    max = value;

            }

            return max;
        }

        public static int CalculateMin(int[] values)
        {
            int min = values[0];

            foreach (int v in values)
            {
                if (v < min)
                    min = v;
            }
        }

        return min;
    }