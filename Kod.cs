namespace Kary
{
	
	List<Car> auta = new List<Car>()
	
	public class Car
	{
		public string znacka;

		public string model;
		public int rok_vyroby;
		
		public Car (string znacka, string model, int rok_vyroby)
		{
			this.znacka = znacka;
			this.model = model;
			this.rok_vyroby = rok_vyroby;
		}

		public virtual void vypis_info()
		{
			Console.WriteLine($@"
			Model..............{model}
			Značka.............{znacka}
			Rok Výroby.........{rok_vyroby}
			______________________________________
			
			
			");

		}
	}
	
		}
	}
}