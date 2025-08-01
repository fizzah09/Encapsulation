using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation
{
	class School
	{
		private string name;
		private int marks;

		public  void SetName(int value)
		{
			if (value < 0 || value > 100)
			{
				throw new ArgumentException(nameof(value),"Marks must be 1 -100");
			}
			marks = value;
		}
		public int GetMarks()
		{
			return marks;
		}
	}
}
