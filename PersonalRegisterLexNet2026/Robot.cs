namespace PersonalRegisterLexNet2026
{
    internal class Robot
    {

        //Struktur på en klass
        //1. Privata fält
        //2. Publika properties
        //3. Konstruktorer
        //4. Methoder

        //Privata fält
        private string _name;

        private int _age;

        //Publika properties
        //Lite extra funktionalitet här, om vi sätter ett värde under 0 så sätts det automatiskt till 0.
        //Snippet propfull skapar en property med ett bakomliggande fält
        public int Age
        {
            get { return _age; }
            set
            {
                if (value < 0)
                    _age = 0;
                else
                _age = value;
            }
        }        

        //Autoproperty, om man inte behöver ha validering eller liknande direkt i propertyn.
        //Snippet prop
        //Inget set i detta fallet innebär att det inte går att sätta värdet utanför konstruktorn.
        //Hade vi haft en privat set hade det gått att sätta i klassen men inte utanför

        public int Salary { get; }


        //Konstruktor
        //Snippet ctor
        //Fyller alla nya instanser med datan som anges vid skapandet av instansen. 
        public Robot(string name, int age, int salary)
        {
            _name = name;
            Age = age;
            Salary = salary; 
        }
        //Metoder
        //För att hämta och sätta värden av privata fält i detta fallet
        public string GetName()
        {
            return _name;
        }
        public void SetName(string name)
        {
            //Validation
            _name = name;
        }

        public void SetSalary(int salary)
        {
            //Salary = salary; 
        }
    }
}