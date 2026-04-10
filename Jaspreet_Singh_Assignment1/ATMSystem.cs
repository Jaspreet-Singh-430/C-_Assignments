using System;
using System.Collections.Generic;
    public class ATMSystem
    {
        private long balance = 10000;
        private int choice;
        public void deposit(int sum)
        {
            balance += sum;
            Console.WriteLine($"{sum} rupees has been deposited");
        }
        public void withdraw(int sum)
        {
            balance -= sum;
            Console.WriteLine($"{sum} rupees has been withdrawn");
        }
        public long checkBalance()
        {
            return balance;
        }
        public void ATMSystemDetail()
        {
                Console.WriteLine("Press 1 for Deposit");
                Console.WriteLine("Press 2 for Withdrawl");
                Console.WriteLine("Press 3 for CheckBalance");
                Console.WriteLine("Press 4 for Exit");
            while(true)
            {
                Console.WriteLine("Enter choice");
                this.choice = int.Parse(Console.ReadLine());
                switch(this.choice)
                {
                    case 1:
                        Console.WriteLine("Enter amount: ");
                        int sum=int.Parse(Console.ReadLine());
                        deposit(sum);
                        break;
                    case 2:
                        Console.WriteLine("Enter amount: ");
                        int sum1 = int.Parse(Console.ReadLine());
                        withdraw(sum1);
                        break;
                    case 3:
                        Console.WriteLine("Your balance is "+checkBalance());
                        break;
                    case 4:
                        Console.WriteLine("Bye Bye");
                        return;
                }
                
            }
        }
    }


