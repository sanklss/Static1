namespace Static1
{
    public class ProductA
    {
        private static int s_count;

        public ProductA()
        {
            s_count++;




        }

        public static int GetCount()
        {
            return s_count;
        }
    }
}
