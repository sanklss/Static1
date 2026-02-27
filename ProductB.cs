namespace Static1
{
    public class ProductB
    {
        private static int s_count;

        public ProductB()
        {
            s_count++;
        }

        public static int GetCount()
        {
            return s_count;
        }
    }
}
