namespace MarsRover.Communication;

public interface IServer
{
    void Listen(Callback callback);
}

public interface IClient
{
    Task<RoverStatus> SendCommandAsync(RoverCommand command);
}

public delegate Task<RoverStatus> Callback(RoverCommand command);

public class RoverStatus
{
}

public class RoverCommand
{

}