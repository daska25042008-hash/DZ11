namespace DZ11
{
    [BuildingDeveloperInfo("Даша", "Казанский федеральный университет")]
    public class Building
    {
        private static int count = 0;
        private int num;
        private double height;
        private int floors;
        private int flats;
        private int doors;
        private static int NextNum()
        {
            count++;
            return count;
        }
        public Building()
        {
            num = NextNum();
        }
        public int Num
        {
            get { return num; }
        }
        public double Height
        {
            get { return height; }
            set { height = value; }
        }
        public int Floors
        {
            get { return floors; }
            set { floors = value; }
        }
        public int Flats
        {
            get { return flats; }
            set { flats = value; }
        }
        public int Doors
        {
            get { return doors; }
            set { doors = value; }
        }
        public double GetFloorHeight()
        {
            return height / floors;
        }
        public int GetFlatsInDoor()
        {
            return flats / doors;
        }
        public int GetFlatsOnFloor()
        {
            return flats / floors;
        }
        public int GetFlatsOnFloorInDoor()
        {
            return flats / (floors * doors);
        }
    }
}
