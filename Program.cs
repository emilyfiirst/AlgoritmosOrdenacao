class AlgoritmosOrdenacao {
    static void InsertionSort(int[] array)
    {
        int n = array.Length;

        // Percorre o array a partir do segundo elemento
        for (int i = 1; i < n; i++)
        {
            int chave = array[i];  // Elemento atual a ser inserido
            int j = i - 1;

            // Move os elementos maiores que a chave uma posição à frente
            while (j >= 0 && array[j] > chave)
            {
                array[j + 1] = array[j];
                j--;
            }

            // Insere a chave na posição correta
            array[j + 1] = chave;

        }
    }

    static void SelecionSort(int[] arr)
    {
        int n = arr.Length;

        // Percorre todo o array
        for (int i = 0; i < n - 1; i++)
        {
            // Encontra o índice do menor elemento na parte não ordenada
            int minIndex = i;
            for (int j = i + 1; j < n; j++)
            {
                if (arr[j] < arr[minIndex])
                {
                    minIndex = j;
                }
            }

            // Troca o elemento mínimo com o primeiro elemento não ordenado
            if (minIndex != i)
            {
                int temp = arr[i];
                arr[i] = arr[minIndex];
                arr[minIndex] = temp;
            }
        }
    }

    static void BubbleSort(int[] array)
    {
        int n = array.Length;

        for (int i = 0; i < n - 1; i++)
        {
            bool houveTroca = false; // verificação para casa O(N)

            for (int j = 0; j < n - i - 1; j++)
            {

                if (array[j] > array[j + 1])
                {
                    // swap
                    int temp = array[j];
                    array[j] = array[j + 1];
                    array[j + 1] = temp;

                    houveTroca = true;
                }
            }


            if (!houveTroca)
                break;
        }
    }


    static void Main(string[] args)
    {
        int[] exemploBubbleSort = { 64, 34, 25, 12, 22, 11, 90 };
        int[] exemploSelecionSort = { 64, 34, 25, 12, 22, 11, 90 };
        int[] exemploInserionSort = { 64, 34, 25, 12, 22, 11, 90 };

        Console.WriteLine("Array original:");
        Console.WriteLine(string.Join(", ", exemploBubbleSort));

        Console.WriteLine("BubbleSort:");
        BubbleSort(exemploBubbleSort);
        Console.WriteLine(string.Join(", ", exemploBubbleSort));

        Console.WriteLine("SelecionSort:");
        SelecionSort(exemploSelecionSort);
        Console.WriteLine(string.Join(", ", exemploSelecionSort));

        Console.WriteLine("InsertionSrot:");
        InsertionSort(exemploInserionSort);
        Console.WriteLine(string.Join(", ", exemploInserionSort));

        Console.ReadKey();

    }
}


