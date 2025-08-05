// using System.Net;
// using System.Net.Sockets;
// using System.Text;
//






//This was just understaning of TCP Protocol 










// namespace GathernessProject.BackgroundServices;
//
// public class TCPMessageListener : BackgroundService
// {
//     
//     private readonly TcpListener _listener;
//
//     private IPAddress IpAdress { get; init; } 
//
//     private int Port { get; init; }
//
//     public TCPMessageListener()
//     {
//         Port = 5296;
//         IpAdress = IPAddress.Any;
//         _listener = new TcpListener(IpAdress,Port);
//         
//     }
//     protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//     {
//         _listener.Start();
//         while (!stoppingToken.IsCancellationRequested)
//         {
//             var tcpClient =await _listener.AcceptTcpClientAsync(stoppingToken);
//             using (tcpClient)
//             using (var stream = tcpClient.GetStream())
//             {
//                 byte[] buffer = new byte[1024];
//                 
//                 var streamRead =await stream.ReadAsync(buffer, 0, buffer.Length , cancellationToken:stoppingToken);
//                 var messageListener =Encoding.UTF8.GetString(buffer, 0, streamRead);
//                 var responceMessageBytes =Encoding.UTF8.GetBytes("Hello World");
//                 await stream.WriteAsync(responceMessageBytes, 0 ,responceMessageBytes.Length , stoppingToken);
//             }
//           
//
//               
//                  
//         }
//         _listener.Stop();
//         
//     }
// }