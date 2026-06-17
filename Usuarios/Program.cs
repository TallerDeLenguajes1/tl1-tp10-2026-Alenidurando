using System.Text.Json.Nodes;
using usuarios;
using System.Text.Json;

HttpClient client = new HttpClient();


string url="https://jsonplaceholder.typicode.com/users";


HttpResponseMessage response = await client.GetAsync(url);
response.EnsureSuccessStatusCode();

string responseBody = await response.Content.ReadAsStringAsync();
List<Root> myDeserializedClass = JsonSerializer.Deserialize<List<Root>>(responseBody);

//Muestre en pantalla el nombre y correo electrónico y Domicilio de los primeros
//cinco usuarios.

for (int i = 0; i < 5; i++)
{
    System.Console.WriteLine("--------------------------------");
    System.Console.WriteLine("Datos de usuario <"+(i+1)+">:");
    System.Console.WriteLine("Nombre: "+myDeserializedClass[i].name);
    System.Console.WriteLine("Email: "+myDeserializedClass[i].email);
    Console.WriteLine("Calle: " + myDeserializedClass[i].address.street);
    Console.WriteLine("Suite: " + myDeserializedClass[i].address.suite);
    Console.WriteLine("Ciudad: " + myDeserializedClass[i].address.city);
    Console.WriteLine("Código Postal: " + myDeserializedClass[i].address.zipcode);
    Console.WriteLine("Latitud: " + myDeserializedClass[i].address.geo.lat);
    Console.WriteLine("Longitud: " + myDeserializedClass[i].address.geo.lng);

}

