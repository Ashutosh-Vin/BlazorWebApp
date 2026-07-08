using System;
using System.Collections.Generic;
using System.Linq;

namespace BlazorWebApp.Models
{
    // public class Server
    // {
    //     public Guid Id { get; set; }
    //     public string Name { get; set; }
    //     public string Location { get; set; }
    //     public string IP { get; set; }
    // }

    public static class ServersRepository
    {
        private static List<Server> _servers = new List<Server>
            {
                new Server{ Id = 1, Name = "web-01", Location = "Calgary", IpAddress = "10.0.0.1" },
                new Server{ Id = 2, Name = "web-02", Location = "Calgary", IpAddress = "10.0.0.2" },
                new Server{ Id = 3, Name = "app-01", Location = "Halifax", IpAddress = "10.1.0.1" },
                new Server{ Id = 4, Name = "app-02", Location = "Halifax", IpAddress = "10.1.0.2" },
                new Server{ Id = 5, Name = "db-01", Location = "Ottawa", IpAddress = "10.2.0.1" },
                new Server{ Id = 6, Name = "db-02", Location = "Ottawa", IpAddress = "10.2.0.2" },
                new Server{ Id = 7, Name = "cache-01", Location = "toronto", IpAddress = "10.3.0.1" },
                new Server{ Id = 8, Name = "cache-02", Location = "toronto", IpAddress = "10.3.0.2" },
                new Server{ Id = 9, Name = "proxy-01", Location = "Calgary", IpAddress = "10.0.1.1" },
                new Server{ Id = 10, Name = "proxy-02", Location = "Calgary", IpAddress = "10.0.1.2" },
                new Server{ Id = 11, Name = "batch-01", Location = "montreal", IpAddress = "10.4.0.1" },
                new Server{ Id = 12, Name = "batch-02", Location = "montreal", IpAddress = "10.4.0.2" },
                new Server{ Id = 13, Name = "ci-01", Location = "eu-west", IpAddress = "10.5.0.1" },
                new Server{ Id = 14, Name = "ci-02", Location = "eu-west", IpAddress = "10.5.0.2" },
                new Server{ Id = 15, Name = "metrics-01", Location = "ap-northeast", IpAddress = "10.6.0.1" },
                new Server{ Id = 16, Name = "metrics-02", Location = "ap-northeast", IpAddress = "10.6.0.2" },
                new Server{ Id = 17, Name = "backup-01", Location = "sa-east", IpAddress = "10.7.0.1" },
                new Server{ Id = 18, Name = "backup-02", Location = "sa-east", IpAddress = "10.7.0.2" },
                new Server{ Id = 19, Name = "edge-01", Location = "me-south", IpAddress = "10.8.0.1" },
                new Server{ Id = 20, Name = "edge-02", Location = "me-south", IpAddress = "10.8.0.2" }
            };

        public static void AddServer(Server server)
        {
            var maxId = _servers.Max(s=>s.Id);
            server.Id = maxId + 1;
            _servers.Add(server);
        }
        public static List<Server> GetAll() => _servers;

        

        public static List<Server> GetServersByLocation(string location)
        {
            return _servers.Where(s => s.Location.Equals(location, StringComparison.OrdinalIgnoreCase)).ToList();   
        }

        public static Server? GetServerById(int id)
        {
            var server = _servers.FirstOrDefault(s => s.Id == id);
            if(server != null)
            {
                return server;
            }
            return null;
        }

        public static void UpdateServer(int serverId, Server server)
        {
            if(serverId != server.Id) return;

            var serverToUpdate = _servers.FirstOrDefault(s => s.Id == serverId);
            if(serverToUpdate != null)
            {                
                serverToUpdate.Name = server.Name;
                serverToUpdate.Location = server.Location;
                serverToUpdate.IpAddress = server.IpAddress;  
                serverToUpdate.IsOnline = server.IsOnline;  
            }
        }

        public static void DeleteServer(int serverId)
        {
            var serverToDelete = _servers.FirstOrDefault(s => s.Id == serverId);
            if(serverToDelete != null)
            {
                _servers.Remove(serverToDelete);
            }
        }

        public static List<Server> SearchServers(string searchTerm)
        {
            return _servers.Where(s => s.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                       s.Location.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                       s.IpAddress.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }
}
