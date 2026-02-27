namespace Static1
{
    public class ProductC
    {
        private static int s_count;

        public ProductC()
        {
            s_count++;
        }

        public static int GetCount()
        {
            return s_count;
        }
    }
}
