using System.Globalization; //libreria para manejar ISO 3166-1 para los paises. 
using paises;
using System.Text.Json;

System.Console.WriteLine("-- Predice la nacionalidad de un nombre --");
System.Console.WriteLine("Ingrese su nombre completo o su solo su apellido: ");
string? nombre=Console.ReadLine();
string codigoPais;

HttpClient client = new HttpClient();
string url="https://api.nationalize.io?name="+nombre;
HttpResponseMessage response = await client.GetAsync(url);
response.EnsureSuccessStatusCode();

string responseBody = await response.Content.ReadAsStringAsync();
NationalizeResponse respuesta = JsonSerializer.Deserialize<NationalizeResponse>(responseBody);
System.Console.WriteLine("Indice de informacion, menor a 100 puede no ser muy certero:  "+respuesta.Count);
System.Console.WriteLine("Nombre solicitado: "+respuesta.Name+"\n");


foreach (Country country in respuesta.Country)
{
      codigoPais=country.CountryId;
      
      RegionInfo region = new RegionInfo(codigoPais); //instacio con el nuevo codigo de pais. 
      Console.WriteLine("Pais: "+region.EnglishName);   // string que muestra el nombre en ingles.
      System.Console.WriteLine("Probabilidad: "+(country.Probability*100).ToString("F1") + "%");
      System.Console.WriteLine("\n----------------------------\n"); 
}

string nombreJson = "prediccionPais.json"; //path 
string jsonString = JsonSerializer.Serialize(respuesta); //serializando la lista
File.WriteAllText(nombreJson,jsonString); // metodo para guardar con la url




