using System;

namespace SortingLab4
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding =
                System.Text.Encoding.UTF8;

            Console.WriteLine("======= РІВЕНЬ 1 =======");
            Level1();

            Console.WriteLine("\n======= РІВЕНЬ 2 =======");
            Level2();

            Console.WriteLine("\n======= РІВЕНЬ 3 =======");
            Level3();
        }

        static void Level1()
        {
            Student[] students =
            {
                new Student("Іваненко","Петро",205,"ФІТ"),
                new Student("Бондар","Ігор",103,"ФКН"),
                new Student("Сидоренко","Олег",301,"ФІТ"),
                new Student("Коваленко","Максим",102,"ФМ"),
                new Student("Мельник","Роман",201,"ФКН")
            };

            Console.WriteLine("До сортування:");
            PrintArray(students);

            InsertionSort(students);

            Console.WriteLine("\nПісля сортування:");
            PrintArray(students);
        }

        static void Level2()
        {
            Student[] students =
            {
                new Student("Іваненко","Петро",205,"ФІТ"),
                new Student("Бондар","Ігор",205,"ФКН"),
                new Student("Сидоренко","Олег",103,"ФІТ"),
                new Student("Коваленко","Максим",103,"ФМ"),
                new Student("Мельник","Роман",201,"ФКН")
            };

            Console.WriteLine("До сортування:");
            PrintArray(students);

            int[] indexes =
                IndexSort(students);

            Console.WriteLine(
                "\nПісля сортування (за індексами):");

            for(int i=0;i<indexes.Length;i++)
            {
                students[indexes[i]].Print();
            }
        }

        static void Level3()
        {
            Student[] students =
            {
                new Student("Іваненко","Петро",205,"ФІТ"),
                new Student("Бондар","Ігор",103,"ФКН"),
                new Student("Сидоренко","Олег",301,"ФІТ"),
                new Student("Коваленко","Максим",102,"ФМ"),
                new Student("Мельник","Роман",201,"ФКН")
            };

            Console.WriteLine("До сортування:");
            PrintArray(students);

            HeapSort(students);

            Console.WriteLine("\nПісля пірамідального сортування:");
            PrintArray(students);
        }


        static void InsertionSort(
            Student[] arr)
        {
            for(int i=1;i<arr.Length;i++)
            {
                Student key=arr[i];

                int j=i-1;

                while(j>=0 &&
                     arr[j].Group > key.Group)
                {
                    arr[j+1]=arr[j];
                    j--;
                }

                arr[j+1]=key;
            }
        }

        static int[] IndexSort(
            Student[] arr)
        {
            int n=arr.Length;

            int[] index=
                new int[n];

            for(int i=0;i<n;i++)
                index[i]=i;

            for(int i=0;i<n-1;i++)
            {
                for(int j=0;j<n-i-1;j++)
                {
                    bool swap=false;

                    if(arr[index[j]].Group >
                       arr[index[j+1]].Group)
                    {
                        swap=true;
                    }
                    else if(
                       arr[index[j]].Group ==
                       arr[index[j+1]].Group &&
                       String.Compare(
                       arr[index[j]].LastName,
                       arr[index[j+1]].LastName)
                       >0)
                    {
                        swap=true;
                    }

                    if(swap)
                    {
                        int temp=index[j];
                        index[j]=index[j+1];
                        index[j+1]=temp;
                    }
                }
            }

            return index;
        }


        static void HeapSort(Student[] arr)
        {
            int n=arr.Length;

            for(int i=n/2-1;i>=0;i--)
                Heapify(arr,n,i);

            for(int i=n-1;i>=0;i--)
            {
                Student temp=arr[0];
                arr[0]=arr[i];
                arr[i]=temp;

                Heapify(arr,i,0);
            }
        }


        static void Heapify(
            Student[] arr,
            int n,
            int i)
        {
            int largest=i;

            int left=2*i+1;
            int right=2*i+2;

            if(left<n &&
               arr[left].Group >
               arr[largest].Group)
            {
                largest=left;
            }

            if(right<n &&
               arr[right].Group >
               arr[largest].Group)
            {
                largest=right;
            }

            if(largest!=i)
            {
                Student temp=arr[i];
                arr[i]=arr[largest];
                arr[largest]=temp;

                Heapify(arr,n,largest);
            }
        }


        static void PrintArray(
            Student[] arr)
        {
            Console.WriteLine(
              "Прізвище     Ім'я      Група  Факультет");

            foreach(Student s in arr)
                s.Print();
        }
    }

    class Student
    {
        public string LastName;
        public string FirstName;
        public int Group;
        public string Faculty;

        public Student(
            string ln,
            string fn,
            int gr,
            string fac)
        {
            LastName=ln;
            FirstName=fn;
            Group=gr;
            Faculty=fac;
        }

        public void Print()
        {
            Console.WriteLine(
                $"{LastName,-12}" +
                $"{FirstName,-10}" +
                $"{Group,-7}" +
                $"{Faculty}"
            );
        }
    }
}