using AtawAirwaysApplication.Application.Abstractions.Repositories.BookingRepository;
using AtawAirwaysApplication.Domain.Entities;
using AtawAirwaysApplication.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Repositories.BookingRepository;

public class BookingWriteRepository(AppDbContext context) :
    WriteRepository<Booking>(context),
    IBookingWriteRepository
{
}
