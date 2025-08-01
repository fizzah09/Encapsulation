using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation
{
//🧪 Q3.Bank ATM
//Design a BankATM class:

//Private: pin, balance

//Public: Withdraw(pin, amount) and GetBalance(pin)

//Deny access if wrong pin is entered.

//Simulate login security using encapsulation.


	class Bank
	{
		private string pin;
		private int balance;
		public Bank(string pin , int initialBalance)
		{
			this.pin = pin;
			this.balance = initialBalance;
		}// parameteric constructor
		public string Withdraw(string inputPin, int amount)
		{
			if(inputPin != pin)
			{
				return "Access Denied: Incorrect PIN";
			}
			if(amount > balance)
			{
				return "Insufficent Funds";
			}
			balance -= amount;
			return $"Withdrawal Successful. New Balance: {balance}";
		}
		public string GetBalance(string inputPin)
		{
			if(inputPin != pin)
			{
				return "Access Denied: Incorrect PIN";
			}
			return $"Current Balance: {balance}";
		}

	}
}
