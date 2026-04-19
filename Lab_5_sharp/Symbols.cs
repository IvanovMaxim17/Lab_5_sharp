namespace Lab_5_csharp
{
    public class Symbols : Strings
    {
        public Symbols(string val) : base(val) { }

        public override int Length()
        {
            return value.Length;
        }

        public override int CountSymbol()
        {
            int count = 0;
            foreach (char c in value)
                if (c == '*') count++;
            return count;
        }
    }
}
