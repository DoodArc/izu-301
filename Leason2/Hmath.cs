using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Leason2
{
    internal class Hmath: Leason1.Mmath
    {
       public int[] getArray()
        {
            Console.Write("Введите длину массива: ");
            int count;
            try
            {
                count = Convert.ToInt32(Console.ReadLine());
            }
            catch
            {
                return getArray();
            }
            if (count <= 0)
            {
                return getArray();
            }
            var array = new int[count];
            for (int i = 0; i < Convert.ToInt32(count); i++)
            {
                Console.WriteLine($"Заполните число {i + 1}: ");
                array[i] = Convert.ToInt32(Console.ReadLine());
            }
            return array;
        }
    }
}
