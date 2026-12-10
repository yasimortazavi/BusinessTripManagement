using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessTrip.Application.Models.DTOs.Destination
{
    public  class DestinationRequestCountDto
    {
        public string Name { get; set; } = string.Empty;
        public int RequestCount { get; set; }

    }
}
