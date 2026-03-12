
//Task1
// int FindMid(int a, int b, int c)
// {
//     if( a > b && a < c ||  a < b && a > c )
//     {
//         return a;
//     }
//     if( b > a && b < c ||  b < a && b > c )
//     {
//         return b;
//     }
//     if( c > b && c < a ||  c < b && c > a )
//     {
//         return c;
//     }
//     return 0;
// }
// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// int c = Convert.ToInt32(Console.ReadLine());

// System.Console.WriteLine(FindMid(a,b,c));

//Task2
// string  Digits(int a,int b)
// {
//     if(a > 0 && b > 0 || a < 0 && b < 0)
//     {
//        return "True"; 
//     }
//     else
//     {
//         return "False";
//     }

// }
// int a =Convert.ToInt32(Console.ReadLine());
// int b =Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(Digits(a,b));

// Task3
// int a = Convert.ToInt32(Console.ReadLine());
// int size = 0;


// for (int i = a; i > 0; i /= 10)
// {
//     size++;
// }
// int mid = size / 2;
// for (int i = 0; i <= mid; i++)
// {
//     a /= 10;
// }
// System.Console.WriteLine(a % 10);


//Task4

// bool IsPalindrom(string str, int start, int end) // 1   3
// {
//     if (start >= end)
//     {
//         return true;
//     }

//     else if (str[start] != str[end]) //
//     {
//         return false;
//     }

//     return IsPalindrom(str, start+1, end-1);
// }

// string text = "RADRR";
// bool result = IsPalindrom(text, 0, text.Length - 1);

// if (result)
// {
//     System.Console.WriteLine("Palindrom");
// }
// else
// {
//     System.Console.WriteLine("Nor palindrom");
// }



//Task5
// int Digits(int a)
// {
//     if(a < 10 && a >=0)
//     {
//         return a;
//     }
//     if(a < 0)
//     {
//         a = -a;
//     }
//     return (a % 10 ) + Digits(a / 10);
// }
// int a = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(Digits(a));


//Task6
//  void ReturnStr(string a, int end)
//  {
//      if(end == -1) return;
//      Console.Write(a[end]);
//      ReturnStr(a, end-1);
//  }
//  string text = "";
//  ReturnStr(text, text.Length-1);


