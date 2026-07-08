using System;
using System.ComponentModel.DataAnnotations;

namespace BlazorWebApp.Models
{
    public class Server
    {
        public int Id { get; set; }
        public bool IsOnline { get; set; }

        [Required]
        public string? Name { get; set; }
        
        [Required]
        public string? Location { get; set; }
        public string? IpAddress { get; set; }
        public string? Status { get; set; }
        public DateTime? LastUpdated { get; set; }

        public Server()
        {
            Random random = new Random();
            Id = random.Next(1, 1000);
            IsOnline = random.Next(0, 2) == 1;
        }

    }
}
