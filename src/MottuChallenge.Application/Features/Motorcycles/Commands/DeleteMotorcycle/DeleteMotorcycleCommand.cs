using System;
using MottuChallenge.Application.Common;

namespace MottuChallenge.Application.Features.Motorcycles.Commands.DeleteMotorcycle
{
    public class DeleteMotorcycleCommand : ICommand
    {
        public Guid MotorcycleId { get; set; }
    }
}

