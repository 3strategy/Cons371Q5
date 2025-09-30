using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cons371Q5
{
	// backbones - assumed to exist
	// as indicated in the question
    public partial class MyTime
    {

		private int myMinute;


		private int myHour;
		public int GetMyHour()
		{
			return myHour;
		}
		public void SetMyHour(int value)
		{
			myHour = value;
		}
		public int GetMyMinute()
		{
			return myMinute;
		}
		public void SetMyMinute(int value)
		{
			myMinute = value;
		}

		// functions by GPT not neccessarily correct.
		// actual content is irrelevant to the question/test solution
        public bool Before (MyTime other)
		{
			if (this.myHour < other.myHour)
			{
				return true;
			}
			else if (this.myHour == other.myHour && this.myMinute < other.myMinute)
			{
				return true;
			}
			else
			{
				return false;
			}
        }
   
		public int Diff(MyTime other)
		{
			int thisInMinutes = this.myHour * 60 + this.myMinute;
			int otherInMinutes = other.myHour * 60 + other.myMinute;
			return Math.Abs(thisInMinutes - otherInMinutes);
        }
    }
}
