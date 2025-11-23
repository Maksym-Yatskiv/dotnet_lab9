using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab9
{
    public class PrintingHouse : IPrint
    {
        public event Action<string> MessageGenerated;

        public string Printing(int i)
        {
            return $"Друк тиражу завершений на {i * 10}%";
        }

        public async Task PrintingHouse_Event()
        {
            MessageGenerated?.Invoke("Друкарня: Почато друк тиражу.");
            for (int i = 1; i < 10; i++)
            {
                MessageGenerated?.Invoke(Printing(i));
                await Task.Delay(1000);
            }
            MessageGenerated?.Invoke("Друкарня: Друк тиражу завершено!");
        }
    }
}
