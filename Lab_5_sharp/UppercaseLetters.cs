namespace Lab_5_csharp
{
    public class UppercaseLetters : Strings
    {
        public UppercaseLetters(string val) : base(val) { }

        public override int Length()
        {
            return value.Length;
        }

        public override int CountSymbol()
        {
            int count = 0;
            foreach (char c in value)
                if (c == 'B') count++;
            return count;
        }
    }
}
