using System;

namespace Bankaccount
{
    public class program
    {
        

        static void Main(string[] args)
        {
            Console.WriteLine("BANK OF CEYLON");
            Console.WriteLine("--------------");
            Console.WriteLine("Welcome To BOC");
            Console.WriteLine("--------------");
            
            bankaccount account = new bankaccount();

            account.accountholder = "Hapinayan";
            account.accnumber = 11111111;
            account.balance = 1000.00m;


            Console.WriteLine("1.Deposit");
            Console.WriteLine("2.Withdraw");

            int choose = int.Parse(Console.ReadLine());

            if (choose == 1)
            {
                Console.WriteLine("Enter Deposit Amount: ");
                    decimal amount = Convert.ToDecimal(Console.ReadLine());

                account.Deposit(amount);
            }
            else if (choose == 2)
            {
                Console.WriteLine("Enter Withdraw Amount: ");
                decimal amount = Convert.ToDecimal(Console.ReadLine);

                account.Withdrawal(amount);
            }

            Console.ReadKey();
        }
    }
    class bankaccount
    {
        public string accountholder;
        public int accnumber;
        public decimal balance;

        public List<string> Transactions = new List<string>();

        public void Deposit(decimal amount)
        {
                balance = balance + amount;
                Transactions.Add("Deposit Rs: " +  amount);
                Console.WriteLine("Deposit successful.");
        }

        public void Withdrawal(decimal amount)
        {
            if (amount > 0 && amount <= balance)
            {
                balance = balance - amount;
                Transactions.Add("Withdraw Rs: " + amount);
                Console.WriteLine("Withdrawal successful.");
            }
           

            else
            {
                Console.WriteLine("Invalid Withdrawal amount.");
            }
        }
        public void Transaction()
        {
            Console.WriteLine("Transaction History");

            if (Transactions.Count > 0)
            {
                foreach (string transaction in Transactions)
                {
                    Console.WriteLine(transaction);
                }
            }
            else
            {
                Console.WriteLine("No Transactions Yet");
            }
            Console.WriteLine(balance.ToString());
        }

    }
}



/*

  Console.WriteLine("Account Holder Name: " + AccName);
  Console.WriteLine("Account Number: " + AccNumber);
  Console.WriteLine("Account Balance: " + AccBalance);


  string username = "";
  Console.WriteLine("Enter Your Name:");
  username = Console.ReadLine();

  Console.WriteLine("Welcome " + username);

  double balance;
  Console.WriteLine("Enter Your Opening Balance:");
  balance = int.Parse(Console.ReadLine());

  Console.WriteLine("Balance Amount: " + balance);

  Console.WriteLine("Account Name: " + AccName + " " + "Account Number: " + AccNumber + " " + "Account Balance: " + AccBalance);


        //Console.WriteLine("Account Name: " + AccName);
  //Console.WriteLine("Account Number: " + AccNumber);
  //Console.WriteLine("Account Balance: " + AccBalance);
  //Console.WriteLine(AccBalance.ToString("F2"));


Console.Clear();


static void accountDetails()
{


   string BankName = "Bank Of Ceylon";
   string AccName = "Hapinayan";
   string branch = "Velanai";
   string AccType = "Savings Account";
   int AccNumber = 11111111;
   double AccBalance = 12000.5;
   int deposit;
   int withdraw;
   int currentbalance;
}

static void menu()
{

   Console.WriteLine("1.View Account");
   Console.WriteLine("2.Check Balance");
   Console.WriteLine("3.Deposit");
   Console.WriteLine("4.Withdraw");
   Console.WriteLine("5.Exit");
}

Console.WriteLine("Choose A Option In Menu :)");
int choose = int.Parse(Console.ReadLine());

do
{
   switch (choose)
   {
       case 1:
           Console.WriteLine("+++++View Account+++++");
           break;
       case 2:
           Console.WriteLine("+++++Balance+++++");
           break;
       case 3:
           Console.WriteLine("+++++Deposit Section+++++");
           break;
       case 4:
           Console.WriteLine("+++++Withdraw Section+++++");
           break;
       case 5:
           Console.WriteLine("You Choose Exit");
           break;
       default:
           Console.WriteLine("Invalid Choose");
           break;

   } 
   Console.ReadLine();
} while (choose != 5);
}
}
}



   switch (choose)
   {
       case 1:
           Console.WriteLine("+++++View Account+++++");
           Console.WriteLine("Account Holder Name: " + AccName);
           Console.WriteLine("Bank Branch: " + branch);
           Console.WriteLine("Account Type: " + AccType);
           Console.WriteLine("Account Number: " + AccNumber);
           break;

       case 2:

           Console.WriteLine("+++++Balance+++++");
           Console.WriteLine("Account Balance: " + AccBalance);
           break;

static void depositSection()
{

       case 3:
   Console.WriteLine("+++++Deposit Section+++++");
   Console.WriteLine("Account Balance: " + AccBalance);
   Console.WriteLine("Enter Deposit Amount:");
   deposit = int.Parse(Console.ReadLine());
   if (deposit >= 0)
   {
       Console.WriteLine("Deposit Amount Granted");
   }
   else
   {
       Console.WriteLine("Inalid Amount");
   }
   Console.WriteLine("Updated Balance");
   Console.WriteLine(AccBalance + deposit);
   break;
}

static void withdrawSection()
{

       case 4:

       Console.WriteLine("+++++Withdraw Section+++++");
       Console.WriteLine("Account Balance: " + AccBalance);
       Console.WriteLine("Enter Withdraw Amount:");
       withdraw = int.Parse(Console.ReadLine());
       if (withdraw <= AccBalance)
       {
           Console.WriteLine("Withdrawal Amount Granted");
           Console.WriteLine("Updated Balance");
           Console.WriteLine(AccBalance - withdraw);

       }
       else
       {
           Console.WriteLine("Insufficiant Balance");
       }
       break;
   }

       case 5:

           Console.WriteLine("You Choose Exit");

           break;

       default:
           Console.WriteLine("Invalid Choose");
           break;
   }

   Console.ReadLine();


} 
}
}
*/

