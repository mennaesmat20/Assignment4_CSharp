namespace Assignment_4_C_
{
    internal class Circle_Calculator
    {
        public static void CircleCalculator(double radius , out double area , out double circumference)
        {
            area = 3.14 * radius * radius;
            circumference = 2 * 3.14 * radius;
        }
    }
}
