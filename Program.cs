//Task1.

// List<int> list1 = new List<int> { 1, 2, 3, 4, 5 };
// int index = list1.LastIndexOf(5);
// System.Console.WriteLine(index);

//Task2.

// List<int> list2 = new List<int> { 2, 3, 5 };
// bool result = list2.All(x => list1.Contains(x));
// Console.WriteLine(result); 

//Task3.

// List<int> list1 = new List<int> { 1, 2, 3, 4, 5 };

// int reverse = list1.Reverse();
// System.Console.WriteLine(reverse);

//Task4.

// List<int> list1 = new List<int> { 1, 2, 3, 4, 5 };

// if (list1.Count == 0)
// {
//     System.Console.WriteLine("pusto");
// }
// else
// {
//     System.Console.WriteLine("ne pusto");
// }

//Task5.

// List<int> numbers = new List<int> { 10, 20, 30, 40, 50 };

// List<int> subList = numbers.GetRange(1, 3);

// foreach (var item in subList)
// {
//     Console.Write(item + " ");
// }

//Task6.

// List<int> list = new List<int>{10,9,3,5,7,8,6};

// list.Sort();

// foreach(var n in list)
// {
//     System.Console.WriteLine(n + " ");
// }

//Task7.

// List<int> list = new List<int>{10,9,3,5,7,8,6};

// list.Clear();

// if (list.Count == 0)
// {
//     System.Console.WriteLine("Clear");
// }
// else
// {
//     System.Console.WriteLine("Not clear");
// }

//Task8.

// List<int> list = new List<int>{10,9,3,5,7,8,6};

// int mn = list.Min();
// int mx = list.Max();

// System.Console.WriteLine(mn + " " + mx);

//Task9.

// List<int> list = new List<int> { 10, 9, 3, 5, 7, 8, 6 };

// list.Remove(10);

// foreach (var n in list)
// {
//     Console.Write(n + " ");
// }