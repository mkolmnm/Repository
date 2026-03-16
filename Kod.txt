public class Car 
{
	public string znacka;
	public string model;
	public int rok_vyroby
	
	public virtual void vypis_info()
	{
		Console.WriteLine($@"
		Model..............{model}
		Značka.............{znacka}
		Rok Výroby.........{rok_vyroby}
		______________________________________
		
		
		")
	}
}
public class Elektromobil : Car
{
	public float kapacita_baterie;
	
	public Elektromobil(string znacka, string model, int rok_vyroby, float kapacita_baterie) : base(znacka, model, rok_vyroby)
	public override void vypis_info(){
		Console.WriteLine($@" 
		Model..............{model}
		Značka.............{znacka}
		Rok Výroby.........{rok_vyroby}
		Kapacita Baterie...{kapacita_baterie}
		______________________________________
		")
	}
}