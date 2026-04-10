// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
StringReverseByQueue sr=new StringReverseByQueue();
GenericExample ge=new GenericExample();
ge.Initialize<int>(3, 5);
ge.Swap(2, 3);

Stack<int> st=new Stack<int>();
st.Push(5);
st.Push(8);
st.Push(12);
st.display();
st.Pop();
st.display();
st.Peek();
st.display();

char[] list1 = { 'd', 'e','d','a','w','w','l','d','e' };
UniqueElementOccurence<char> ueo1 = new UniqueElementOccurence<char>(list1);
ueo1.DisplayList();
ueo1.CalculateOccurence();

double[] list2 = { 12.3, 9.90, 12.3, 8.222, 12.3 , 9.90, 12.3, 7.6, 2.1 };
UniqueElementOccurence<double> ueo2 = new UniqueElementOccurence<double>(list2);
ueo2.DisplayList();
ueo2.CalculateOccurence();

Car car = new Car(1231, "Toyota", 100.0f, 4);
car.DisplayDetails();
StimulateRental str = new StimulateRental();
car.RentalProcessed += str.ShowRentalDetails;
car.Rent(5);

Bike bike = new Bike(183, "Pulsar", 50.0f, 30.89f);
bike.DisplayDetails();
StimulateRental str1 = new StimulateRental();
bike.RentalProcessed += str1.ShowRentalDetails;
bike.Rent(3);

GroupStringsByLength gsbl = new GroupStringsByLength("My Name is Jaspreet Singh");
gsbl.GroupByLength();

int[] a;
a=new int[50];
int[] b;
b=new int[50];
Console.WriteLine("Enter size of 1st array: ");
int size1=int.Parse(Console.ReadLine());
Console.WriteLine("Enter elements:");
for(int i=0;i<size1;i++)
   a[i] = int.Parse(Console.ReadLine());
Console.WriteLine("Enter size of 2nd array: ");
int size2 = int.Parse(Console.ReadLine());
Console.WriteLine("Enter elements:");
for (int i = 0; i < size2; i++)
    b[i] = int.Parse(Console.ReadLine());

MergeSortedArray msa=new MergeSortedArray(a,b);
Console.WriteLine(string.Join(',',msa.getMergeSortedArray()));