using System.Collections;

namespace Iterations
{
    internal class Foreach
    {
        public void RunExample() 
        {
            PrintWeekDays();
            Console.WriteLine("/////////////////////");
            PrintWorkWeekDays();
            Console.WriteLine("/////////////////////");
            PrintSimpleForeach();
        }

        void PrintWeekDays() 
        {
            var weekdays = new Weekdays();
            foreach (var day in weekdays)
            {
                Console.WriteLine(day.ToString());  
            }
        }

        void PrintWorkWeekDays()
        {
            var weekdays = new WorkWeekdays();
            foreach (var day in weekdays)
            {
                Console.WriteLine(day.ToString());
            }
        }

        void PrintSimpleForeach() 
        {
            int[] array = [1, 2, 3, 4, 5];

            foreach (int i in array)
            {
                Console.WriteLine(i);
            }

            var enumerator = array.GetEnumerator();
            while (enumerator.MoveNext())
            {
                var current = enumerator.Current;
                Console.WriteLine(current);
            }
        }
    }


    class Weekdays
    {
        protected string[] _days = ["Monday", "Tuesday", "Wensday", "Thursday", 
            "Friday", "Saturday", "Sunday"];

        public IEnumerator<string> GetEnumerator()
        {
            return new WeekdayEnumerator(_days);
        }

        public string[] GetDays() => _days;
    }

    class WorkWeekdays : Weekdays
    {
        public IEnumerator<string> GetEnumerator()
        {
            return new WorkWeekdayEnumerator(_days);
        }
    }

    class HolidayWeekdays : Weekdays
    {
        public IEnumerator<string> GetEnumerator()
        {
            return new HolidayWeekdayEnumerator(_days);
        }
    }


    class WeekdayEnumerator : IEnumerator<string>
    {
        private readonly string[] days;
        private int position = -1;


        public WeekdayEnumerator(string[] days) 
        {
            this.days = days;
        }

        public string Current 
        {
            get 
            { 
                if (position == -1 || position > days.Length)
                    throw new IndexOutOfRangeException();

                return days[position];
            }
        }


        public bool MoveNext()
        {
            position++;

            if (position >= days.Length)
                return false;

            return true;
        }

        public void Reset() => position = -1;

        object IEnumerator.Current => Current;

        public void Dispose()
        {
        }
    }

    class WorkWeekdayEnumerator : IEnumerator<string>
    {
        private readonly string[] days;
        private int position = -1;

        public WorkWeekdayEnumerator(string[] days)
        {
            this.days = days;
        }

        public string Current
        {
            get
            {
                if (position == -1 || position > days.Length)
                    throw new IndexOutOfRangeException();

                return days[position];
            }
        }

        public bool MoveNext()
        {
            position++;

            if (position >= days.Length || position > 4)
                return false;

            return true;
        }

        public void Reset() => position = -1;

        object IEnumerator.Current => Current;

        public void Dispose()
        {
        }
    }

    class HolidayWeekdayEnumerator : IEnumerator<string>
    {
        private readonly string[] days;
        private int position = 4;

        public HolidayWeekdayEnumerator(string[] days)
        {
            this.days = days;
        }

        public string Current
        {
            get
            {
                if (position == -1 || position > days.Length)
                    throw new IndexOutOfRangeException();

                return days[position];
            }
        }

        public bool MoveNext()
        {
            position++;

            if (position >= days.Length)
                return false;

            return true;
        }

        public void Reset() => position = 4;

        object IEnumerator.Current => Current;

        public void Dispose()
        {
        }
    }
}
