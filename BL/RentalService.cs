using DL;
using DL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class RentalService
    {
        private readonly RentalRepository _rentalRepository;
        public RentalService(RentalRepository rentalRepository)
        {
            _rentalRepository = rentalRepository;
        }

        public List<Rental> GetAllRentals()
        {
            return _rentalRepository.GetAll();
        }

        public decimal CalculateTotal(Rental r)
        {
            decimal ukupno = r.Days * r.PricePerDay;
            if(r.Days > 7)
            {
                ukupno = ukupno - ukupno * 0.1m;
            }
            return ukupno;
        }

        public decimal CalculatedRevenue(List<Rental> rentals)
        {
            decimal totalRevenue = 0;
            foreach(var rental in rentals)
            {
                totalRevenue += CalculateTotal(rental);
            }
            return totalRevenue;
        }

        public bool AddRental(Rental rental)
        {
            if(string.IsNullOrWhiteSpace(rental.Customer))
            {
                throw new ArgumentException("Invalid rental data.");
            }
            return _rentalRepository.Insert(rental);
        }

    }
}
