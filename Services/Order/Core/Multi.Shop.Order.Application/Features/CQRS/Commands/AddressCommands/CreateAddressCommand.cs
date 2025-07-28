using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multi.Shop.Order.Application.Features.CQRS.Commands.AddressComands
{
    public class CreateAddressCommand
    {
        public string UserId { get; set; }
        public string Districh { get; set; }
        public string City { get; set; }
        public string Detail { get; set; }
    }
}
