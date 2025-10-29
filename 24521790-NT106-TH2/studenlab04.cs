using System;

namespace _24521790_NT106_TH2
{
    [Serializable]
    public class Student
    {
        public string Name { get; set; }
        public int ID { get; set; }
        public string Phone { get; set; }
        public float Course1 { get; set; }
        public float Course2 { get; set; }
        public float Course3 { get; set; }
        public float Average { get; set; }

        public void CalculateAverage()
        {
            Average = (Course1 + Course2 + Course3) / 3;
        }
    }
}
