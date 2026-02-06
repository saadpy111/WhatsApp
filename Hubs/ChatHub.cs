using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace SignalR.Hubs
{
    public class ChatHub : Hub
    {
        public async Task Send (string name , string message )
        {
            // add to database 

            // broadcasting to all clients
           await Clients.All.SendAsync("newmessage", name, message);
        }
    }
}
