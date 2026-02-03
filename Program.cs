using System;
#region problem01
//class program
//{
//    static void Main()
//    {
//        int[] arr1 = new int[3];             //new int[]
//        arr1[0] = 1; arr1[1] = 2; arr1[2] = 3;

//        int[] arr2 = { 4, 5, 6 };            //initializar list

//        int[] arr3 = new int[] { 7, 8, 9 };  //SUGER

//        for (int i = 0; i < arr1.Length; i++)
//        {
//            Console.WriteLine(arr1[i]);
//        }
//        for (int i = 0; i < arr2.Length; i++)
//        {
//            Console.WriteLine(arr2[i]);
//        }
//        for (int i = 0; i < arr3.Length; i++)
//        { 
//            Console.WriteLine(arr3[i]);
//        }
//    }
//} 

//Question01
//int = 0
//double = 0.0
//bool = true
//refe type = null
#endregion
#region problem02
//int[] arr1 = new int[] {1, 2, 3 };
//int[] shallow = arr1;
//shallow[0] = 101;
//Console.WriteLine(arr1[0]);

//int[] deep  = (int[]) arr1.Clone();
//deep[1] = 201;
//Console.WriteLine(arr1[1]);

////question02
////clone بيعمل نسخه جديده
////copy بينسخ القيم 
#endregion
#region problem03
//int[,] grades = new int[3, 3];
//for (int i = 0; i < 3; i++)
//{
//    for (int j = 0; j < 3; j++)
//    {
//        Console.WriteLine($"student {i+1} , student {j+1} : ");
//        grades[i, j] = int.Parse(Console.ReadLine());
//    }
//}
//Console.WriteLine(grades);
//for (int i = 0; i < 3; i++)
//{
//        Console.WriteLine($"student {i + 1} : ");
//    for (int j = 0; j < 3; j++)
//    { 
//        Console.WriteLine(grades[i,j] + " ");
//        Console.WriteLine();
//    }
//}
////question03 
////Length = إجمالي عدد العناصر (rows × columns).
////GetLength(dimension) = طول بُعد معيّن  
#endregion
#region problem04
//int[] M = { 4, 1, 3, 2, 5 };
//Array.Sort(M); // 1, 2, 3, 4, 5
//Array.Reverse(M); // 5,4,3,2,1
//Array.IndexOf(M, 3); //3

//int[] Z = new int[5];
//Array.Copy(M, Z, 5);

//Array.Clear(Z, 0, Z.Length); // هتتصفر

////question04
////copy = نسخ عادي
////constainedcopy = atomic copy يضمن 
#endregion
#region problem05
//int[] m = new int[] {1, 2, 3, 4, 5 };
//for (int i = 0; i < m.Length; i++)
//{
//    Console.WriteLine(m[i]);
//}
//Console.WriteLine("-----------------------");

//foreach (int x in m)
//{
//    Console.WriteLine(x);
//}
//Console.WriteLine("-----------------------");

// int j = m.Length -1;
//while (j >= 0)
//{
//    Console.WriteLine(m[j]);
//    j--;
//}
////question05
//// علشان اسهل في القراءه و اقل اخطاء علشان مفيش index 
#endregion
#region problem06
//int number;
//do
//{
//    Console.WriteLine("enter odd number : ");
//}
//while
//(
//    !int.TryParse(Console.ReadLine(), out number) || number <= 0 || number % 2 == 0
//);

//Console.WriteLine("valid number :" + number);

//question06
//يمنع Runtime Errors
//تحمي البرنامج من الإدخالات الغلط
//تضمن إن البيانات صحيحة قبل استخدامها
//أي برنامج حقيقي لازم يتحقق من إدخال المستخدم 
#endregion
#region problem07
//int[,] m = new int[,]
//{
//{1, 2, 3}, 
//{4, 5, 6}, 
//{7, 8, 9}
//};
//for (int i = 0; i < m.GetLength(0); i++)
//{
//    for (int j = 0; j < m.GetLength(1); j++)
//    { 
//        Console.Write(m[i, j] + "\t"); // مش writeline هنا
//    }
//    Console.WriteLine();
//}

////question07
////بطباعة كل صف في سطر لوحده
////واستخدام مسافات أو Tabs بين الأعمدة
////ده بيخلي الشكل واضح زي الجدول (Matrix) 
#endregion
#region problem08
//Console.Write("Enter month number: ");       
//int month = int.Parse(Console.ReadLine());
//        if (month == 1) Console.WriteLine("January");
//        else if (month == 2) Console.WriteLine("February");
//        else if (month == 3) Console.WriteLine("March");
//        else if (month == 4) Console.WriteLine("April");
//        else if (month == 5) Console.WriteLine("May");
//        else if (month == 6) Console.WriteLine("June");
//        else if (month == 7) Console.WriteLine("July");
//        else if (month == 8) Console.WriteLine("August");
//        else if (month == 9) Console.WriteLine("September");
//        else if (month == 10) Console.WriteLine("October");
//        else if (month == 11) Console.WriteLine("November");
//        else if (month == 12) Console.WriteLine("December");
//        else Console.WriteLine("Invalid month");


//switch (month)
//        {
//            case 1: Console.WriteLine("January"); break;
//            case 2: Console.WriteLine("February"); break;
//            case 3: Console.WriteLine("March"); break;
//            case 4: Console.WriteLine("April"); break;
//            case 5: Console.WriteLine("May"); break;
//            case 6: Console.WriteLine("June"); break;
//            case 7: Console.WriteLine("July"); break;
//            case 8: Console.WriteLine("August"); break;
//            case 9: Console.WriteLine("September"); break;
//            case 10: Console.WriteLine("October"); break;
//            case 11: Console.WriteLine("November"); break;
//            case 12: Console.WriteLine("December"); break;
//            default: Console.WriteLine("Invalid month"); break;
//        }
////question08
////لما يكون عندك اختيارات كتير مبنية على قيمة واحدة
////الكود يبقى أوضح وأسهل في القراءة
////أسهل في التعديل والصيانة 
#endregion
#region problem09
//int[] m = new int[] { 4, 3, 5, 2, 1 };
//Array.Sort(m); 

//int firstindex = Array.IndexOf(m, 5);
//int lastindex = Array.IndexOf(m, 5);

////QUESTION09
////في المتوسط: O(n log n)
////لأنها مبنية على خوارزميات ترتيب فعّالة (زي QuickSort / IntroSort) 
#endregion
#region problem10
//int[] m = new int[] { 1, 2, 3, 4, 5};
//int sum1 = 0;
//int sum2 = 2;
//for (int i = 0; i < m.Length; i++)
//{ 
//    sum1 += m[i];
//}
//foreach (int n in m)
//{
//    sum2 += n;
//}

//Console.WriteLine(sum1);
//Console.WriteLine(sum2);

////QUESTION10
////لفرق في الأداء بسيط جدًا
////foreach أسهل وأوضح للقراءة
////for أفضل لو محتاج index 
#endregion
#region question(part 2)
//enum dayofweek
//{
//    saturday = 1,
//    sunday = 2,
//    monday = 3,
//    tuesday = 4,
//    wednesday = 5,
//    thursday = 6,
//    friday = 7,
//}
//class program
//{
//    static void Main()
//    {
//        Console.WriteLine("enter a number (1-7) : ");
//        int m =int.Parse(Console.ReadLine());
//        dayofweek day = (dayofweek)Enum.Parse(typeof(dayofweek),m.ToString());
//        Console.WriteLine(day);
//    }
//}
////QUESTION(part 2)
////Enum.Parse هيحوّل الرقم لقيمة Enum حتى لو الرقم مش موجود فعليًا
////يعني ممكن يطلع قيمة غير منطقية
////عشان كده لازم نعمل validation قبل التحويل أو نستخدم Enum.IsDefined 
#endregion




