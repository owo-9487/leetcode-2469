namespace leetcode_2469
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("輸入攝氏溫度");
            int c = Console.Read();

            Console.Write("當攝氏溫度為" + c + "度時\n");
            Console.Write("K氏溫度Kelvin = " + ConvertTemperature(c)[0] + "\n" + "華氏溫度Fahrenheit = " + ConvertTemperature(c)[1]);
            Console.Read();

            double[] ConvertTemperature(double celsius)
            {
                double kelvin = celsius + 273.15;
                double fahrenheit = celsius * 1.80 + 32.00;
                return [kelvin, fahrenheit];
            }
        }
    }
}
