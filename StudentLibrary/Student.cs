namespace StudentLibrary
{
    class Student
    {
        private int id;
        private string name;
        private int age;
        private int studentCount = 0;

        public int Id
        {
            get { return id; }
            private set { id = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Age
        {
            get { return age; }
            set { age = value; }
        }

        public int StudentCount
        {
            get { return studentCount; }
            private set { studentCount = value; }
        }
    }
}
