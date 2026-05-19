using Trucks.Domain.Exceptions;

namespace Trucks.Domain
{
    public class Truck
    {
        public Guid Id { get; private set; }
        public string Code { get; private set; }
        public string Name { get; private set; }
        public string? Description { get; private set; } = null;
        public TruckStatus Status { get; private set; }
        
        private Truck() 
        {
            Code = string.Empty;
            Name = string.Empty;
        }

        public Truck(Guid id, string code, string name, string? description)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Id cannot be empty.", nameof(id));
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Code cannot be null or empty.", nameof(code));
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be null or empty.", nameof(name));

            Id = id;
            Code = code;
            Name = name;
            Description = description;
            Status = TruckStatus.Loading;
        }

        public void Update(string code, string name, string? description)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Code cannot be null or empty.", nameof(code));
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be null or empty.", nameof(name));

            Code = code;
            Name = name;
            Description = description;
        }

        public void ChangeStatus(TruckStatus newStatus)
        {
            if (newStatus == Status)
                return;

            if (newStatus == TruckStatus.OutOfService)
            {
                Status = newStatus;
                return;
            }

            if (Status == TruckStatus.OutOfService)
            {
                Status = newStatus;
                return;
            }

            var valid = (Status, newStatus) switch
            {
                (TruckStatus.Loading, TruckStatus.ToJob) => true,
                (TruckStatus.ToJob, TruckStatus.AtJob) => true,
                (TruckStatus.AtJob, TruckStatus.Returning) => true,
                (TruckStatus.Returning, TruckStatus.Loading) => true,
                _ => false
            };

            if (!valid)
                throw new InvalidTruckStatusTransitionException(Status, newStatus);

            Status = newStatus;
        }
    }
}