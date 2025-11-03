using MarsRover.Communication;

IServer communication = new TcpServer(6525);
var planete = new Planete(5, 5);
var rover = new Rover(2, 3, planete);
var roverServerWrapper = new RoverServerWrapper(rover);

communication.Listen(roverServerWrapper.Callback);