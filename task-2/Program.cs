List<int> myList=[1,2,3,4,5,6];
while (true)
{
    Console.WriteLine("Enter char to start");
    char myChar = Convert.ToChar(Console.ReadLine().ToUpper());
    if (myChar == 'P')
    {
        if (myList.Count == 0)
        {
            Console.WriteLine("list is empty");
        }
        else
        {
            for (int i = 0; i < myList.Count; i++)
            {
                Console.WriteLine(myList[i]);
            }
        }

    }
    else if (myChar == 'A')
    {
        Console.WriteLine("enter integer number you want to add");
        int newNumber = Convert.ToInt32(Console.ReadLine());
        myList.Add(newNumber);
        Console.WriteLine($"number {newNumber} added successfully");
    }

    else if (myChar == 'M')
    {

        double sum = 0;
        for (int i = 0; i < myList.Count; i++)
        {
            sum += myList[i];
        }
        Console.WriteLine($"the mean of numbers is >>{sum / myList.Count}");
    }

    else if (myChar == 'S')
    {
        int minValue = myList[0];
        for (int i = 0; i < myList.Count; i++)
        {
            if (myList[i] < minValue)
            {
                minValue = myList[i];
            }
        }
        Console.WriteLine($"the smallest number is >>{minValue}");
    }
    else if (myChar == 'L')
    {
        int maxValue = myList[0];

        for (int i = 0; i < myList.Count; i++)
        {
            if (myList[i] > maxValue)
            {
                maxValue = myList[i];
            }
        }
        Console.WriteLine($"the largest value is>> {maxValue}");
    }
    else if (myChar == 'F')
    {
        Console.WriteLine("enter anumber to search");
        int searchNumber = Convert.ToInt32(Console.ReadLine());
        for (int i = 0; i < myList.Count; i++)
        {
            if (myList[i] == searchNumber)
            {
                Console.WriteLine($"the number{searchNumber}is founded in index{i}");
            }
            else
            {
                Console.WriteLine($"the number{searchNumber}is not founded in the list");
            }

        }
    }
    else if (myChar == 'C') {
        myList.Clear();
        Console.WriteLine("the list is cleared successfully");
    }
    else if (myChar == 'Q') { 
        break;
    }
    else { 
        Console.WriteLine("invalied character");
    }
}
;
            
   



