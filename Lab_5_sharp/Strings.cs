namespace Lab_5_csharp
{
    public class Strings
    {
        protected string value;

        public Strings(string val)
        {
            value = val;
        }

        public string Value
        {
            get { return value; }
        }

        public virtual int Length()
        {
            return value.Length;
        }

        public virtual int CountSymbol()
        {
            int count = 0;
            foreach (char c in value)
                if (c == 'a') count++;
            return count;
        }
    }
}
