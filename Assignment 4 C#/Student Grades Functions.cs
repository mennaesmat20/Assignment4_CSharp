namespace Assignment_4_C_
{
    internal class Student_Grades_Functions
    {
        public static Student_Grade_Enums GetGrade(int grade)
        {
            if (grade >= 90)
            {
                return Student_Grade_Enums.A;
            }
            else if (grade >= 80)
            {
                return Student_Grade_Enums.B;
            }
            else if (grade >= 70)
            {
                return Student_Grade_Enums.C;
            }
            else if (grade >= 60)
            {
                return Student_Grade_Enums.D;
            }
            else
            {
                return Student_Grade_Enums.F;
            }
        }

        public static double CalculateAverage(int[] grades)
        {
            int sum = 0;
            foreach (int grade in grades)
            {
                sum += grade;
            }
            return (double)sum / grades.Length;
        }
        public static void GetMinMax(int[] grades , out int min , out int max)
        {
            min = int.MaxValue;
            max = int.MinValue;
            for (int i = 0; i < grades.Length; i++)
            {
                if (grades[i] < min)
                {
                    min = grades[i];
                }
                if (grades[i] > max)
                {
                    max = grades[i];
                }
            }
        }

    }
}
