using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNet.SignalR;
using System.Threading.Tasks;

namespace ApiKarbord.Controllers.Unit
{
    public class SignalHub : Hub
    {
        public Task JoinUser(string userName, string password)
        {
            string groupName = GetGroupName(userName, password);
            return Groups.Add(Context.ConnectionId, groupName);
        }

        public static string GetGroupName(string userName, string password)
        {
            return "SignalMessage:" + userName + ":" + password;
        }

        public static void SignalMessage(string userName, string password, object message)
        {
            var hubContext = GlobalHost.ConnectionManager.GetHubContext<SignalHub>();
            string groupName = GetGroupName(userName, password);
            hubContext.Clients.Group(groupName).newMessage(message);
        }
    }

}