// See https://aka.ms/new-console-template for more information

using MarsRover.Communication;

var planete = new Planete(5, 5);
var rover = new Rover(2, 3, planete);
var map = new Map(planete, rover);

IClient communication = new ClientTcp(6525);

while (true)
{
    Console.WriteLine("Saisir commande");

    var commande = Console.ReadLine();
    var parsed = RoverCommand.Parse(commande);

    var response = await communication.SendCommandAsync(parsed);

    map.UpdateWith(response);

    Console.WriteLine(map);
}
