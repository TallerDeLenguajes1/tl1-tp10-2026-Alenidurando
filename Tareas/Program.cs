using Tareas;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;


HttpClient client = new HttpClient();

var url="https://jsonplaceholder.typicode.com/todos/";

HttpResponseMessage response = await client.GetAsync(url);
response.EnsureSuccessStatusCode();

string responsebody = await response.Content.ReadAsStringAsync();

List<Tarea>?listaDeTareas = JsonSerializer.Deserialize<List<Tarea>>(responsebody);

System.Console.WriteLine("LISTA DE TAREAS SIN COMPLETAR: \n");
foreach (Tarea tareas in listaDeTareas)
{
    if (!tareas.completed)
    {
        System.Console.WriteLine("UserId: " + tareas.userId + " Id: " + tareas.id + " Tarea: " + tareas.title + " Completada: " + tareas.completed);

    }

}

System.Console.WriteLine("LISTA DE TAREAS COMPLETADAS: \n");
foreach (Tarea tareas in listaDeTareas)
{
    if (tareas.completed)
    {
        System.Console.WriteLine("UserId: " + tareas.userId + " Id: " + tareas.id + " Tarea: " + tareas.title + " Completada: " + tareas.completed);
        
    }

}

string nombreJson = "tareas.json"; //path 
string jsonString = JsonSerializer.Serialize(listaDeTareas); //serializando la lista
File.WriteAllText(nombreJson,jsonString); // metodo para guardar con la url



