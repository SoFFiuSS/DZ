//object[] array = {
//    "check, 1,2,5, "hello",0};
//зробити сортування
//спочатку цифри, потім слова
//зробити сортування
//int[] array = { 5, 3, 8, 4, 2, 0 };
//    зробити алгоритм поліндром для слова
//    level


object[] arr = { "check", 1, 2, 5, "hello", 0 };
foreach (var text in arr)
{
    if (text is string) Console.Write(text + " ");
}
Console.WriteLine();
foreach (object text in arr)
{
    if (text is int) Console.Write(text + " ");
}

int[] array = { 5, 3, 8, 4, 2, 0 };
for (int i = 0; i < arr.Length; i++)
{
    for (int j = 0; j < arr.Length - 1; j++)
    {
        if (array[j] > array[j + 1])
        {
            int temp = array[j];
            arr[j] = arr[j + 1];

            arr[j + 1] = temp;
        }
    }
}
Console.Write(string.Join(" ", arr));