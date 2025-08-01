using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation
{
//	🧪 Q2.Product Discount
//Create a Product class:

//Private fields: price, discountPercentage.

//Method: ApplyDiscount() which returns final price after discount.

//Getter for final price.

//Example: If price = 1000, discount = 10 %, final price = 900


	 class Product
	{
		private decimal price;
		private decimal discountPercentage;
		
		public Product(decimal price , decimal discountPercentage)
		{ 
			this.price = price;
			this.discountPercentage = discountPercentage;
		}
		public decimal ApplyDiscount()
		{
			return price * (1 - discountPercentage / 100);
		}
		public decimal FinalPrice
		{
			get { return ApplyDiscount(); }
		}
	}
}
