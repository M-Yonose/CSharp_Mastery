using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace AsyncExample
{
    public class BubbleSort<T>
    {
        public event Action<T[]> OnSortComplete;
        public T[] Items { get; private set; }

        public BubbleSort(T[] arr)
        {
            Items = arr;
        }
        public async Task Sort(Func<T, T, bool> c)
        {
            await Task.Run(() =>
            {
                T temp;
                bool swapped;
                for (int i = 0; i < Items.Length - 1; i++)
                {
                    swapped = false;
                    for (int j = 0; j < Items.Length; j++)
                    {
                        if (c(Items[j], Items[i]))
                        {
                            temp = Items[j];
                            Items[j] = Items[j + 1];
                            Items[j + 1] = temp;
                            swapped = true;
                        }

                    }

                    if (swapped == false)
                        break;
                }
                OnSortComplete?.Invoke(Items);
            });
        }
    }
}
