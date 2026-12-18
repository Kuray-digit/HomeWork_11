
using System;

namespace Program.Classes
{
    public class Buildings
    {
        private readonly Building[] buildings = new Building[10];

        private int count = 0;

        public Building this[int index]
        {
            get
            {
                if (index < 0 || index >= count)
                {
                    throw new ArgumentOutOfRangeException(nameof(index));
                }

                return buildings[index];
            }
        }

        public void Add(Building building)
        {
            if (count >= buildings.Length)
            {
                throw new InvalidOperationException(
                    "Нельзя добавить больше 10 зданий.");
            }

            buildings[count] = building;
            count++;
        }

        // Количество добавленных зданий
        public int Count => count;
    }
}
