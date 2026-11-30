// // // // // // // // // // // Шаг 1
// // // // // // // // // // string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт" };

// // // // // // // // // // for (int i = 0; i < days.Length; i++) {
// // // // // // // // // //     Console.WriteLine($"{i}: {days[i]}");
// // // // // // // // // // }

// // // // // // // // // // Задание 1.1
// // // // // // // // // string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };

// // // // // // // // // for (int i = days.Length - 1; i >= 0; i--) {
// // // // // // // // //     Console.WriteLine($"{i}: {days[i]}");
// // // // // // // // // }

// // // // // // // // // // Задание 1.2
// // // // // // // // // double[] temps = { -5.5, -2.0, 0.0, 3.2, 7.8, 10.1, 4.4 };

// // // // // // // // // foreach (double t in temps) {
// // // // // // // // //     Console.Write(t + " ");
// // // // // // // // // }

// // // // // // // // // шаг 2
// // // // // // // // int[] marks = { 5, 4, 3, 5, 4 };
// // // // // // // // int sum = 0;

// // // // // // // // foreach (int mark in marks) {
// // // // // // // //     sum += mark;
// // // // // // // // }

// // // // // // // // double average = (double)sum / marks.Length;
// // // // // // // // Console.WriteLine($"Сумма: {sum}, среднее: {average}");


// // // // // // // // Задание 2
// // // // // // // int[] prices = { 120, 45, 300, 80, 15, 210 };
// // // // // // // int sum = 0;
// // // // // // // int count = 0;

// // // // // // // foreach (int price in prices) {
// // // // // // //     sum += price;
// // // // // // //     if (price > 100) {
// // // // // // //         count++;
// // // // // // //     }
// // // // // // // }

// // // // // // // double average = (double)sum / prices.Length;
// // // // // // // Console.WriteLine($"Сумма: {sum}, среднее: {average}, дороже 100: {count}");

// // // // // // // Шаг 3
// // // // // // int[] numbers = { 7, -2, 15, 4, 9 };
// // // // // // int max = numbers[0];

// // // // // // for (int i = 1; i < numbers.Length; i++) {
// // // // // //     if (numbers[i] > max) {
// // // // // //         max = numbers[i];
// // // // // //     }
// // // // // // }

// // // // // // Console.WriteLine($"Максимум: {max}");


// // // // // // Задание 3
// // // // // int[] prices = { 120, 45, 300, 80, 15, 210 };

// // // // // int min = prices[0];
// // // // // int maxIndex = 0;

// // // // // for (int i = 1; i < prices.Length; i++) {
// // // // //     if (prices[i] < min) {
// // // // //         min = prices[i];
// // // // //     }
// // // // //     if (prices[i] > prices[maxIndex]) {
// // // // //         maxIndex = i;
// // // // //     }
// // // // // }

// // // // // Console.WriteLine($"Минимум: {min}, индекс самого дорогого: {maxIndex}");

// // // // // Шаг 4
// // // // int[] numbers = { 1, 2, 3, 4, 5 };

// // // // for (int i = 0; i < numbers.Length; i++) {
// // // //     numbers[i] = numbers[i] * 2;
// // // // }

// // // // foreach (int n in numbers) {
// // // //     Console.Write(n + " ");
// // // // }

// // // // Задание 4
// // // int[] balance = { 100, -50, 20, -5, 0, 75 };

// // // for (int i = 0; i < balance.Length; i++) {
// // //     if (balance[i] < 0) {
// // //         balance[i] = 0;
// // //     }
// // // }

// // // foreach (int b in balance) {
// // //     Console.Write(b + " ");
// // // }


// // // Задание 5
// // int[] number = new int[5];
// // int Count = 0;

// // Console.WriteLine("Введите 5 целых чисел:");
// // for (int i = 0; i < number.Length; i++) {
// //     number[i] = int.Parse(Console.ReadLine());
// //     if (number[i] % 2 == 0) {
// //         Count++;
// //     }
// // }

// // Console.Write("Массив в обратном порядке: ");
// // for (int i = number.Length - 1; i >= 0; i--) {
// //     Console.Write(number[i] + " ");
// // }
// // Console.WriteLine($"\nЧётных чисел: {Count}");

// // // Задание 6
// // string[] names = { "Анна", "Игорь", "Мария", "Олег", "Ольга" };

// // Console.Write("Введите имя для поиска: ");
// // string Name = Console.ReadLine();

// // int Index = -1;
// // for (int i = 0; i < names.Length; i++) {
// //     if (names[i] == Name) {
// //         Index = i;
// //         break;
// //     }
// // }

// // if (Index != -1) {
// //     Console.WriteLine($"Имя найдено на позиции: {Index}");
// // } else {
// //     Console.WriteLine("Не найдено");
// // }


// // Итоговая задача
// int[] grades = { 5, 4, 3, 5, 4, 5, 2, 4 };
// int sum = 0;
// int min = grades[0];
// int max = grades[0];
// int Twos = 0;
// int Fives = 0;

// Console.Write("Оценки: ");
// foreach (int grade in grades) {
//     Console.Write(grade + " ");
// }
// Console.WriteLine();
// for (int i = 0; i < grades.Length; i++) {
//     sum += grades[i];
    
//     if (grades[i] < min) {
//         min = grades[i];
//     }
//     if (grades[i] > max) {
//         max = grades[i];
//     }
    
//     if (grades[i] == 2) {
//         Twos++;
//     }
//     if (grades[i] == 5) {
//         Fives++;
//     }
// }
// double average = (double)sum / grades.Length;
// Console.WriteLine($"Средняя оценка: {average}");
// Console.WriteLine($"Наибольшая: {max}, наименьшая: {min}");
// Console.WriteLine($"Двоек: {Twos}, пятерок: {Fives}");

// if (average >= 4.5) {
//     Console.WriteLine("Отличник");
// } else if (average >= 3.5) {
//     Console.WriteLine("Хорошист");
// } else {
//     Console.WriteLine("Есть над чем поработать");
// }


// Дополнительное задание
int[] arr = { 1, 2, 3, 4, 5, 6 };

for (int i = 0; i < arr.Length / 2; i++) {
    int temp = arr[i];
    arr[i] = arr[arr.Length - 1 - i];
    arr[arr.Length - 1 - i] = temp;
}
foreach (int n in arr) {
    Console.Write(n + " ");
}