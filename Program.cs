namespace Basics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введіть текст:");
            string text = Console.ReadLine();

            string result = "";
            for (int i = 0; i < text.Length; i++)
            {
                int position = i + 1; // позиції рахуємо з 1 (пробіли теж символи)

                // Спочатку перевіряємо 15, бо воно ділиться і на 3, і на 5
                if (position % 15 == 0)
                {
                    result += '?';
                }
                else if (position % 5 == 0)
                {
                    result += '9';
                }
                else if (position % 3 == 0)
                {
                    result += 'X';
                }
                else
                {
                    result += text[i];
                }
            }

            Console.WriteLine("Результат: " + result);
        }
    }
}
