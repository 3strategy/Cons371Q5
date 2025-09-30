using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cons371Q5
{
    // backbones - assumed to exist
    // as indicated in the question
    public partial class Parking
    {

		private string id;

		private MyTime inn;


		private MyTime @out;
		public MyTime GetOut()
		{
			return @out;
		}
		public void SetOut(MyTime value)
		{
			@out = value;
		}

		public MyTime GetIn()
		{
			return inn;
		}
		public void SetIn(MyTime value)
		{
			inn = value;
		}
		public string GetId()
		{
			return id;
		}
		public void SetId(string value)
		{
			id = value;
		}

		

    }
}
