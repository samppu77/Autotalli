using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AutotalliProjekti
{
	public interface IMuokattava
	{
		void VaihdaVäri(string uusiVäri);
		void LisääOsa(Osa osa);
	}

	public class Osa
	{
		public string Nimi { get; set; } = "";
		public string Tyyppi { get; set; } = "";

		public Osa() { }

		public Osa(string nimi, string tyyppi)
		{
			Nimi = nimi;
			Tyyppi = tyyppi;
		}

		public override string ToString()
		{
			return $"{Nimi} ({Tyyppi})";
		}
	}

	[JsonPolymorphic(TypeDiscriminatorPropertyName = "$tyyppi")]
	[JsonDerivedType(typeof(Auto), "auto")]
	[JsonDerivedType(typeof(Moottoripyörä), "moottoripyora")]
	[JsonDerivedType(typeof(Rekka), "rekka")]
	public abstract class Ajoneuvo : IMuokattava
	{
		public string Nimi { get; set; } = "";
		public string Merkki { get; set; } = "";
		public string Väri { get; set; } = "";
		public int Vuosimalli { get; set; }
		public List<Osa> Osat { get; set; } = new List<Osa>();

		public abstract string Tyyppi { get; }

		protected Ajoneuvo() { }

		protected Ajoneuvo(string nimi, string merkki, string väri, int vuosimalli)
		{
			Nimi = nimi;
			Merkki = merkki;
			Väri = väri;
			Vuosimalli = vuosimalli;
		}

		public void VaihdaVäri(string uusiVäri)
		{
			Väri = uusiVäri;
		}

		public void LisääOsa(Osa osa)
		{
			Osat.Add(osa);
		}

		public abstract string Käynnistä();
		public abstract string Sammuta();

		public virtual void TulostaTiedot()
		{
			Console.WriteLine($"{Nimi} - {Merkki} ({Tyyppi})");
			Console.WriteLine($"Väri: {Väri}");
			Console.WriteLine($"Vuosimalli: {Vuosimalli}");

			if (Osat.Count == 0)
			{
				Console.WriteLine("Asennetut osat: ei osia");
			}
			else
			{
				Console.WriteLine("Asennetut osat:");
				foreach (Osa osa in Osat)
				{
					Console.WriteLine($"- {osa}");
				}
			}

			Console.WriteLine();
		}
	}

	public class Auto : Ajoneuvo
	{
		public int OvienMäärä { get; set; }

		public override string Tyyppi => "Auto";

		public Auto() { }

		public Auto(string nimi, string merkki, string väri, int vuosimalli, int ovienMäärä)
			: base(nimi, merkki, väri, vuosimalli)
		{
			OvienMäärä = ovienMäärä;
		}

		public override string Käynnistä()
		{
			return $"{Nimi} käynnistyy rauhallisesti. Auto on valmis ajoon.";
		}

		public override string Sammuta()
		{
			return $"{Nimi} sammutetaan turvallisesti.";
		}

		public override void TulostaTiedot()
		{
			base.TulostaTiedot();
			Console.WriteLine($"Ovien määrä: {OvienMäärä}");
			Console.WriteLine();
		}
	}

	public class Moottoripyörä : Ajoneuvo
	{
		public int Kuutiotilavuus { get; set; }

		public override string Tyyppi => "Moottoripyörä";

		public Moottoripyörä() { }

		public Moottoripyörä(string nimi, string merkki, string väri, int vuosimalli, int kuutiotilavuus)
			: base(nimi, merkki, väri, vuosimalli)
		{
			Kuutiotilavuus = kuutiotilavuus;
		}

		public override string Käynnistä()
		{
			return $"{Nimi} käynnistyy kovalla moottorin äänellä.";
		}

		public override string Sammuta()
		{
			return $"{Nimi} moottori sammuu nopeasti.";
		}

		public override void TulostaTiedot()
		{
			base.TulostaTiedot();
			Console.WriteLine($"Kuutiotilavuus: {Kuutiotilavuus} cc");
			Console.WriteLine();
		}
	}

	public class Rekka : Ajoneuvo
	{
		public double KantavuusTonneina { get; set; }

		public override string Tyyppi => "Rekka";

		public Rekka() { }

		public Rekka(string nimi, string merkki, string väri, int vuosimalli, double kantavuusTonneina)
			: base(nimi, merkki, väri, vuosimalli)
		{
			KantavuusTonneina = kantavuusTonneina;
		}

		public override string Käynnistä()
		{
			return $"{Nimi} käynnistyy raskaasti ja on valmis kuljetukseen.";
		}

		public override string Sammuta()
		{
			return $"{Nimi} sammutetaan raskaan käytön jälkeen.";
		}

		public override void TulostaTiedot()
		{
			base.TulostaTiedot();
			Console.WriteLine($"Kantavuus: {KantavuusTonneina} tonnia");
			Console.WriteLine();
		}
	}

	public class Varasto
	{
		public List<string> Värit { get; set; } = new List<string>();
		public List<Osa> Osat { get; set; } = new List<Osa>();

		public void TulostaVärit()
		{
			for (int i = 0; i < Värit.Count; i++)
			{
				Console.WriteLine($"{i + 1}. {Värit[i]}");
			}
		}

		public void TulostaOsat()
		{
			for (int i = 0; i < Osat.Count; i++)
			{
				Console.WriteLine($"{i + 1}. {Osat[i]}");
			}
		}
	}

	public class Autotalli
	{
		public string Nimi { get; set; } = "Oma autotalli";
		public List<Ajoneuvo> Ajoneuvot { get; set; } = new List<Ajoneuvo>();
		public Varasto Varasto { get; set; } = new Varasto();

		public void LisääAjoneuvo(Ajoneuvo ajoneuvo)
		{
			Ajoneuvot.Add(ajoneuvo);
		}

		public void TulostaAjoneuvot()
		{
			Console.WriteLine();
			Console.WriteLine($"=== {Nimi} ===");

			for (int i = 0; i < Ajoneuvot.Count; i++)
			{
				Console.WriteLine($"{i + 1}. {Ajoneuvot[i].Nimi} - {Ajoneuvot[i].Merkki} ({Ajoneuvot[i].Tyyppi}), väri: {Ajoneuvot[i].Väri}");
			}
		}

		public Ajoneuvo? HaeAjoneuvoNumerolla(int numero)
		{
			if (numero < 1 || numero > Ajoneuvot.Count)
			{
				return null;
			}

			return Ajoneuvot[numero - 1];
		}

		public void KäynnistäKaikki()
		{
			Console.WriteLine();
			Console.WriteLine("=== Käynnistetään kaikki ajoneuvot ===");

			foreach (Ajoneuvo ajoneuvo in Ajoneuvot)
			{
				Console.WriteLine(ajoneuvo.Käynnistä());
			}
		}

		public void SammutaKaikki()
		{
			Console.WriteLine();
			Console.WriteLine("=== Sammutetaan kaikki ajoneuvot ===");

			foreach (Ajoneuvo ajoneuvo in Ajoneuvot)
			{
				Console.WriteLine(ajoneuvo.Sammuta());
			}
		}
	}

	public class TiedostoPalvelu
	{
		private readonly JsonSerializerOptions asetukset = new JsonSerializerOptions
		{
			WriteIndented = true
		};

		public void Tallenna(Autotalli autotalli, string tiedosto)
		{
			string json = JsonSerializer.Serialize(autotalli, asetukset);
			File.WriteAllText(tiedosto, json);
		}

		public Autotalli Lataa(string tiedosto)
		{
			try
			{
				if (!File.Exists(tiedosto))
				{
					return LuoOletusAutotalli();
				}

				string json = File.ReadAllText(tiedosto);

				if (string.IsNullOrWhiteSpace(json))
				{
					return LuoOletusAutotalli();
				}

				Autotalli? autotalli = JsonSerializer.Deserialize<Autotalli>(json, asetukset);

				return autotalli ?? LuoOletusAutotalli();
			}
			catch
			{
				return LuoOletusAutotalli();
			}
		}

		private Autotalli LuoOletusAutotalli()
		{
			Autotalli autotalli = new Autotalli
			{
				Nimi = "Pelaajan autotalli"
			};

			autotalli.LisääAjoneuvo(new Auto("Katuauto", "Toyota Supra", "Punainen", 1998, 2));
			autotalli.LisääAjoneuvo(new Auto("Drift-auto", "Nissan Silvia", "Valkoinen", 2001, 2));
			autotalli.LisääAjoneuvo(new Auto("Perheauto", "Volkswagen Golf", "Sininen", 2015, 4));
			autotalli.LisääAjoneuvo(new Moottoripyörä("Sporttipyörä", "Yamaha R1", "Musta", 2020, 1000));
			autotalli.LisääAjoneuvo(new Rekka("Kuljetusrekka", "Volvo FH", "Harmaa", 2019, 18.0));

			autotalli.Varasto.Värit.Add("Punainen");
			autotalli.Varasto.Värit.Add("Sininen");
			autotalli.Varasto.Värit.Add("Musta");
			autotalli.Varasto.Värit.Add("Valkoinen");
			autotalli.Varasto.Värit.Add("Vihreä");
			autotalli.Varasto.Värit.Add("Keltainen");

			autotalli.Varasto.Osat.Add(new Osa("Turbo", "Moottori"));
			autotalli.Varasto.Osat.Add(new Osa("Sporttipakoputki", "Pakoputki"));
			autotalli.Varasto.Osat.Add(new Osa("Madallussarja", "Alusta"));
			autotalli.Varasto.Osat.Add(new Osa("Spoileri", "Kori"));
			autotalli.Varasto.Osat.Add(new Osa("Isot vanteet", "Renkaat"));
			autotalli.Varasto.Osat.Add(new Osa("Tehokkaat jarrut", "Jarrut"));

			return autotalli;
		}
	}

	public class Program
	{
		static void Main(string[] args)
		{
			string tiedosto = "autotalli.json";
			TiedostoPalvelu tiedostoPalvelu = new TiedostoPalvelu();

			Autotalli autotalli = tiedostoPalvelu.Lataa(tiedosto);

			bool jatkuu = true;

			while (jatkuu)
			{
				Console.WriteLine();
				Console.WriteLine("=== AUTOTALLI-OHJELMA ===");
				Console.WriteLine("1. Näytä kaikki ajoneuvot");
				Console.WriteLine("2. Näytä ajoneuvon tarkat tiedot");
				Console.WriteLine("3. Vaihda ajoneuvon väri");
				Console.WriteLine("4. Lisää osa ajoneuvoon");
				Console.WriteLine("5. Käynnistä kaikki ajoneuvot");
				Console.WriteLine("6. Sammuta kaikki ajoneuvot");
				Console.WriteLine("7. Tallenna");
				Console.WriteLine("0. Lopeta");
				Console.Write("Valitse: ");

				string? valinta = Console.ReadLine();

				switch (valinta)
				{
					case "1":
						autotalli.TulostaAjoneuvot();
						break;

					case "2":
						NäytäAjoneuvonTiedot(autotalli);
						break;

					case "3":
						VaihdaVäri(autotalli);
						break;

					case "4":
						LisääOsa(autotalli);
						break;

					case "5":
						autotalli.KäynnistäKaikki();
						break;

					case "6":
						autotalli.SammutaKaikki();
						break;

					case "7":
						tiedostoPalvelu.Tallenna(autotalli, tiedosto);
						Console.WriteLine("Tiedot tallennettu.");
						break;

					case "0":
						tiedostoPalvelu.Tallenna(autotalli, tiedosto);
						Console.WriteLine("Tiedot tallennettu. Ohjelma suljetaan.");
						jatkuu = false;
						break;

					default:
						Console.WriteLine("Virheellinen valinta.");
						break;
				}
			}
		}

		static Ajoneuvo? ValitseAjoneuvo(Autotalli autotalli)
		{
			autotalli.TulostaAjoneuvot();
			Console.Write("Valitse ajoneuvon numero: ");

			if (!int.TryParse(Console.ReadLine(), out int numero))
			{
				Console.WriteLine("Virheellinen numero.");
				return null;
			}

			Ajoneuvo? ajoneuvo = autotalli.HaeAjoneuvoNumerolla(numero);

			if (ajoneuvo == null)
			{
				Console.WriteLine("Ajoneuvoa ei löytynyt.");
			}

			return ajoneuvo;
		}

		static void NäytäAjoneuvonTiedot(Autotalli autotalli)
		{
			Ajoneuvo? ajoneuvo = ValitseAjoneuvo(autotalli);

			if (ajoneuvo != null)
			{
				Console.WriteLine();
				ajoneuvo.TulostaTiedot();
			}
		}

		static void VaihdaVäri(Autotalli autotalli)
		{
			Ajoneuvo? ajoneuvo = ValitseAjoneuvo(autotalli);

			if (ajoneuvo == null)
			{
				return;
			}

			Console.WriteLine();
			Console.WriteLine("Valitse uusi väri inventorystä:");
			autotalli.Varasto.TulostaVärit();

			Console.Write("Valitse väri numerolla: ");

			if (!int.TryParse(Console.ReadLine(), out int väriNumero))
			{
				Console.WriteLine("Virheellinen valinta.");
				return;
			}

			if (väriNumero < 1 || väriNumero > autotalli.Varasto.Värit.Count)
			{
				Console.WriteLine("Väriä ei löytynyt.");
				return;
			}

			string uusiVäri = autotalli.Varasto.Värit[väriNumero - 1];

			IMuokattava muokattava = ajoneuvo;
			muokattava.VaihdaVäri(uusiVäri);

			Console.WriteLine($"{ajoneuvo.Nimi} sai uuden värin: {uusiVäri}");
		}

		static void LisääOsa(Autotalli autotalli)
		{
			Ajoneuvo? ajoneuvo = ValitseAjoneuvo(autotalli);

			if (ajoneuvo == null)
			{
				return;
			}

			Console.WriteLine();
			Console.WriteLine("Valitse lisättävä osa inventorystä:");
			autotalli.Varasto.TulostaOsat();

			Console.Write("Valitse osa numerolla: ");

			if (!int.TryParse(Console.ReadLine(), out int osaNumero))
			{
				Console.WriteLine("Virheellinen valinta.");
				return;
			}

			if (osaNumero < 1 || osaNumero > autotalli.Varasto.Osat.Count)
			{
				Console.WriteLine("Osaa ei löytynyt.");
				return;
			}

			Osa valittuOsa = autotalli.Varasto.Osat[osaNumero - 1];
			Osa uusiOsa = new Osa(valittuOsa.Nimi, valittuOsa.Tyyppi);

			IMuokattava muokattava = ajoneuvo;
			muokattava.LisääOsa(uusiOsa);

			Console.WriteLine($"{valittuOsa.Nimi} lisättiin ajoneuvoon {ajoneuvo.Nimi}.");
		}
	}
}