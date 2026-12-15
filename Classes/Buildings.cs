namespace DZ11
{
    public class Buildings
    {
        private Building[] buildings = new Building[10];
        public Buildings()
        {
            for (int i = 0; i < buildings.Length; i++)
            {
                buildings[i] = new Building();
            }
        }
        public Building this[int num]
        {
            get
            {
                if (num < 1 || num > 10)
                {
                    throw new IndexOutOfRangeException("Неверный номер здания");
                }
                return buildings[num - 1];
            }
        }
    }
}
