using Multi.Shop.Order.Application.Features.CQRS.Commands.AddressComands;
using Multi.Shop.Order.Application.Interfaces;
using MultiShop.Order.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multi.Shop.Order.Application.Features.CQRS.Handlers.AdressHandlers
{
    public class CreateAddressCommandHandler
    {
        private readonly IRepository<Address>_repository;

        public CreateAddressCommandHandler(IRepository<Address> repository)
        {
            _repository = repository;
        }
        public async Task Handle(CreateAddressCommand createAddressCommand)
        {
            await _repository.CreateAsync(new Address
            {
                UserId = createAddressCommand.UserId,
                District = createAddressCommand.Districh,
                City = createAddressCommand.City,
                Detail = createAddressCommand.Detail
            });
            
        }
    }
}
